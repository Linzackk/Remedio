import React from 'react'
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { Toaster } from 'react-hot-toast'

import { AppShell } from '@/components/layout/AppShell'
import { ProtectedRoute } from '@/components/auth/ProtectedRoute'
import { RoleGuard } from '@/components/auth/ProtectedRoute'
import { LoginPage } from '@/pages/auth/LoginPage'
import { DashboardPage } from '@/pages/dashboard/DashboardPage'
import { PedidosPage } from '@/pages/pedidos/PedidosPage'
import { EstoquePage } from '@/pages/estoque/EstoquePage'
import { FarmaciasPage } from '@/pages/farmacias/FarmaciasPage'
import { AlertasPage, AuditoriaPage } from '@/pages/alertas/AlertasAuditoriaPages'

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 2,
      staleTime: 30_000,
      refetchOnWindowFocus: false,
    },
  },
})

export const App: React.FC = () => {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          {/* Public */}
          <Route path="/login" element={<LoginPage />} />

          {/* Protected shell */}
          <Route
            element={
              <ProtectedRoute>
                <AppShell />
              </ProtectedRoute>
            }
          >
            <Route index element={<Navigate to="/dashboard" replace />} />
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/pedidos" element={<PedidosPage />} />
            <Route
              path="/estoque"
              element={
                <RoleGuard minRole="OPERADOR">
                  <EstoquePage />
                </RoleGuard>
              }
            />
            <Route
              path="/farmacias"
              element={
                <RoleGuard minRole="GESTOR">
                  <FarmaciasPage />
                </RoleGuard>
              }
            />
            <Route
              path="/alertas"
              element={
                <RoleGuard minRole="OPERADOR">
                  <AlertasPage />
                </RoleGuard>
              }
            />
            <Route
              path="/auditoria"
              element={
                <RoleGuard minRole="GESTOR">
                  <AuditoriaPage />
                </RoleGuard>
              }
            />
          </Route>

          {/* Catch-all */}
          <Route path="*" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </BrowserRouter>

      <Toaster
        position="bottom-right"
        toastOptions={{
          style: {
            background: 'var(--clr-surface-2)',
            color: 'var(--clr-text)',
            border: '1px solid var(--clr-border)',
            fontFamily: 'var(--font-body)',
            fontSize: '0.875rem',
          },
          success: { iconTheme: { primary: 'var(--clr-success)', secondary: 'var(--clr-bg)' } },
          error: { iconTheme: { primary: 'var(--clr-danger)', secondary: '#fff' } },
        }}
      />
    </QueryClientProvider>
  )
}
