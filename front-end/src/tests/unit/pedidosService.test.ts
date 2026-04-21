import { describe, it, expect } from 'vitest'
import { pedidosService } from '@/services/pedidosService'

describe('pedidosService', () => {
  it('listar returns paginated pedidos', async () => {
    const result = await pedidosService.listar()
    expect(result.items).toHaveLength(1)
    expect(result.items[0].idPedido).toBe(1)
    expect(result.items[0].nomeFarmacia).toBe('Drogaria SP')
    expect(result.totalItems).toBe(1)
  })

  it('criar returns new pedido with status Pendente', async () => {
    const result = await pedidosService.criar({
      idFarmacia: 1,
      itens: [{ idMedicamento: 1, quantidade: 20 }],
    })
    expect(result.idPedido).toBe(2)
    expect(result.status).toBe(1)
  })

  it('avancarStatus updates status correctly', async () => {
    const result = await pedidosService.avancarStatus(1, {
      novoStatus: 2,
      observacao: 'Confirmado',
    })
    expect(result.status).toBe(2)
  })

  it('aplicarDesconto returns updated pedido with discount', async () => {
    const result = await pedidosService.aplicarDesconto(1, {
      percentualDesconto: 10,
      justificativa: 'Volume alto',
    })
    expect(result.percentualDesconto).toBe(10)
    expect(result.valorComDesconto).toBe(63)
  })

  it('emitirNotaFiscal returns NF-e with Autorizada status', async () => {
    const nf = await pedidosService.emitirNotaFiscal(1)
    expect(nf.numero).toBe('NFE-20240101-000001')
    expect(nf.status).toBe('Autorizada')
    expect(nf.chaveAcesso).toBe('ABC123')
  })
})
