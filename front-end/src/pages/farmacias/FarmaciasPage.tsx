import React, { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { farmaciasService } from '@/services/index'
import { Button, Card, EmptyState, PageLoader, Badge, Modal } from '@/components/ui'
import { formatCNPJ, isValidCNPJ, isValidEmail } from '@/utils'
import { CreateFarmaciaDTO } from '@/types'
import toast from 'react-hot-toast'

const EMPTY_FORM: CreateFarmaciaDTO = {
  razaoSocial: '', nomeFantasia: '', cnpj: '', email: '',
  telefone: '', endereco: '', cidade: '', estado: '', cep: '',
}

export const FarmaciasPage: React.FC = () => {
  const qc = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState<CreateFarmaciaDTO>(EMPTY_FORM)
  const [errors, setErrors] = useState<Partial<CreateFarmaciaDTO>>({})

  const { data: farmacias = [], isLoading } = useQuery({
    queryKey: ['farmacias'],
    queryFn: () => farmaciasService.listar(),
  })

  const criarMutation = useMutation({
    mutationFn: () => farmaciasService.criar(form),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['farmacias'] })
      toast.success('Farmácia cadastrada com sucesso!')
      setShowForm(false)
      setForm(EMPTY_FORM)
    },
    onError: () => toast.error('Erro ao cadastrar farmácia.'),
  })

  const validate = (): boolean => {
    const e: Partial<CreateFarmaciaDTO> = {}
    if (!form.razaoSocial) e.razaoSocial = 'Obrigatório'
    if (!form.nomeFantasia) e.nomeFantasia = 'Obrigatório'
    if (!isValidCNPJ(form.cnpj)) e.cnpj = 'CNPJ inválido'
    if (!isValidEmail(form.email)) e.email = 'Email inválido'
    if (!form.telefone) e.telefone = 'Obrigatório'
    if (!form.cidade) e.cidade = 'Obrigatório'
    if (!form.estado) e.estado = 'Obrigatório'
    setErrors(e)
    return Object.keys(e).length === 0
  }

  const handleSubmit = () => {
    if (!validate()) return
    criarMutation.mutate()
  }

  const field = (key: keyof CreateFarmaciaDTO, label: string, type = 'text') => (
    <div className="form-group">
      <label className="form-label">{label}</label>
      <input
        type={type}
        className={`form-input${errors[key] ? ' error' : ''}`}
        value={form[key]}
        onChange={(e) => setForm({ ...form, [key]: e.target.value })}
        data-testid={`input-${key}`}
      />
      {errors[key] && <span className="form-error">{errors[key]}</span>}
    </div>
  )

  if (isLoading) return <PageLoader />

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Farmácias</h1>
          <p className="page-subtitle">{farmacias.length} farmácias cadastradas</p>
        </div>
        <Button onClick={() => setShowForm(true)} data-testid="btn-nova-farmacia">
          + Nova Farmácia
        </Button>
      </div>

      <Card>
        {farmacias.length === 0 ? (
          <EmptyState icon="🏪" title="Nenhuma farmácia cadastrada" />
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Nome Fantasia</th>
                  <th>Razão Social</th>
                  <th>CNPJ</th>
                  <th>Cidade/UF</th>
                  <th>Email</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {farmacias.map((f) => (
                  <tr key={f.idFarmacia} data-testid={`farmacia-row-${f.idFarmacia}`}>
                    <td style={{ fontWeight: 600 }}>{f.nomeFantasia}</td>
                    <td style={{ color: 'var(--clr-text-2)', fontSize: '0.875rem' }}>{f.razaoSocial}</td>
                    <td className="mono">{formatCNPJ(f.cnpj)}</td>
                    <td>{f.cidade}/{f.estado}</td>
                    <td style={{ color: 'var(--clr-text-2)' }}>{f.email}</td>
                    <td>
                      <Badge variant={f.ativo ? 'ok' : 'danger'}>
                        {f.ativo ? 'Ativa' : 'Inativa'}
                      </Badge>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>

      {showForm && (
        <Modal title="Cadastrar Farmácia" onClose={() => setShowForm(false)}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
            <div className="form-grid">
              {field('nomeFantasia', 'Nome Fantasia')}
              {field('razaoSocial', 'Razão Social')}
            </div>
            <div className="form-grid">
              {field('cnpj', 'CNPJ')}
              {field('telefone', 'Telefone')}
            </div>
            {field('email', 'Email', 'email')}
            {field('endereco', 'Endereço')}
            <div className="form-grid">
              {field('cidade', 'Cidade')}
              {field('estado', 'Estado')}
              {field('cep', 'CEP')}
            </div>
            <div style={{ display: 'flex', gap: 'var(--space-3)', justifyContent: 'flex-end' }}>
              <Button variant="secondary" size="sm" onClick={() => setShowForm(false)}>Cancelar</Button>
              <Button
                size="sm"
                loading={criarMutation.isPending}
                onClick={handleSubmit}
                data-testid="btn-salvar-farmacia"
              >
                Salvar
              </Button>
            </div>
          </div>
        </Modal>
      )}
    </div>
  )
}
