import React from 'react'
import { NavLink } from 'react-router-dom'
import { useAuthStore } from '@/store/authStore'
import { cn } from '@/utils'

interface NavItem {
  to: string
  icon: string
  label: string
  minRole?: 'FARMACIA' | 'OPERADOR' | 'GESTOR' | 'ADMIN'
  badge?: number
}

const NAV_ITEMS: NavItem[] = [
  { to: '/dashboard', icon: '◈', label: 'Dashboard',     minRole: 'FARMACIA' },
  { to: '/pedidos',   icon: '📦', label: 'Pedidos',       minRole: 'FARMACIA' },
  { to: '/estoque',   icon: '🗃️',  label: 'Estoque',       minRole: 'OPERADOR' },
  { to: '/farmacias', icon: '🏪', label: 'Farmácias',     minRole: 'GESTOR' },
  { to: '/alertas',   icon: '🔔', label: 'Alertas',       minRole: 'OPERADOR' },
  { to: '/auditoria', icon: '🔍', label: 'Auditoria',     minRole: 'GESTOR' },
]

interface SidebarProps {
  alertCount?: number
}

export const Sidebar: React.FC<SidebarProps> = ({ alertCount = 0 }) => {
  const { nomeUsuario, perfil, clearSession, canAccess } = useAuthStore()

  const initials = nomeUsuario
    ?.split(' ')
    .slice(0, 2)
    .map((w) => w[0])
    .join('')
    .toUpperCase() ?? '??'

  return (
    <aside className="app-sidebar" data-testid="sidebar">
      {/* Logo */}
      <div className="sidebar-logo">
        <div className="logo-mark">
          <div className="logo-icon">💊</div>
          <span className="logo-text">
            RE<span>MÉDIO</span>
          </span>
        </div>
      </div>

      {/* Navigation */}
      <nav className="sidebar-nav" aria-label="Navegação principal">
        <span className="sidebar-section">Principal</span>
        {NAV_ITEMS.filter((item) => !item.minRole || canAccess(item.minRole)).map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            className={({ isActive }) => cn('nav-item', isActive && 'active')}
          >
            <span>{item.icon}</span>
            <span>{item.label}</span>
            {item.to === '/alertas' && alertCount > 0 && (
              <span className="nav-badge">{alertCount}</span>
            )}
          </NavLink>
        ))}
      </nav>

      {/* Footer */}
      <div className="sidebar-footer">
        <div className="user-chip">
          <div className="user-avatar">{initials}</div>
          <div className="user-info">
            <div className="user-name">{nomeUsuario ?? '—'}</div>
            <div className="user-role">{perfil ?? '—'}</div>
          </div>
          <button
            className="btn btn-ghost btn-icon"
            onClick={clearSession}
            title="Sair"
            aria-label="Sair do sistema"
          >
            ↩
          </button>
        </div>
      </div>
    </aside>
  )
}
