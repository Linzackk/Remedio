import React from 'react'
import { Navigate } from 'react-router-dom'
import { useAuthStore } from '@/store/authStore'
import { UserRole } from '@/types'

interface ProtectedRouteProps {
  children: React.ReactNode
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children }) => {
  const { isAuthenticated } = useAuthStore()
  if (!isAuthenticated) return <Navigate to="/login" replace />
  return <>{children}</>
}

interface RoleGuardProps {
  minRole: UserRole
  children: React.ReactNode
  fallback?: React.ReactNode
}

export const RoleGuard: React.FC<RoleGuardProps> = ({ minRole, children, fallback }) => {
  const { canAccess } = useAuthStore()
  if (!canAccess(minRole)) {
    return fallback ? (
      <>{fallback}</>
    ) : (
      <div className="empty-state">
        <div className="empty-icon">🔒</div>
        <p className="empty-title">Acesso restrito</p>
        <p className="empty-desc">Você não tem permissão para acessar esta funcionalidade.</p>
      </div>
    )
  }
  return <>{children}</>
}
