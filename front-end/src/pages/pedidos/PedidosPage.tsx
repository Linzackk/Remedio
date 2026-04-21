import React, { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { pedidosService } from '@/services/pedidosService'
import { useAuthStore } from '@/store/authStore'
import {
  Button, Modal, EmptyState, PageLoader, StatusBadge, Card, RoleGuard,
} from '@/components/ui'
import { formatCurrency, formatDateTime, getStatusLabel, getStatusColor } from '@/utils'
import { StatusPedido, Pedido } from '@/types'
import toast from 'react-hot-toast'

const NEXT_STATUS: Partial<Record<StatusPedido, StatusPedido>> = {
  1: 2, 2: 3, 3: 4, 4: 5,
}

export const PedidosPage: React.FC = () => {
  const qc = useQueryClient()
  const { canAccess } = useAuthStore()
  const [selected, setSelected] = useState<Pedido | null>(null)
  const [showDesconto, setShowDesconto] = useState(false)
  const [desconto, setDesconto] = useState('')
  const [justificativa, setJustificativa] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['pedidos'],
    queryFn: () => pedidosService.listar(),
  })

  const avancarMutation = useMutation({
    mutationFn: ({ id, novoStatus }: { id: number; novoStatus: StatusPedido }) =>
      pedidosService.avancarStatus(id, { novoStatus }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['pedidos'] })
      toast.success('Status atualizado com sucesso!')
      setSelected(null)
    },
    onError: () => toast.error('Erro ao atualizar status.'),
  })

  const descontoMutation = useMutation({
    mutationFn: ({ id }: { id: number }) =>
      pedidosService.aplicarDesconto(id, {
        percentualDesconto: Number(desconto),
        justificativa,
      }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['pedidos'] })
      toast.success('Desconto aplicado!')
      setShowDesconto(false)
      setDesconto('')
      setJustificativa('')
    },
    onError: () => toast.error('Erro ao aplicar desconto.'),
  })

  const nfeMutation = useMutation({
    mutationFn: (id: number) => pedidosService.emitirNotaFiscal(id),
    onSuccess: (nf) => toast.success(`NF-e emitida: ${nf.numero}`),
    onError: () => toast.error('Erro ao emitir NF-e.'),
  })

  const cancelarMutation = useMutation({
    mutationFn: (id: number) =>
      pedidosService.avancarStatus(id, { novoStatus: 6, observacao: 'Cancelado pelo operador' }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['pedidos'] })
      toast.success('Pedido cancelado.')
      setSelected(null)
    },
    onError: () => toast.error('Erro ao cancelar pedido.'),
  })

  const pedidos = data?.items ?? []

  if (isLoading) return <PageLoader />

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Pedidos</h1>
          <p className="page-subtitle">{data?.totalItems ?? 0} pedidos registrados</p>
        </div>
      </div>

      <Card>
        {pedidos.length === 0 ? (
          <EmptyState
            icon="📦"
            title="Nenhum pedido encontrado"
            description="Os pedidos aparecerão aqui quando forem criados."
          />
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th># Pedido</th>
                  <th>Farmácia</th>
                  <th>Status</th>
                  <th>Itens</th>
                  {canAccess('GESTOR') && <th>Valor Total</th>}
                  <th>Data</th>
                  <th>Ações</th>
                </tr>
              </thead>
              <tbody>
                {pedidos.map((p) => (
                  <tr key={p.idPedido} data-testid={`pedido-row-${p.idPedido}`}>
                    <td className="mono">#{p.idPedido.toString().padStart(5, '0')}</td>
                    <td>{p.nomeFarmacia}</td>
                    <td>
                      <StatusBadge colorClass={getStatusColor(p.status)}>
                        {getStatusLabel(p.status)}
                      </StatusBadge>
                    </td>
                    <td>{p.itens.length} item(ns)</td>
                    {canAccess('GESTOR') && (
                      <td>
                        {formatCurrency(p.valorComDesconto)}
                        {p.percentualDesconto > 0 && (
                          <span style={{ fontSize: '0.75rem', color: 'var(--clr-success)', marginLeft: 6 }}>
                            -{p.percentualDesconto}%
                          </span>
                        )}
                      </td>
                    )}
                    <td style={{ color: 'var(--clr-text-2)', fontSize: '0.8125rem' }}>
                      {formatDateTime(p.criadoEm)}
                    </td>
                    <td>
                      <div style={{ display: 'flex', gap: 'var(--space-2)' }}>
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={() => setSelected(p)}
                          data-testid={`btn-detalhe-${p.idPedido}`}
                        >
                          Detalhes
                        </Button>
                        {canAccess('OPERADOR') && NEXT_STATUS[p.status] && (
                          <Button
                            variant="secondary"
                            size="sm"
                            loading={avancarMutation.isPending}
                            onClick={() =>
                              avancarMutation.mutate({
                                id: p.idPedido,
                                novoStatus: NEXT_STATUS[p.status]!,
                              })
                            }
                            data-testid={`btn-avancar-${p.idPedido}`}
                          >
                            Avançar
                          </Button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>

      {/* Detalhe modal */}
      {selected && (
        <Modal title={`Pedido #${selected.idPedido.toString().padStart(5, '0')}`} onClose={() => setSelected(null)}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
            <div style={{ display: 'flex', gap: 'var(--space-3)', flexWrap: 'wrap' }}>
              <StatusBadge colorClass={getStatusColor(selected.status)}>
                {getStatusLabel(selected.status)}
              </StatusBadge>
              <span style={{ fontSize: '0.875rem', color: 'var(--clr-text-2)' }}>
                {selected.nomeFarmacia}
              </span>
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Medicamento</th>
                    <th>Qtd</th>
                    {canAccess('GESTOR') && <th>Unitário</th>}
                    {canAccess('GESTOR') && <th>Subtotal</th>}
                  </tr>
                </thead>
                <tbody>
                  {selected.itens.map((item) => (
                    <tr key={item.idMedicamento}>
                      <td>{item.nomeMedicamento}</td>
                      <td>{item.quantidade}</td>
                      {canAccess('GESTOR') && <td>{formatCurrency(item.precoUnitario)}</td>}
                      {canAccess('GESTOR') && <td>{formatCurrency(item.subtotal)}</td>}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            {canAccess('GESTOR') && (
              <div style={{ textAlign: 'right', color: 'var(--clr-text-2)', fontSize: '0.875rem' }}>
                Total:{' '}
                <strong style={{ color: 'var(--clr-text)', fontFamily: 'var(--font-display)' }}>
                  {formatCurrency(selected.valorComDesconto)}
                </strong>
                {selected.percentualDesconto > 0 && (
                  <span style={{ color: 'var(--clr-success)', marginLeft: 8 }}>
                    (-{selected.percentualDesconto}%)
                  </span>
                )}
              </div>
            )}

            <div style={{ display: 'flex', gap: 'var(--space-3)', flexWrap: 'wrap' }}>
              <RoleGuard minRole="GESTOR">
                <Button
                  variant="secondary"
                  size="sm"
                  onClick={() => setShowDesconto(true)}
                  data-testid="btn-desconto"
                >
                  🏷️ Desconto
                </Button>
              </RoleGuard>

              <RoleGuard minRole="OPERADOR">
                <Button
                  variant="secondary"
                  size="sm"
                  loading={nfeMutation.isPending}
                  onClick={() => nfeMutation.mutate(selected.idPedido)}
                  data-testid="btn-nfe"
                >
                  🧾 Emitir NF-e
                </Button>
              </RoleGuard>

              {(selected.status === 1 || selected.status === 2) && (
                <RoleGuard minRole="OPERADOR">
                  <Button
                    variant="danger"
                    size="sm"
                    loading={cancelarMutation.isPending}
                    onClick={() => cancelarMutation.mutate(selected.idPedido)}
                    data-testid="btn-cancelar"
                  >
                    Cancelar Pedido
                  </Button>
                </RoleGuard>
              )}
            </div>
          </div>
        </Modal>
      )}

      {/* Desconto modal */}
      {showDesconto && selected && (
        <Modal title="Aplicar Desconto" onClose={() => setShowDesconto(false)}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
            <div className="form-group">
              <label className="form-label">Percentual (%)</label>
              <input
                type="number"
                className="form-input"
                min={1}
                max={100}
                value={desconto}
                onChange={(e) => setDesconto(e.target.value)}
                placeholder="Ex: 10"
                data-testid="input-desconto"
              />
            </div>
            <div className="form-group">
              <label className="form-label">Justificativa</label>
              <textarea
                className="form-textarea"
                rows={3}
                value={justificativa}
                onChange={(e) => setJustificativa(e.target.value)}
                placeholder="Motivo do desconto..."
                data-testid="input-justificativa"
              />
            </div>
            <div style={{ display: 'flex', gap: 'var(--space-3)', justifyContent: 'flex-end' }}>
              <Button variant="secondary" size="sm" onClick={() => setShowDesconto(false)}>
                Cancelar
              </Button>
              <Button
                size="sm"
                loading={descontoMutation.isPending}
                onClick={() => descontoMutation.mutate({ id: selected.idPedido })}
                data-testid="btn-confirmar-desconto"
              >
                Aplicar
              </Button>
            </div>
          </div>
        </Modal>
      )}
    </div>
  )
}
