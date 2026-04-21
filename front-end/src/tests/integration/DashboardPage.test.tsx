import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { DashboardPage } from '@/pages/dashboard/DashboardPage'
import { useAuthStore } from '@/store/authStore'

const renderDashboard = (perfil: 'ADMIN' | 'GESTOR' | 'OPERADOR' | 'FARMACIA' = 'ADMIN') => {
  useAuthStore.setState({ token: 't', nomeUsuario: 'João Admin', perfil, isAuthenticated: true })
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter>
        <DashboardPage />
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('DashboardPage', () => {
  beforeEach(() => localStorage.clear())

  it('renders page title', async () => {
    renderDashboard()
    await waitFor(() => {
      expect(screen.getByText('Dashboard')).toBeInTheDocument()
    })
  })

  it('shows welcome message with user name', async () => {
    renderDashboard()
    await waitFor(() => {
      expect(screen.getByText(/Bem-vindo de volta, João Admin/i)).toBeInTheDocument()
    })
  })

  it('renders stat grid', async () => {
    renderDashboard()
    await waitFor(() => {
      expect(screen.getByTestId('stat-grid')).toBeInTheDocument()
    })
  })

  it('shows total pedidos stat', async () => {
    renderDashboard()
    await waitFor(() => {
      expect(screen.getByText('Total de Pedidos')).toBeInTheDocument()
    })
  })

  it('shows estoque critico stat for OPERADOR+', async () => {
    renderDashboard('OPERADOR')
    await waitFor(() => {
      expect(screen.getByText('Estoques Críticos')).toBeInTheDocument()
    })
  })

  it('shows alertas stat for OPERADOR+', async () => {
    renderDashboard('OPERADOR')
    await waitFor(() => {
      expect(screen.getByText('Alertas Ativos')).toBeInTheDocument()
    })
  })

  it('does not show estoque stats for FARMACIA', async () => {
    renderDashboard('FARMACIA')
    await waitFor(() => {
      expect(screen.queryByText('Estoques Críticos')).not.toBeInTheDocument()
      expect(screen.queryByText('Alertas Ativos')).not.toBeInTheDocument()
    })
  })

  it('renders recent orders table for GESTOR+ with Valor column', async () => {
    renderDashboard('GESTOR')
    await waitFor(() => {
      expect(screen.getByText('Pedidos Recentes')).toBeInTheDocument()
      expect(screen.getByText('Drogaria SP')).toBeInTheDocument()
      expect(screen.getByText('Valor')).toBeInTheDocument()
    })
  })

  it('hides Valor column for FARMACIA', async () => {
    renderDashboard('FARMACIA')
    await waitFor(() => {
      expect(screen.getByText('Pedidos Recentes')).toBeInTheDocument()
      expect(screen.queryByText('Valor')).not.toBeInTheDocument()
    })
  })

  it('shows Ver todos link', async () => {
    renderDashboard()
    await waitFor(() => {
      expect(screen.getByText(/Ver todos/i)).toBeInTheDocument()
    })
  })
})
