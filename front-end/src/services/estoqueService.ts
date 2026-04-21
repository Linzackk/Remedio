import api from './api'
import { EstoqueItem, AjusteEstoqueDTO } from '@/types'

export const estoqueService = {
  async listar(): Promise<EstoqueItem[]> {
    const { data } = await api.get<EstoqueItem[]>('/api/estoque')
    return data
  },

  async buscarPorMedicamento(idMedicamento: number): Promise<EstoqueItem> {
    const { data } = await api.get<EstoqueItem>(`/api/estoque/medicamento/${idMedicamento}`)
    return data
  },

  async ajustar(payload: AjusteEstoqueDTO): Promise<void> {
    await api.post('/api/estoque/ajuste', payload)
  },
}
