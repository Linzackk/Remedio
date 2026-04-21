import api from './api'
import { AuthResponse, LoginCredentials } from '@/types'

export const authService = {
  async login(credentials: LoginCredentials): Promise<AuthResponse> {
    const { data } = await api.post<AuthResponse>('/api/auth/login', credentials)
    return data
  },

  async register(payload: { nome: string; email: string; senha: string; perfil: string }): Promise<void> {
    await api.post('/api/auth/register', payload)
  },

  logout(): void {
    localStorage.removeItem('remedio:token')
    localStorage.removeItem('remedio:user')
  },

  getStoredToken(): string | null {
    return localStorage.getItem('remedio:token')
  },

  persistSession(response: AuthResponse): void {
    localStorage.setItem('remedio:token', response.token)
    localStorage.setItem(
      'remedio:user',
      JSON.stringify({
        nome: response.nomeUsuario,
        perfil: response.perfil,
        expiracao: response.expiracao,
      })
    )
  },

  isTokenExpired(): boolean {
    const raw = localStorage.getItem('remedio:user')
    if (!raw) return true
    try {
      const { expiracao } = JSON.parse(raw) as { expiracao: string }
      return new Date(expiracao) < new Date()
    } catch {
      return true
    }
  },
}
