import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { FarmaciasPage } from '@/pages/farmacias/FarmaciasPage'
import { useAuthStore } from '@/store/authStore'

const renderFarmacias = () => {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter>
        <FarmaciasPage />
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('FarmaciasPage', () => {
  beforeEach(() => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Gestor', perfil: 'GESTOR', isAuthenticated: true })
  })

  it('renders page title', async () => {
    renderFarmacias()
    await waitFor(() => {
      expect(screen.getByText('Farmácias')).toBeInTheDocument()
    })
  })

  it('renders farmacia items from API', async () => {
    renderFarmacias()
    await waitFor(() => {
      expect(screen.getByText('Drogaria SP')).toBeInTheDocument()
      expect(screen.getByText('Drogaria São Paulo Ltda')).toBeInTheDocument()
    })
  })

  it('shows CNPJ formatted', async () => {
    renderFarmacias()
    await waitFor(() => {
      expect(screen.getByText('12.345.678/0001-90')).toBeInTheDocument()
    })
  })

  it('shows Ativa badge for active farmacia', async () => {
    renderFarmacias()
    await waitFor(() => {
      expect(screen.getByText('Ativa')).toBeInTheDocument()
    })
  })

  it('opens form modal on btn-nova-farmacia click', async () => {
    renderFarmacias()
    await waitFor(() => screen.getByTestId('btn-nova-farmacia'))
    fireEvent.click(screen.getByTestId('btn-nova-farmacia'))
    expect(screen.getByText('Cadastrar Farmácia')).toBeInTheDocument()
  })

  it('closes modal when clicking Cancelar', async () => {
    renderFarmacias()
    await waitFor(() => screen.getByTestId('btn-nova-farmacia'))
    fireEvent.click(screen.getByTestId('btn-nova-farmacia'))
    fireEvent.click(screen.getByText('Cancelar'))
    await waitFor(() => {
      expect(screen.queryByText('Cadastrar Farmácia')).not.toBeInTheDocument()
    })
  })

  it('shows validation error for empty CNPJ on submit', async () => {
    renderFarmacias()
    await waitFor(() => screen.getByTestId('btn-nova-farmacia'))
    fireEvent.click(screen.getByTestId('btn-nova-farmacia'))
    fireEvent.click(screen.getByTestId('btn-salvar-farmacia'))
    await waitFor(() => {
      expect(screen.getByText('CNPJ inválido')).toBeInTheDocument()
    })
  })

  it('shows email validation error for invalid email on submit', async () => {
    renderFarmacias()
    await waitFor(() => screen.getByTestId('btn-nova-farmacia'))
    fireEvent.click(screen.getByTestId('btn-nova-farmacia'))

    await userEvent.type(screen.getByTestId('input-email'), 'invalidemail')
    fireEvent.click(screen.getByTestId('btn-salvar-farmacia'))

    await waitFor(() => {
      expect(screen.getByText('Email inválido')).toBeInTheDocument()
    })
  })

  it('shows farmacia count in subtitle', async () => {
    renderFarmacias()
    await waitFor(() => {
      expect(screen.getByText(/1 farmácias cadastradas/i)).toBeInTheDocument()
    })
  })
})
