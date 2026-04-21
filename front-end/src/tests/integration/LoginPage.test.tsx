import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { LoginPage } from '@/pages/auth/LoginPage'
import { useAuthStore } from '@/store/authStore'

const mockNavigate = vi.fn()
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom')
  return { ...actual, useNavigate: () => mockNavigate }
})

const renderLogin = () =>
  render(
    <MemoryRouter>
      <LoginPage />
    </MemoryRouter>
  )

describe('LoginPage', () => {
  beforeEach(() => {
    localStorage.clear()
    useAuthStore.setState({ token: null, nomeUsuario: null, perfil: null, isAuthenticated: false })
    mockNavigate.mockClear()
  })

  it('renders login form elements', () => {
    renderLogin()
    expect(screen.getByTestId('input-email')).toBeInTheDocument()
    expect(screen.getByTestId('input-senha')).toBeInTheDocument()
    expect(screen.getByTestId('btn-login')).toBeInTheDocument()
  })

  it('renders brand hero section', () => {
    renderLogin()
    expect(screen.getByText(/REMÉDIO/i)).toBeInTheDocument()
    expect(screen.getByText(/Portal de autoatendimento/i)).toBeInTheDocument()
  })

  it('shows validation error when submitting empty form', async () => {
    renderLogin()
    fireEvent.click(screen.getByTestId('btn-login'))
    await waitFor(() => {
      expect(screen.getByText(/Preencha todos os campos/i)).toBeInTheDocument()
    })
  })

  it('shows invalid email error', async () => {
    renderLogin()
    await userEvent.type(screen.getByTestId('input-email'), 'not-an-email')
    await userEvent.type(screen.getByTestId('input-senha'), 'somepassword')
    fireEvent.click(screen.getByTestId('btn-login'))
    await waitFor(() => {
      expect(screen.getByText(/Email inválido/i)).toBeInTheDocument()
    })
  })

  it('navigates to dashboard on successful login', async () => {
    renderLogin()
    await userEvent.type(screen.getByTestId('input-email'), 'admin@remedio.com')
    await userEvent.type(screen.getByTestId('input-senha'), 'Admin@123')
    fireEvent.click(screen.getByTestId('btn-login'))
    await waitFor(() => {
      expect(mockNavigate).toHaveBeenCalledWith('/dashboard')
    })
  })

  it('shows error message on invalid credentials', async () => {
    renderLogin()
    await userEvent.type(screen.getByTestId('input-email'), 'wrong@email.com')
    await userEvent.type(screen.getByTestId('input-senha'), 'wrongpass')
    fireEvent.click(screen.getByTestId('btn-login'))
    await waitFor(() => {
      expect(screen.getByText(/Credenciais inválidas/i)).toBeInTheDocument()
    })
  })

  it('sets auth store after successful login', async () => {
    renderLogin()
    await userEvent.type(screen.getByTestId('input-email'), 'admin@remedio.com')
    await userEvent.type(screen.getByTestId('input-senha'), 'Admin@123')
    fireEvent.click(screen.getByTestId('btn-login'))
    await waitFor(() => {
      const state = useAuthStore.getState()
      expect(state.isAuthenticated).toBe(true)
      expect(state.perfil).toBe('ADMIN')
    })
  })

  it('submits on Enter key press', async () => {
    renderLogin()
    await userEvent.type(screen.getByTestId('input-email'), 'admin@remedio.com')
    await userEvent.type(screen.getByTestId('input-senha'), 'Admin@123')
    fireEvent.keyDown(screen.getByTestId('input-senha'), { key: 'Enter' })
    await waitFor(() => {
      expect(mockNavigate).toHaveBeenCalledWith('/dashboard')
    })
  })
})
