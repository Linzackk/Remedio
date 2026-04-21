import React from 'react'
import { cn } from '@/utils'
import { useAuthStore } from '@/store/authStore'
import { UserRole } from '@/types'

// ─── Button ───────────────────────────────────────────────────────────────────
interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: 'primary' | 'secondary' | 'danger' | 'ghost'
  size?: 'sm' | 'md'
  loading?: boolean
}

export const Button: React.FC<ButtonProps> = ({
  variant = 'primary',
  size = 'md',
  loading = false,
  disabled,
  children,
  className,
  ...props
}) => (
  <button
    className={cn(
      'btn',
      `btn-${variant}`,
      size === 'sm' && 'btn-sm',
      className
    )}
    disabled={disabled || loading}
    {...props}
  >
    {loading ? <span className="spinner" /> : children}
  </button>
)

// ─── Badge ────────────────────────────────────────────────────────────────────
interface BadgeProps {
  variant?: 'ok' | 'warn' | 'danger' | 'neutral'
  className?: string
  children: React.ReactNode
}

export const Badge: React.FC<BadgeProps> = ({ variant = 'neutral', className, children }) => (
  <span className={cn('badge', `badge-${variant}`, className)}>{children}</span>
)

// ─── Status Badge ─────────────────────────────────────────────────────────────
interface StatusBadgeProps {
  colorClass: string
  children: React.ReactNode
}

export const StatusBadge: React.FC<StatusBadgeProps> = ({ colorClass, children }) => (
  <span className={cn('badge', colorClass)}>{children}</span>
)

// ─── Spinner ──────────────────────────────────────────────────────────────────
export const Spinner: React.FC<{ size?: number }> = ({ size = 20 }) => (
  <div className="spinner" style={{ width: size, height: size }} />
)

// ─── Page Loader ──────────────────────────────────────────────────────────────
export const PageLoader: React.FC = () => (
  <div className="page-loader">
    <Spinner size={32} />
  </div>
)

// ─── Modal ────────────────────────────────────────────────────────────────────
interface ModalProps {
  title: string
  onClose: () => void
  children: React.ReactNode
}

export const Modal: React.FC<ModalProps> = ({ title, onClose, children }) => (
  <div className="modal-backdrop" role="dialog" aria-modal="true" onClick={(e) => e.target === e.currentTarget && onClose()}>
    <div className="modal">
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: 'var(--space-6)' }}>
        <h2 className="modal-title">{title}</h2>
        <button className="btn btn-ghost btn-icon" onClick={onClose} aria-label="Fechar">✕</button>
      </div>
      {children}
    </div>
  </div>
)

// ─── Empty State ──────────────────────────────────────────────────────────────
interface EmptyStateProps {
  icon?: string
  title: string
  description?: string
  action?: React.ReactNode
}

export const EmptyState: React.FC<EmptyStateProps> = ({ icon = '📭', title, description, action }) => (
  <div className="empty-state">
    <div className="empty-icon">{icon}</div>
    <p className="empty-title">{title}</p>
    {description && <p className="empty-desc">{description}</p>}
    {action}
  </div>
)

// ─── Alert Banner ─────────────────────────────────────────────────────────────
interface AlertBannerProps {
  variant: 'warn' | 'danger'
  icon?: string
  children: React.ReactNode
}

export const AlertBanner: React.FC<AlertBannerProps> = ({ variant, icon, children }) => (
  <div className={cn('alert-banner', variant)}>
    {icon && <span>{icon}</span>}
    <span>{children}</span>
  </div>
)

// ─── Card ─────────────────────────────────────────────────────────────────────
interface CardProps {
  title?: string
  action?: React.ReactNode
  children: React.ReactNode
  className?: string
}

export const Card: React.FC<CardProps> = ({ title, action, children, className }) => (
  <div className={cn('card', className)}>
    {(title || action) && (
      <div className="card-header">
        {title && <h3 className="card-title">{title}</h3>}
        {action}
      </div>
    )}
    {children}
  </div>
)

interface RoleGuardProps {
  minRole: UserRole
  children: React.ReactNode
  fallback?: React.ReactNode
}

export const RoleGuard: React.FC<RoleGuardProps> = ({
  minRole,
  children,
  fallback = null,
}) => {
  const { canAccess } = useAuthStore()

  const hasAccess = canAccess(minRole)

  if (!hasAccess) {
    return <>{fallback}</>
  }

  return <>{children}</>
}
