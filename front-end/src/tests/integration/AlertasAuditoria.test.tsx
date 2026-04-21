import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AlertasPage, AuditoriaPage } from '@/pages/alertas/AlertasAuditoriaPages'
import { useAuthStore } from '@/store/authStore'

const wrap = (Component: React.FC) => {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter>
        <Component />
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('AlertasPage', () => {
  beforeEach(() => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Admin', perfil: 'OPERADOR', isAuthenticated: true })
  })

  it('renders page title', async () => {
    wrap(AlertasPage)
    await waitFor(() => {
      expect(screen.getByText('Alertas')).toBeInTheDocument()
    })
  })

  it('renders alert items from API', async () => {
    wrap(AlertasPage)
    await waitFor(() => {
      expect(screen.getByText(/Dipirona 1g abaixo do estoque mínimo/i)).toBeInTheDocument()
      expect(screen.getByText(/Dipirona 1g vence em 30 dias/i)).toBeInTheDocument()
    })
  })

  it('shows badge type for each alert', async () => {
    wrap(AlertasPage)
    await waitFor(() => {
      expect(screen.getByText(/Estoque Baixo/i)).toBeInTheDocument()
      expect(screen.getByText(/Vencimento Próximo/i)).toBeInTheDocument()
    })
  })

  it('shows resolver button for unresolved alerts', async () => {
    wrap(AlertasPage)
    await waitFor(() => {
      const resolverBtns = screen.getAllByText('Resolver')
      expect(resolverBtns.length).toBe(2)
    })
  })

  it('shows active alert count in subtitle', async () => {
    wrap(AlertasPage)
    await waitFor(() => {
      expect(screen.getByText(/2 alerta\(s\) ativo\(s\)/i)).toBeInTheDocument()
    })
  })

  it('calls resolver on button click', async () => {
    wrap(AlertasPage)
    await waitFor(() => screen.getByTestId('btn-resolver-1'))
    fireEvent.click(screen.getByTestId('btn-resolver-1'))
    // mutation fires — just assert no crash
    await waitFor(() => {
      expect(screen.getByTestId('btn-resolver-1')).toBeInTheDocument()
    })
  })
})

describe('AuditoriaPage', () => {
  beforeEach(() => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Gestor', perfil: 'GESTOR', isAuthenticated: true })
  })

  it('renders page title', async () => {
    wrap(AuditoriaPage)
    await waitFor(() => {
      expect(screen.getByText('Auditoria')).toBeInTheDocument()
    })
  })

  it('renders log entries from API', async () => {
    wrap(AuditoriaPage)
    await waitFor(() => {
      expect(screen.getByText('StatusAlterado')).toBeInTheDocument()
      expect(screen.getByText('Admin')).toBeInTheDocument()
    })
  })

  it('shows entidade badge in table', async () => {
    wrap(AuditoriaPage)
    await waitFor(() => {
      expect(screen.getByText('Pedido')).toBeInTheDocument()
    })
  })

  it('shows usuario perfil badge', async () => {
    wrap(AuditoriaPage)
    await waitFor(() => {
      expect(screen.getByText('ADMIN')).toBeInTheDocument()
    })
  })

  it('renders detalhes text', async () => {
    wrap(AuditoriaPage)
    await waitFor(() => {
      expect(screen.getByText(/Status alterado de Pendente para Confirmado/i)).toBeInTheDocument()
    })
  })

  it('shows subtitle about immutability', async () => {
    wrap(AuditoriaPage)
    await waitFor(() => {
      expect(screen.getByText(/Histórico imutável/i)).toBeInTheDocument()
    })
  })
})
