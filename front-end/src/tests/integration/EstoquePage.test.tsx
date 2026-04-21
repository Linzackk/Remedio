import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { EstoquePage } from '@/pages/estoque/EstoquePage'
import { useAuthStore } from '@/store/authStore'

const renderEstoque = () => {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter>
        <EstoquePage />
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('EstoquePage', () => {
  beforeEach(() => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Admin', perfil: 'OPERADOR', isAuthenticated: true })
  })

  it('renders page title', async () => {
    renderEstoque()
    await waitFor(() => {
      expect(screen.getByText('Estoque')).toBeInTheDocument()
    })
  })

  it('renders estoque items after loading', async () => {
    renderEstoque()
    await waitFor(() => {
      expect(screen.getByText('Paracetamol 500mg')).toBeInTheDocument()
      expect(screen.getByText('Dipirona 1g')).toBeInTheDocument()
    })
  })

  it('shows critico alert banner for low stock items', async () => {
    renderEstoque()
    await waitFor(() => {
      expect(screen.getByText(/estoque crítico/i)).toBeInTheDocument()
      expect(screen.getByText(/Dipirona 1g/i)).toBeInTheDocument()
    })
  })

  it('opens ajuste modal when clicking btn-ajuste', async () => {
    renderEstoque()
    await waitFor(() => screen.getByTestId('btn-ajuste'))
    fireEvent.click(screen.getByTestId('btn-ajuste'))
    expect(screen.getByText('Ajuste de Estoque')).toBeInTheDocument()
  })

  it('closes ajuste modal when clicking Cancelar', async () => {
    renderEstoque()
    await waitFor(() => screen.getByTestId('btn-ajuste'))
    fireEvent.click(screen.getByTestId('btn-ajuste'))
    fireEvent.click(screen.getByText('Cancelar'))
    await waitFor(() => {
      expect(screen.queryByText('Ajuste de Estoque')).not.toBeInTheDocument()
    })
  })

  it('confirm button is disabled when fields are empty', async () => {
    renderEstoque()
    await waitFor(() => screen.getByTestId('btn-ajuste'))
    fireEvent.click(screen.getByTestId('btn-ajuste'))
    expect(screen.getByTestId('btn-confirmar-ajuste')).toBeDisabled()
  })

  it('shows lote column', async () => {
    renderEstoque()
    await waitFor(() => {
      expect(screen.getByText('LOTE-2024-001')).toBeInTheDocument()
    })
  })

  it('shows status badges for each estoque item', async () => {
    renderEstoque()
    await waitFor(() => {
      const normalBadges = screen.getAllByText('Normal')
      const criticoBadges = screen.getAllByText('Crítico')
      expect(normalBadges.length).toBeGreaterThan(0)
      expect(criticoBadges.length).toBeGreaterThan(0)
    })
  })
})
