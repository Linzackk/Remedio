import { create } from 'zustand'
import { UserRole } from '@/types'

interface AuthState {
  token: string | null
  nomeUsuario: string | null
  perfil: UserRole | null
  isAuthenticated: boolean
  setSession: (token: string, nome: string, perfil: UserRole) => void
  clearSession: () => void
  canAccess: (minRole: UserRole) => boolean
}

const ROLE_HIERARCHY: Record<UserRole, number> = {
  FARMACIA: 0,
  OPERADOR: 1,
  GESTOR: 2,
  ADMIN: 3,
}

export const useAuthStore = create<AuthState>((set, get) => ({
  token: localStorage.getItem('remedio:token'),
  nomeUsuario: null,
  perfil: null,
  isAuthenticated: !!localStorage.getItem('remedio:token'),

  setSession: (token, nomeUsuario, perfil) => {
    localStorage.setItem('remedio:token', token)
    set({ token, nomeUsuario, perfil, isAuthenticated: true })
  },

  clearSession: () => {
    localStorage.removeItem('remedio:token')
    localStorage.removeItem('remedio:user')
    set({ token: null, nomeUsuario: null, perfil: null, isAuthenticated: false })
  },

  canAccess: (minRole: UserRole) => {
    const { perfil } = get()
    if (!perfil) return false
    return ROLE_HIERARCHY[perfil] >= ROLE_HIERARCHY[minRole]
  },
}))
