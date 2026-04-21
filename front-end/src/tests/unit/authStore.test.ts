import { describe, it, expect, beforeEach } from 'vitest'
import { useAuthStore } from '@/store/authStore'

describe('useAuthStore', () => {
  beforeEach(() => {
    localStorage.clear()
    useAuthStore.setState({
      token: null,
      nomeUsuario: null,
      perfil: null,
      isAuthenticated: false,
    })
  })

  it('starts unauthenticated when no token in localStorage', () => {
    const { isAuthenticated, token, perfil } = useAuthStore.getState()
    expect(isAuthenticated).toBe(false)
    expect(token).toBeNull()
    expect(perfil).toBeNull()
  })

  it('setSession stores token and sets authenticated', () => {
    useAuthStore.getState().setSession('jwt-test', 'João', 'ADMIN')
    const state = useAuthStore.getState()
    expect(state.isAuthenticated).toBe(true)
    expect(state.token).toBe('jwt-test')
    expect(state.nomeUsuario).toBe('João')
    expect(state.perfil).toBe('ADMIN')
    expect(localStorage.getItem('remedio:token')).toBe('jwt-test')
  })

  it('clearSession removes token and resets state', () => {
    useAuthStore.getState().setSession('jwt-test', 'João', 'ADMIN')
    useAuthStore.getState().clearSession()
    const state = useAuthStore.getState()
    expect(state.isAuthenticated).toBe(false)
    expect(state.token).toBeNull()
    expect(localStorage.getItem('remedio:token')).toBeNull()
  })

  describe('canAccess (role hierarchy)', () => {
    it('ADMIN can access everything', () => {
      useAuthStore.getState().setSession('t', 'A', 'ADMIN')
      const { canAccess } = useAuthStore.getState()
      expect(canAccess('ADMIN')).toBe(true)
      expect(canAccess('GESTOR')).toBe(true)
      expect(canAccess('OPERADOR')).toBe(true)
      expect(canAccess('FARMACIA')).toBe(true)
    })

    it('GESTOR cannot access ADMIN routes', () => {
      useAuthStore.getState().setSession('t', 'G', 'GESTOR')
      const { canAccess } = useAuthStore.getState()
      expect(canAccess('ADMIN')).toBe(false)
      expect(canAccess('GESTOR')).toBe(true)
      expect(canAccess('OPERADOR')).toBe(true)
    })

    it('OPERADOR cannot access GESTOR or ADMIN routes', () => {
      useAuthStore.getState().setSession('t', 'O', 'OPERADOR')
      const { canAccess } = useAuthStore.getState()
      expect(canAccess('ADMIN')).toBe(false)
      expect(canAccess('GESTOR')).toBe(false)
      expect(canAccess('OPERADOR')).toBe(true)
    })

    it('FARMACIA can only access FARMACIA routes', () => {
      useAuthStore.getState().setSession('t', 'F', 'FARMACIA')
      const { canAccess } = useAuthStore.getState()
      expect(canAccess('ADMIN')).toBe(false)
      expect(canAccess('GESTOR')).toBe(false)
      expect(canAccess('OPERADOR')).toBe(false)
      expect(canAccess('FARMACIA')).toBe(true)
    })

    it('returns false when not authenticated', () => {
      useAuthStore.getState().clearSession()
      const { canAccess } = useAuthStore.getState()
      expect(canAccess('FARMACIA')).toBe(false)
    })
  })
})
