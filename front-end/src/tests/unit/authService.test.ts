import { describe, it, expect, beforeEach, vi } from 'vitest'
import { authService } from '@/services/authService'

describe('authService', () => {
  beforeEach(() => {
    localStorage.clear()
  })

  it('login returns AuthResponse on valid credentials', async () => {
    const result = await authService.login({
      email: 'admin@remedio.com',
      senha: 'Admin@123',
    })
    expect(result.token).toBe('mock-jwt-token-admin')
    expect(result.perfil).toBe('ADMIN')
    expect(result.nomeUsuario).toBe('Administrador REMEDIO')
  })

  it('login throws ApiError on invalid credentials', async () => {
    await expect(
      authService.login({ email: 'wrong@test.com', senha: 'wrong' })
    ).rejects.toMatchObject({ statusCode: 401 })
  })

  it('persistSession saves token and user to localStorage', () => {
    authService.persistSession({
      token: 'test-token',
      nomeUsuario: 'Admin',
      perfil: 'ADMIN',
      expiracao: '2099-01-01T00:00:00Z',
    })
    expect(localStorage.getItem('remedio:token')).toBe('test-token')
    const user = JSON.parse(localStorage.getItem('remedio:user') ?? '{}')
    expect(user.nome).toBe('Admin')
    expect(user.perfil).toBe('ADMIN')
  })

  it('logout removes token and user from localStorage', () => {
    localStorage.setItem('remedio:token', 'abc')
    localStorage.setItem('remedio:user', '{}')
    authService.logout()
    expect(localStorage.getItem('remedio:token')).toBeNull()
    expect(localStorage.getItem('remedio:user')).toBeNull()
  })

  it('getStoredToken returns token when present', () => {
    localStorage.setItem('remedio:token', 'my-token')
    expect(authService.getStoredToken()).toBe('my-token')
  })

  it('getStoredToken returns null when absent', () => {
    expect(authService.getStoredToken()).toBeNull()
  })

  it('isTokenExpired returns true when no user stored', () => {
    expect(authService.isTokenExpired()).toBe(true)
  })

  it('isTokenExpired returns false for future expiration', () => {
    localStorage.setItem(
      'remedio:user',
      JSON.stringify({ expiracao: '2099-01-01T00:00:00Z' })
    )
    expect(authService.isTokenExpired()).toBe(false)
  })

  it('isTokenExpired returns true for past expiration', () => {
    localStorage.setItem(
      'remedio:user',
      JSON.stringify({ expiracao: '2000-01-01T00:00:00Z' })
    )
    expect(authService.isTokenExpired()).toBe(true)
  })

  it('isTokenExpired returns true for malformed stored user', () => {
    localStorage.setItem('remedio:user', 'INVALID_JSON{{{')
    expect(authService.isTokenExpired()).toBe(true)
  })
})
