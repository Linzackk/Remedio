import { describe, it, expect } from 'vitest'
import {
  formatCurrency,
  formatDate,
  formatDateTime,
  formatCNPJ,
  daysUntilExpiry,
  getExpiryStatus,
  getStatusLabel,
  getStatusColor,
  getTipoAjusteLabel,
  isValidCNPJ,
  isValidEmail,
  cn,
} from '@/utils'

describe('formatCurrency', () => {
  it('formats a positive number as BRL currency', () => {
    expect(formatCurrency(1500)).toContain('1.500')
    expect(formatCurrency(1500)).toContain('R$')
  })

  it('formats zero correctly', () => {
    expect(formatCurrency(0)).toContain('0')
  })

  it('formats decimals correctly', () => {
    expect(formatCurrency(3.5)).toContain('3,50')
  })
})

describe('formatDate', () => {
  it('formats ISO date to dd/MM/yyyy', () => {
    expect(formatDate('2024-12-31')).toBe('31/12/2024')
  })

  it('returns original string for invalid date', () => {
    expect(formatDate('invalid')).toBe('invalid')
  })
})

describe('formatDateTime', () => {
  it('formats ISO datetime with time', () => {
    const result = formatDateTime('2024-01-15T10:30:00Z')
    expect(result).toContain('2024')
    expect(result).toContain('às')
  })
})

describe('formatCNPJ', () => {
  it('formats raw CNPJ digits', () => {
    expect(formatCNPJ('12345678000190')).toBe('12.345.678/0001-90')
  })

  it('handles CNPJ with existing formatting', () => {
    const result = formatCNPJ('12.345.678/0001-90')
    expect(result).toBe('12.345.678/0001-90')
  })
})

describe('daysUntilExpiry', () => {
  it('returns positive for future dates', () => {
    const future = new Date()
    future.setDate(future.getDate() + 30)
    const isoString = future.toISOString().split('T')[0]
    expect(daysUntilExpiry(isoString)).toBeGreaterThan(0)
  })

  it('returns negative for past dates', () => {
    expect(daysUntilExpiry('2020-01-01')).toBeLessThan(0)
  })
})

describe('getExpiryStatus', () => {
  it('returns expired for past dates', () => {
    expect(getExpiryStatus('2020-01-01')).toBe('expired')
  })

  it('returns critical for dates within 30 days', () => {
    const soon = new Date()
    soon.setDate(soon.getDate() + 15)
    expect(getExpiryStatus(soon.toISOString().split('T')[0])).toBe('critical')
  })

  it('returns warning for dates within 90 days', () => {
    const warning = new Date()
    warning.setDate(warning.getDate() + 60)
    expect(getExpiryStatus(warning.toISOString().split('T')[0])).toBe('warning')
  })

  it('returns ok for dates far in the future', () => {
    expect(getExpiryStatus('2099-01-01')).toBe('ok')
  })
})

describe('getStatusLabel', () => {
  it('returns correct label for each status', () => {
    expect(getStatusLabel(1)).toBe('Pendente')
    expect(getStatusLabel(2)).toBe('Confirmado')
    expect(getStatusLabel(3)).toBe('Em Separação')
    expect(getStatusLabel(4)).toBe('Expedido')
    expect(getStatusLabel(5)).toBe('Entregue')
    expect(getStatusLabel(6)).toBe('Cancelado')
  })
})

describe('getStatusColor', () => {
  it('returns correct css class for each status', () => {
    expect(getStatusColor(1)).toBe('status-pending')
    expect(getStatusColor(5)).toBe('status-delivered')
    expect(getStatusColor(6)).toBe('status-cancelled')
  })
})

describe('getTipoAjusteLabel', () => {
  it('returns correct label for each tipo', () => {
    expect(getTipoAjusteLabel(1)).toBe('Entrada')
    expect(getTipoAjusteLabel(2)).toBe('Saída')
    expect(getTipoAjusteLabel(3)).toBe('Vencimento')
    expect(getTipoAjusteLabel(4)).toBe('Ajuste')
  })
})

describe('isValidCNPJ', () => {
  it('validates a correct CNPJ', () => {
    expect(isValidCNPJ('11.222.333/0001-81')).toBe(true)
  })

  it('rejects wrong digit count', () => {
    expect(isValidCNPJ('123')).toBe(false)
  })

  it('rejects repeated digits', () => {
    expect(isValidCNPJ('11.111.111/1111-11')).toBe(false)
  })

  it('rejects known invalid CNPJ', () => {
    expect(isValidCNPJ('00.000.000/0000-00')).toBe(false)
  })
})

describe('isValidEmail', () => {
  it('validates correct emails', () => {
    expect(isValidEmail('admin@remedio.com')).toBe(true)
    expect(isValidEmail('user.name+tag@example.co.uk')).toBe(true)
  })

  it('rejects invalid emails', () => {
    expect(isValidEmail('not-an-email')).toBe(false)
    expect(isValidEmail('@nodomain.com')).toBe(false)
    expect(isValidEmail('')).toBe(false)
  })
})

describe('cn', () => {
  it('joins class names', () => {
    expect(cn('foo', 'bar')).toBe('foo bar')
  })

  it('filters falsy values', () => {
    expect(cn('foo', false, null, undefined, 'bar')).toBe('foo bar')
  })

  it('handles empty call', () => {
    expect(cn()).toBe('')
  })
})
