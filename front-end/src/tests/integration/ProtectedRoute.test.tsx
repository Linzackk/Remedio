import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter, Routes, Route } from 'react-router-dom'
import { ProtectedRoute, RoleGuard } from '@/components/auth/ProtectedRoute'
import { useAuthStore } from '@/store/authStore'

const setup = (isAuth: boolean, perfil?: 'ADMIN' | 'GESTOR' | 'OPERADOR' | 'FARMACIA') => {
  if (isAuth && perfil) {
    useAuthStore.setState({ token: 'tok', nomeUsuario: 'User', perfil, isAuthenticated: true })
  } else {
    useAuthStore.setState({ token: null, nomeUsuario: null, perfil: null, isAuthenticated: false })
  }
}

describe('ProtectedRoute', () => {
  beforeEach(() => localStorage.clear())

  it('redirects unauthenticated user to /login', () => {
    setup(false)
    render(
      <MemoryRouter initialEntries={['/dashboard']}>
        <Routes>
          <Route path="/login" element={<div>Login Page</div>} />
          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <div>Dashboard</div>
              </ProtectedRoute>
            }
          />
        </Routes>
      </MemoryRouter>
    )
    expect(screen.getByText('Login Page')).toBeInTheDocument()
    expect(screen.queryByText('Dashboard')).not.toBeInTheDocument()
  })

  it('renders children for authenticated user', () => {
    setup(true, 'ADMIN')
    render(
      <MemoryRouter>
        <ProtectedRoute>
          <div>Área Protegida</div>
        </ProtectedRoute>
      </MemoryRouter>
    )
    expect(screen.getByText('Área Protegida')).toBeInTheDocument()
  })
})

describe('RoleGuard', () => {
  it('renders children when user has sufficient role', () => {
    setup(true, 'ADMIN')
    render(
      <MemoryRouter>
        <RoleGuard minRole="GESTOR">
          <div>Gestão</div>
        </RoleGuard>
      </MemoryRouter>
    )
    expect(screen.getByText('Gestão')).toBeInTheDocument()
  })

  it('shows access denied when user has insufficient role', () => {
    setup(true, 'FARMACIA')
    render(
      <MemoryRouter>
        <RoleGuard minRole="GESTOR">
          <div>Gestão</div>
        </RoleGuard>
      </MemoryRouter>
    )
    expect(screen.queryByText('Gestão')).not.toBeInTheDocument()
    expect(screen.getByText(/Acesso restrito/i)).toBeInTheDocument()
  })

  it('renders custom fallback when provided', () => {
    setup(true, 'FARMACIA')
    render(
      <MemoryRouter>
        <RoleGuard minRole="ADMIN" fallback={<div>Sem permissão customizado</div>}>
          <div>Admin area</div>
        </RoleGuard>
      </MemoryRouter>
    )
    expect(screen.getByText('Sem permissão customizado')).toBeInTheDocument()
  })

  it('OPERADOR can access OPERADOR routes', () => {
    setup(true, 'OPERADOR')
    render(
      <MemoryRouter>
        <RoleGuard minRole="OPERADOR">
          <div>Operador content</div>
        </RoleGuard>
      </MemoryRouter>
    )
    expect(screen.getByText('Operador content')).toBeInTheDocument()
  })

  it('FARMACIA cannot access OPERADOR routes', () => {
    setup(true, 'FARMACIA')
    render(
      <MemoryRouter>
        <RoleGuard minRole="OPERADOR">
          <div>Operador content</div>
        </RoleGuard>
      </MemoryRouter>
    )
    expect(screen.queryByText('Operador content')).not.toBeInTheDocument()
  })
})
