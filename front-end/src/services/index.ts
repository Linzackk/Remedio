import api from './api'
import { Farmacia, CreateFarmaciaDTO, Alerta, LogAuditoria, PaginatedResponse } from '@/types'

// ─── Farmácias ───────────────────────────────────────────────────────────────
export const farmaciasService = {
  async listar(): Promise<Farmacia[]> {
    const { data } = await api.get<Farmacia[]>('/api/farmacias')
    return data
  },

  async criar(payload: CreateFarmaciaDTO): Promise<Farmacia> {
    const { data } = await api.post<Farmacia>('/api/farmacias', payload)
    return data
  },

  async buscarPorId(id: number): Promise<Farmacia> {
    const { data } = await api.get<Farmacia>(`/api/farmacias/${id}`)
    return data
  },
}

// ─── Alertas ─────────────────────────────────────────────────────────────────
export const alertasService = {
  async listar(): Promise<Alerta[]> {
    const { data } = await api.get<Alerta[]>('/api/alertas')
    return data
  },

  async resolver(idAlerta: number): Promise<void> {
    await api.patch(`/api/alertas/${idAlerta}/resolver`)
  },
}

// ─── Auditoria ────────────────────────────────────────────────────────────────
export const auditoriaService = {
  async listar(pagina = 1, tamanho = 50): Promise<PaginatedResponse<LogAuditoria>> {
    const { data } = await api.get<PaginatedResponse<LogAuditoria>>('/api/auditoria', {
      params: { pagina, tamanho },
    })
    return data
  },

  async porPedido(idPedido: number): Promise<LogAuditoria[]> {
    const { data } = await api.get<LogAuditoria[]>(`/api/auditoria/Pedido/${idPedido}`)
    return data
  },
}
