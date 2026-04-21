import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { Sidebar } from '@/components/layout/Sidebar'
import { useAuthStore } from '@/store/authStore'

const renderSidebar = (alertCount = 0) =>
  render(
    <MemoryRouter>
      <Sidebar alertCount={alertCount} />
    </MemoryRouter>
  )

describe('Sidebar', () => {
  beforeEach(() => {
    localStorage.clear()
  })

  it('renders logo', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Admin', perfil: 'ADMIN', isAuthenticated: true })
    renderSidebar()
    expect(screen.getByText(/MÉDIO/i)).toBeInTheDocument()
  })

  it('shows all nav items for ADMIN', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Admin', perfil: 'ADMIN', isAuthenticated: true })
    renderSidebar()
    expect(screen.getByText('Dashboard')).toBeInTheDocument()
    expect(screen.getByText('Pedidos')).toBeInTheDocument()
    expect(screen.getByText('Estoque')).toBeInTheDocument()
    expect(screen.getByText('Farmácias')).toBeInTheDocument()
    expect(screen.getByText('Alertas')).toBeInTheDocument()
    expect(screen.getByText('Auditoria')).toBeInTheDocument()
  })

  it('hides restricted items for FARMACIA role', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Farmácia', perfil: 'FARMACIA', isAuthenticated: true })
    renderSidebar()
    expect(screen.getByText('Dashboard')).toBeInTheDocument()
    expect(screen.getByText('Pedidos')).toBeInTheDocument()
    expect(screen.queryByText('Estoque')).not.toBeInTheDocument()
    expect(screen.queryByText('Farmácias')).not.toBeInTheDocument()
    expect(screen.queryByText('Auditoria')).not.toBeInTheDocument()
  })

  it('shows OPERADOR items for OPERADOR role', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Op', perfil: 'OPERADOR', isAuthenticated: true })
    renderSidebar()
    expect(screen.getByText('Estoque')).toBeInTheDocument()
    expect(screen.getByText('Alertas')).toBeInTheDocument()
    expect(screen.queryByText('Farmácias')).not.toBeInTheDocument()
    expect(screen.queryByText('Auditoria')).not.toBeInTheDocument()
  })

  it('shows alert badge when alertCount > 0', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Admin', perfil: 'ADMIN', isAuthenticated: true })
    renderSidebar(3)
    expect(screen.getByText('3')).toBeInTheDocument()
  })

  it('does not show alert badge when alertCount is 0', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Admin', perfil: 'ADMIN', isAuthenticated: true })
    renderSidebar(0)
    expect(screen.queryByText('0')).not.toBeInTheDocument()
  })

  it('displays user name and role', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'João Silva', perfil: 'GESTOR', isAuthenticated: true })
    renderSidebar()
    expect(screen.getByText('João Silva')).toBeInTheDocument()
    expect(screen.getByText('GESTOR')).toBeInTheDocument()
  })

  it('calls clearSession on logout button click', () => {
    const clearSession = vi.fn()
    useAuthStore.setState({
      token: 't', nomeUsuario: 'Admin', perfil: 'ADMIN',
      isAuthenticated: true, clearSession,
    } as Parameters<typeof useAuthStore.setState>[0])
    renderSidebar()
    fireEvent.click(screen.getByLabelText('Sair do sistema'))
    expect(clearSession).toHaveBeenCalledOnce()
  })

  it('renders initials avatar from name', () => {
    useAuthStore.setState({ token: 't', nomeUsuario: 'Maria Oliveira', perfil: 'GESTOR', isAuthenticated: true })
    renderSidebar()
    expect(screen.getByText('MO')).toBeInTheDocument()
  })
})
