import api from './api'
import {
  Pedido,
  CreatePedidoDTO,
  AvancarStatusDTO,
  AplicarDescontoDTO,
  NotaFiscal,
  PaginatedResponse,
} from '@/types'

export const pedidosService = {
  async listar(pagina = 1, tamanho = 20): Promise<PaginatedResponse<Pedido>> {
    const { data } = await api.get<PaginatedResponse<Pedido>>('/api/pedidos', {
      params: { pagina, tamanho },
    })
    return data
  },

  async buscarPorId(id: number): Promise<Pedido> {
    const { data } = await api.get<Pedido>(`/api/pedidos/${id}`)
    return data
  },

  async criar(payload: CreatePedidoDTO): Promise<Pedido> {
    const { data } = await api.post<Pedido>('/api/pedidos', payload)
    return data
  },

  async avancarStatus(id: number, payload: AvancarStatusDTO): Promise<Pedido> {
    const { data } = await api.patch<Pedido>(`/api/pedidos/${id}/status`, payload)
    return data
  },

  async aplicarDesconto(id: number, payload: AplicarDescontoDTO): Promise<Pedido> {
    const { data } = await api.patch<Pedido>(`/api/pedidos/${id}/desconto`, payload)
    return data
  },

  async emitirNotaFiscal(id: number): Promise<NotaFiscal> {
    const { data } = await api.post<NotaFiscal>(`/api/pedidos/${id}/nota-fiscal`)
    return data
  },
}
