import React from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { alertasService, auditoriaService } from '@/services/index'
import { Button, Card, EmptyState, PageLoader, Badge } from '@/components/ui'
import { formatDateTime } from '@/utils'
import toast from 'react-hot-toast'

// ─── Alertas Page ─────────────────────────────────────────────────────────────
export const AlertasPage: React.FC = () => {
  const qc = useQueryClient()

  const { data: alertas = [], isLoading } = useQuery({
    queryKey: ['alertas'],
    queryFn: () => alertasService.listar(),
  })

  const resolverMutation = useMutation({
    mutationFn: (id: number) => alertasService.resolver(id),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['alertas'] })
      toast.success('Alerta resolvido!')
    },
    onError: () => toast.error('Erro ao resolver alerta.'),
  })

  const tipoLabel = (tipo: string) => {
    const map: Record<string, string> = {
      estoque_baixo: '📉 Estoque Baixo',
      vencimento_proximo: '📅 Vencimento Próximo',
      vencimento_critico: '🔴 Vencimento Crítico',
      pedido: '📦 Pedido',
    }
    return map[tipo] ?? tipo
  }

  const tipoVariant = (tipo: string): 'danger' | 'warn' | 'neutral' => {
    if (tipo === 'vencimento_critico' || tipo === 'estoque_baixo') return 'danger'
    if (tipo === 'vencimento_proximo') return 'warn'
    return 'neutral'
  }

  if (isLoading) return <PageLoader />

  const ativos = alertas.filter((a) => !a.resolvido)

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Alertas</h1>
          <p className="page-subtitle">{ativos.length} alerta(s) ativo(s)</p>
        </div>
      </div>

      <Card>
        {alertas.length === 0 ? (
          <EmptyState
            icon="✅"
            title="Nenhum alerta ativo"
            description="Tudo em ordem no sistema."
          />
        ) : (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-4)' }}>
            {alertas.map((a) => (
              <div
                key={a.idAlerta}
                data-testid={`alerta-${a.idAlerta}`}
                style={{
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'space-between',
                  padding: 'var(--space-4) var(--space-5)',
                  background: 'var(--clr-surface-2)',
                  borderRadius: 'var(--radius-md)',
                  border: '1px solid var(--clr-border)',
                  opacity: a.resolvido ? 0.5 : 1,
                  gap: 'var(--space-4)',
                  flexWrap: 'wrap',
                }}
              >
                <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-4)', flex: 1 }}>
                  <Badge variant={tipoVariant(a.tipo)}>{tipoLabel(a.tipo)}</Badge>
                  <div>
                    <p style={{ fontSize: '0.875rem', fontWeight: 500 }}>{a.mensagem}</p>
                    <p style={{ fontSize: '0.75rem', color: 'var(--clr-text-3)' }}>
                      {formatDateTime(a.criadoEm)}
                    </p>
                  </div>
                </div>
                {!a.resolvido && (
                  <Button
                    variant="secondary"
                    size="sm"
                    loading={resolverMutation.isPending}
                    onClick={() => resolverMutation.mutate(a.idAlerta)}
                    data-testid={`btn-resolver-${a.idAlerta}`}
                  >
                    Resolver
                  </Button>
                )}
                {a.resolvido && (
                  <Badge variant="ok">Resolvido</Badge>
                )}
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  )
}

// ─── Auditoria Page ───────────────────────────────────────────────────────────
export const AuditoriaPage: React.FC = () => {
  const { data, isLoading } = useQuery({
    queryKey: ['auditoria'],
    queryFn: () => auditoriaService.listar(),
  })

  if (isLoading) return <PageLoader />

  const logs = data?.items ?? []

  return (
    <div>
      <div className="page-header">
        <div>
          <h1 className="page-title">Auditoria</h1>
          <p className="page-subtitle">
            Histórico imutável de todas as operações do sistema
          </p>
        </div>
      </div>

      <Card>
        {logs.length === 0 ? (
          <EmptyState icon="🔍" title="Nenhum log encontrado" />
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Data/Hora</th>
                  <th>Entidade</th>
                  <th>Ação</th>
                  <th>Usuário</th>
                  <th>Perfil</th>
                  <th>Detalhes</th>
                </tr>
              </thead>
              <tbody>
                {logs.map((log) => (
                  <tr key={log.idLog} data-testid={`log-row-${log.idLog}`}>
                    <td className="mono" style={{ fontSize: '0.8125rem', color: 'var(--clr-text-2)' }}>
                      {formatDateTime(log.criadoEm)}
                    </td>
                    <td>
                      <Badge variant="neutral">{log.entidade}</Badge>
                    </td>
                    <td style={{ fontWeight: 500 }}>{log.acao}</td>
                    <td>{log.usuarioNome}</td>
                    <td>
                      <Badge variant={log.usuarioPerfil === 'ADMIN' ? 'danger' : 'neutral'}>
                        {log.usuarioPerfil}
                      </Badge>
                    </td>
                    <td style={{ fontSize: '0.8125rem', color: 'var(--clr-text-2)', maxWidth: 280 }}>
                      {log.detalhes}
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
