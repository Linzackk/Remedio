import React, { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { estoqueService } from '@/services/estoqueService'
import { Button, Card, EmptyState, PageLoader, Badge, Modal } from '@/components/ui'
import { formatDate, getExpiryStatus, getTipoAjusteLabel } from '@/utils'
import { TipoAjuste } from '@/types'
import toast from 'react-hot-toast'

export const EstoquePage: React.FC = () => {
  const qc = useQueryClient()
  const [showAjuste, setShowAjuste] = useState(false)
  const [ajuste, setAjuste] = useState({
    idMedicamento: '',
    quantidade: '',
    tipo: '1' as string,
    observacao: '',
  })

  const { data: estoque = [], isLoading } = useQuery({
    queryKey: ['estoque'],
    queryFn: () => estoqueService.listar(),
  })

  const ajusteMutation = useMutation({
    mutationFn: () =>
      estoqueService.ajustar({
        idMedicamento: Number(ajuste.idMedicamento),
        quantidade: Number(ajuste.quantidade),
        tipo: Number(ajuste.tipo) as TipoAjuste,
        observacao: ajuste.observacao,
      }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['estoque'] })
      toast.success('Ajuste de estoque realizado!')
      setShowAjuste(false)
      setAjuste({ idMedicamento: '', quantidade: '', tipo: '1', observacao: '' })
    },
    onError: () => toast.error('Erro ao ajustar estoque.'),
  })

  const expiryBadge = (validade: string) => {
    const status = getExpiryStatus(validade)
    const map = {
      ok: { variant: 'ok' as const, label: 'OK' },
      warning: { variant: 'warn' as const, label: 'Atenção' },
      critical: { variant: 'danger' as const, label: 'Crítico' },
      expired: { variant: 'danger' as const, label: 'Vencido' },
    }
    return <Badge variant={map[status].variant}>{map[status].label}</Badge>
  }

  const alertBadge = (status: string) => {
    if (status === 'critico') return <Badge variant="danger">Crítico</Badge>
    if (status === 'baixo') return <Badge variant="warn">Baixo</Badge>
    return <Badge variant="ok">Normal</Badge>
  }

  if (isLoading) return <PageLoader />

  const criticos = estoque.filter((e) => e.statusAlerta === 'critico')

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Estoque</h1>
          <p className="page-subtitle">{estoque.length} medicamentos cadastrados</p>
        </div>
        <Button onClick={() => setShowAjuste(true)} data-testid="btn-ajuste">
          + Ajuste de Estoque
        </Button>
      </div>

      {criticos.length > 0 && (
        <div className="alert-banner danger" style={{ marginBottom: 'var(--space-6)' }}>
          <span>⚠️</span>
          <span>
            {criticos.length} medicamento(s) com estoque crítico:{' '}
            {criticos.map((c) => c.nomeMedicamento).join(', ')}
          </span>
        </div>
      )}

      <Card>
        {estoque.length === 0 ? (
          <EmptyState icon="🗃️" title="Nenhum medicamento no estoque" />
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Medicamento</th>
                  <th>Lote</th>
                  <th>Quantidade</th>
                  <th>Mínimo</th>
                  <th>Estoque</th>
                  <th>Validade</th>
                  <th>Vencimento</th>
                </tr>
              </thead>
              <tbody>
                {estoque.map((item) => (
                  <tr key={item.idMedicamento} data-testid={`estoque-row-${item.idMedicamento}`}>
                    <td style={{ fontWeight: 500 }}>{item.nomeMedicamento}</td>
                    <td className="mono">{item.lote}</td>
                    <td>
                      <strong style={{
                        color: item.quantidadeAtual < item.estoqueMinimo
                          ? 'var(--clr-danger)'
                          : 'var(--clr-text)',
                      }}>
                        {item.quantidadeAtual}
                      </strong>
                    </td>
                    <td style={{ color: 'var(--clr-text-2)' }}>{item.estoqueMinimo}</td>
                    <td>{alertBadge(item.statusAlerta)}</td>
                    <td>{formatDate(item.validade)}</td>
                    <td>{expiryBadge(item.validade)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>

      {showAjuste && (
        <Modal title="Ajuste de Estoque" onClose={() => setShowAjuste(false)}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
            <div className="form-group">
              <label className="form-label">Medicamento</label>
              <select
                className="form-select"
                value={ajuste.idMedicamento}
                onChange={(e) => setAjuste({ ...ajuste, idMedicamento: e.target.value })}
                data-testid="select-medicamento"
              >
                <option value="">Selecione...</option>
                {estoque.map((e) => (
                  <option key={e.idMedicamento} value={e.idMedicamento}>
                    {e.nomeMedicamento}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-grid">
              <div className="form-group">
                <label className="form-label">Quantidade</label>
                <input
                  type="number"
                  className="form-input"
                  min={1}
                  value={ajuste.quantidade}
                  onChange={(e) => setAjuste({ ...ajuste, quantidade: e.target.value })}
                  data-testid="input-quantidade"
                />
              </div>
              <div className="form-group">
                <label className="form-label">Tipo</label>
                <select
                  className="form-select"
                  value={ajuste.tipo}
                  onChange={(e) => setAjuste({ ...ajuste, tipo: e.target.value })}
                  data-testid="select-tipo"
                >
                  {([1, 2, 3, 4] as TipoAjuste[]).map((t) => (
                    <option key={t} value={t}>{getTipoAjusteLabel(t)}</option>
                  ))}
                </select>
              </div>
            </div>

            <div className="form-group">
              <label className="form-label">Observação</label>
              <textarea
                className="form-textarea"
                rows={2}
                value={ajuste.observacao}
                onChange={(e) => setAjuste({ ...ajuste, observacao: e.target.value })}
                data-testid="input-observacao"
              />
            </div>

            <div style={{ display: 'flex', gap: 'var(--space-3)', justifyContent: 'flex-end' }}>
              <Button variant="secondary" size="sm" onClick={() => setShowAjuste(false)}>Cancelar</Button>
              <Button
                size="sm"
                loading={ajusteMutation.isPending}
                disabled={!ajuste.idMedicamento || !ajuste.quantidade}
                onClick={() => ajusteMutation.mutate()}
                data-testid="btn-confirmar-ajuste"
              >
                Confirmar
              </Button>
            </div>
          </div>
        </Modal>
      )}
    </div>
  )
}
