import React from 'react'
import { useQuery } from '@tanstack/react-query'
import { pedidosService } from '@/services/pedidosService'
import { estoqueService } from '@/services/estoqueService'
import { alertasService } from '@/services/index'
import { useAuthStore } from '@/store/authStore'
import { PageLoader, Card, StatusBadge } from '@/components/ui'
import { formatCurrency, formatDateTime, getStatusLabel, getStatusColor } from '@/utils'

export const DashboardPage: React.FC = () => {
  const { nomeUsuario, canAccess } = useAuthStore()

  const { data: pedidosData } = useQuery({
    queryKey: ['pedidos'],
    queryFn: () => pedidosService.listar(),
  })

  const { data: estoqueData } = useQuery({
    queryKey: ['estoque'],
    queryFn: () => estoqueService.listar(),
    enabled: canAccess('OPERADOR'),
  })

  const { data: alertas } = useQuery({
    queryKey: ['alertas'],
    queryFn: () => alertasService.listar(),
    enabled: canAccess('OPERADOR'),
  })

  const pedidos = pedidosData?.items ?? []
  const estoque = estoqueData ?? []
  const alertasAtivos = alertas?.filter((a) => !a.resolvido) ?? []

  const estoquesCriticos = estoque.filter((e) => e.statusAlerta === 'critico')
  const pedidosPendentes = pedidos.filter((p) => p.status === 1)
  const totalPedidos = pedidosData?.totalItems ?? 0

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Dashboard</h1>
          <p className="page-subtitle">Bem-vindo de volta, {nomeUsuario} 👋</p>
        </div>
      </div>

      {/* Stats Grid */}
      <div className="stat-grid" data-testid="stat-grid">
        <div className="stat-card primary">
          <div className="stat-icon primary">📦</div>
          <div className="stat-value">{totalPedidos}</div>
          <div className="stat-label">Total de Pedidos</div>
          <div className="stat-sub">{pedidosPendentes.length} pendentes</div>
        </div>

        {canAccess('OPERADOR') && (
          <>
            <div className="stat-card danger">
              <div className="stat-icon danger">⚠️</div>
              <div className="stat-value">{estoquesCriticos.length}</div>
              <div className="stat-label">Estoques Críticos</div>
              <div className="stat-sub">Abaixo do mínimo</div>
            </div>

            <div className="stat-card warn">
              <div className="stat-icon warn">🔔</div>
              <div className="stat-value">{alertasAtivos.length}</div>
              <div className="stat-label">Alertas Ativos</div>
              <div className="stat-sub">Precisam de atenção</div>
            </div>

            <div className="stat-card">
              <div className="stat-icon success">🗃️</div>
              <div className="stat-value">{estoque.length}</div>
              <div className="stat-label">Medicamentos</div>
              <div className="stat-sub">Em estoque</div>
            </div>
          </>
        )}
      </div>

      {/* Recent orders */}
      <Card title="Pedidos Recentes" action={
        <a href="/pedidos" className="btn btn-ghost btn-sm">Ver todos →</a>
      }>
        {pedidos.length === 0 ? (
          <div className="empty-state" style={{ padding: 'var(--space-8)' }}>
            <div className="empty-icon">📭</div>
            <p className="empty-title">Nenhum pedido ainda</p>
          </div>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th># Pedido</th>
                  <th>Farmácia</th>
                  <th>Status</th>
                  {canAccess('GESTOR') && <th>Valor</th>}
                  <th>Data</th>
                </tr>
              </thead>
              <tbody>
                {pedidos.slice(0, 5).map((p) => (
                  <tr key={p.idPedido}>
                    <td className="mono">#{p.idPedido.toString().padStart(5, '0')}</td>
                    <td>{p.nomeFarmacia}</td>
                    <td>
                      <StatusBadge colorClass={getStatusColor(p.status)}>
                        {getStatusLabel(p.status)}
                      </StatusBadge>
                    </td>
                    {canAccess('GESTOR') && <td>{formatCurrency(p.valorComDesconto)}</td>}
                    <td style={{ color: 'var(--clr-text-2)', fontSize: '0.8125rem' }}>
                      {formatDateTime(p.criadoEm)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>
    </div>
  )
}
