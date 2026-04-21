import { format, parseISO, differenceInDays } from 'date-fns'
import { ptBR } from 'date-fns/locale'
import { StatusPedido, STATUS_PEDIDO_LABELS, STATUS_PEDIDO_COLORS, TipoAjuste, TIPO_AJUSTE_LABELS } from '@/types'

// ─── Format helpers ───────────────────────────────────────────────────────────
export function formatCurrency(value: number): string {
  return new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  }).format(value)
}

export function formatDate(isoString: string): string {
  try {
    return format(parseISO(isoString), 'dd/MM/yyyy', { locale: ptBR })
  } catch {
    return isoString
  }
}

export function formatDateTime(isoString: string): string {
  try {
    return format(parseISO(isoString), "dd/MM/yyyy 'às' HH:mm", { locale: ptBR })
  } catch {
    return isoString
  }
}

export function formatCNPJ(cnpj: string): string {
  const digits = cnpj.replace(/\D/g, '')
  return digits.replace(/(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})/, '$1.$2.$3/$4-$5')
}

// ─── Date helpers ─────────────────────────────────────────────────────────────
export function daysUntilExpiry(validade: string): number {
  return differenceInDays(parseISO(validade), new Date())
}

export function getExpiryStatus(validade: string): 'ok' | 'warning' | 'critical' | 'expired' {
  const days = daysUntilExpiry(validade)
  if (days < 0) return 'expired'
  if (days <= 30) return 'critical'
  if (days <= 90) return 'warning'
  return 'ok'
}

// ─── Status helpers ───────────────────────────────────────────────────────────
export function getStatusLabel(status: StatusPedido): string {
  return STATUS_PEDIDO_LABELS[status]
}

export function getStatusColor(status: StatusPedido): string {
  return STATUS_PEDIDO_COLORS[status]
}

export function getTipoAjusteLabel(tipo: TipoAjuste): string {
  return TIPO_AJUSTE_LABELS[tipo]
}

// ─── Validation helpers ───────────────────────────────────────────────────────
export function isValidCNPJ(cnpj: string): boolean {
  const digits = cnpj.replace(/\D/g, '')
  if (digits.length !== 14) return false
  if (/^(\d)\1+$/.test(digits)) return false

  const calcDigit = (digits: string, length: number): number => {
    let sum = 0
    let pos = length - 7
    for (let i = length; i >= 1; i--) {
      sum += parseInt(digits[length - i]) * pos--
      if (pos < 2) pos = 9
    }
    const result = sum % 11 < 2 ? 0 : 11 - (sum % 11)
    return result
  }

  const d1 = calcDigit(digits, 12)
  const d2 = calcDigit(digits, 13)
  return parseInt(digits[12]) === d1 && parseInt(digits[13]) === d2
}

export function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
}

// ─── Class builder ────────────────────────────────────────────────────────────
export function cn(...classes: (string | undefined | null | false)[]): string {
  return classes.filter(Boolean).join(' ')
}
