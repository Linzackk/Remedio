import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { PedidosPage } from '@/pages/pedidos/PedidosPage'
import { useAuthStore } from '@/store/authStore'

const renderPedidos = (perfil: 'ADMIN' | 'GESTOR' | 'OPERADOR' | 'FARMACIA' = 'GESTOR') => {
  useAuthStore.setState({ token: 't', nomeUsuario: 'User', perfil, isAuthenticated: true })
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter>
        <PedidosPage />
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('PedidosPage', () => {
  beforeEach(() => {
    localStorage.clear()
  })

  it('renders page title', async () => {
    renderPedidos()
    await waitFor(() => {
      expect(screen.getByText('Pedidos')).toBeInTheDocument()
    })
  })

  it('renders pedido rows from API', async () => {
    renderPedidos()
    await waitFor(() => {
      expect(screen.getByTestId('pedido-row-1')).toBeInTheDocument()
      expect(screen.getByText('Drogaria SP')).toBeInTheDocument()
    })
  })

  it('renders status badge Pendente', async () => {
    renderPedidos()
    await waitFor(() => {
      expect(screen.getByText('Pendente')).toBeInTheDocument()
    })
  })

  it('renders total count in subtitle', async () => {
    renderPedidos()
    await waitFor(() => {
      expect(screen.getByText(/1 pedidos registrados/i)).toBeInTheDocument()
    })
  })

  it('shows valor total for GESTOR role', async () => {
    renderPedidos('GESTOR')
    await waitFor(() => {
      expect(screen.getByText('Valor Total')).toBeInTheDocument()
    })
  })

  it('hides valor total for FARMACIA role', async () => {
    renderPedidos('FARMACIA')
    await waitFor(() => {
      expect(screen.queryByText('Valor Total')).not.toBeInTheDocument()
    })
  })

  it('opens detail modal on Detalhes click', async () => {
    renderPedidos()
    await waitFor(() => screen.getByTestId('btn-detalhe-1'))
    fireEvent.click(screen.getByTestId('btn-detalhe-1'))
    await waitFor(() => {
      expect(screen.getByText(/Pedido #00001/i)).toBeInTheDocument()
    })
  })

  it('closes detail modal on ✕ click', async () => {
    renderPedidos()
    await waitFor(() => screen.getByTestId('btn-detalhe-1'))
    fireEvent.click(screen.getByTestId('btn-detalhe-1'))
    await waitFor(() => screen.getByLabelText('Fechar'))
    fireEvent.click(screen.getByLabelText('Fechar'))
    await waitFor(() => {
      expect(screen.queryByText(/Pedido #00001/i)).not.toBeInTheDocument()
    })
  })

  it('shows Avançar button for OPERADOR on pending pedidos', async () => {
    renderPedidos('OPERADOR')
    await waitFor(() => {
      expect(screen.getByTestId('btn-avancar-1')).toBeInTheDocument()
    })
  })

  it('does not show Avançar for FARMACIA', async () => {
    renderPedidos('FARMACIA')
    await waitFor(() => {
      expect(screen.queryByTestId('btn-avancar-1')).not.toBeInTheDocument()
    })
  })

  it('shows Desconto button in modal for GESTOR', async () => {
    renderPedidos('GESTOR')
    await waitFor(() => screen.getByTestId('btn-detalhe-1'))
    fireEvent.click(screen.getByTestId('btn-detalhe-1'))
    await waitFor(() => {
      expect(screen.getByTestId('btn-desconto')).toBeInTheDocument()
    })
  })

  it('opens desconto sub-modal on Desconto click', async () => {
    renderPedidos('GESTOR')
    await waitFor(() => screen.getByTestId('btn-detalhe-1'))
    fireEvent.click(screen.getByTestId('btn-detalhe-1'))
    await waitFor(() => screen.getByTestId('btn-desconto'))
    fireEvent.click(screen.getByTestId('btn-desconto'))
    await waitFor(() => {
      expect(screen.getByText('Aplicar Desconto')).toBeInTheDocument()
    })
  })

  it('shows NF-e button in modal for OPERADOR+', async () => {
    renderPedidos('OPERADOR')
    await waitFor(() => screen.getByTestId('btn-detalhe-1'))
    fireEvent.click(screen.getByTestId('btn-detalhe-1'))
    await waitFor(() => {
      expect(screen.getByTestId('btn-nfe')).toBeInTheDocument()
    })
  })

  it('shows Cancelar button for pending pedido in modal', async () => {
    renderPedidos('OPERADOR')
    await waitFor(() => screen.getByTestId('btn-detalhe-1'))
    fireEvent.click(screen.getByTestId('btn-detalhe-1'))
    await waitFor(() => {
      expect(screen.getByTestId('btn-cancelar')).toBeInTheDocument()
    })
  })
})
