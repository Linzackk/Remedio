import React, { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { authService } from '@/services/authService'
import { useAuthStore } from '@/store/authStore'
import { Button } from '@/components/ui'
import { isValidEmail } from '@/utils'

export const LoginPage: React.FC = () => {
  const navigate = useNavigate()
  const setSession = useAuthStore((s) => s.setSession)

  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const emailError = email && !isValidEmail(email) ? 'Email inválido' : ''

  const handleSubmit = async () => {
    if (!email || !senha) {
      setError('Preencha todos os campos.')
      return
    }
    if (!isValidEmail(email)) {
      setError('Email inválido.')
      return
    }
    setLoading(true)
    setError('')
    try {
      const response = await authService.login({ email, senha })
      authService.persistSession(response)
      setSession(response.token, response.nomeUsuario, response.perfil)
      navigate('/dashboard')
    } catch {
      setError('Credenciais inválidas. Verifique seu email e senha.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="auth-screen">
      {/* Hero */}
      <div className="auth-hero">
        <div>
          <div className="logo-mark" style={{ marginBottom: 'var(--space-8)' }}>
            <div className="logo-icon" style={{ width: 48, height: 48, fontSize: 24 }}>💊</div>
            <span className="logo-text" style={{ fontSize: '1.5rem' }}>
              RE<span>MÉDIO</span>
            </span>
          </div>
          <h1 className="auth-hero-title">
            Logística<br />
            <span>farmacêutica</span><br />
            inteligente.
          </h1>
          <p className="auth-hero-desc">
            Portal de autoatendimento para farmácias clientes gerenciarem pedidos,
            acompanhar entregas e consultar estoques em tempo real.
          </p>
          <div className="auth-features">
            {[
              'Rastreabilidade de lotes com alertas automáticos',
              'Emissão automática de NF-e e documentos ANVISA',
              'Controle de acesso hierárquico e auditoria imutável',
              'Alta disponibilidade com criptografia LGPD',
            ].map((f) => (
              <div key={f} className="auth-feature">
                <div className="auth-feature-dot" />
                <span>{f}</span>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* Form */}
      <div className="auth-form-side">
        <div className="auth-box">
          <h2 className="auth-box-title">Entrar no portal</h2>
          <p className="auth-box-sub">Acesse com suas credenciais cadastradas</p>

          {error && (
            <div className="alert-banner danger" style={{ marginBottom: 'var(--space-5)' }}>
              <span>⚠️</span>
              <span>{error}</span>
            </div>
          )}

          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
            <div className="form-group">
              <label className="form-label" htmlFor="email">Email</label>
              <input
                id="email"
                type="email"
                className={`form-input${emailError ? ' error' : ''}`}
                placeholder="seu@email.com"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                onKeyDown={(e) => e.key === 'Enter' && handleSubmit()}
                autoComplete="email"
                data-testid="input-email"
              />
              {emailError && <span className="form-error">{emailError}</span>}
            </div>

            <div className="form-group">
              <label className="form-label" htmlFor="senha">Senha</label>
              <input
                id="senha"
                type="password"
                className="form-input"
                placeholder="••••••••"
                value={senha}
                onChange={(e) => setSenha(e.target.value)}
                onKeyDown={(e) => e.key === 'Enter' && handleSubmit()}
                autoComplete="current-password"
                data-testid="input-senha"
              />
            </div>

            <Button
              onClick={handleSubmit}
              loading={loading}
              disabled={loading}
              style={{ width: '100%', padding: 'var(--space-4)', marginTop: 'var(--space-2)' }}
              data-testid="btn-login"
            >
              Entrar
            </Button>
          </div>

          <p style={{ marginTop: 'var(--space-6)', fontSize: '0.8125rem', color: 'var(--clr-text-3)', textAlign: 'center' }}>
            Problemas com acesso? Entre em contato com o administrador.
          </p>
        </div>
      </div>
    </div>
  )
}
