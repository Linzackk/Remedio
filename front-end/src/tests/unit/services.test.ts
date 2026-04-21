import { describe, it, expect } from 'vitest'
import { estoqueService } from '@/services/estoqueService'
import { farmaciasService, alertasService, auditoriaService } from '@/services/index'

// ─── Estoque ──────────────────────────────────────────────────────────────────
describe('estoqueService', () => {
  it('listar returns list of estoque items', async () => {
    const items = await estoqueService.listar()
    expect(items).toHaveLength(2)
    expect(items[0].nomeMedicamento).toBe('Paracetamol 500mg')
    expect(items[0].statusAlerta).toBe('normal')
  })

  it('identifies items with statusAlerta critico', async () => {
    const items = await estoqueService.listar()
    const criticos = items.filter((i) => i.statusAlerta === 'critico')
    expect(criticos).toHaveLength(1)
    expect(criticos[0].nomeMedicamento).toBe('Dipirona 1g')
  })

  it('ajustar resolves without error on valid payload', async () => {
    await expect(
      estoqueService.ajustar({
        idMedicamento: 1,
        quantidade: 100,
        tipo: 1,
        observacao: 'Reposição',
      })
    ).resolves.not.toThrow()
  })
})

// ─── Farmácias ────────────────────────────────────────────────────────────────
describe('farmaciasService', () => {
  it('listar returns list of farmacias', async () => {
    const farmacias = await farmaciasService.listar()
    expect(farmacias).toHaveLength(1)
    expect(farmacias[0].nomeFantasia).toBe('Drogaria SP')
    expect(farmacias[0].ativo).toBe(true)
  })

  it('criar returns new farmacia with id', async () => {
    const result = await farmaciasService.criar({
      razaoSocial: 'Nova Ltda',
      nomeFantasia: 'Nova Farmácia',
      cnpj: '12.345.678/0001-90',
      email: 'nova@farm.com',
      telefone: '(11) 9999-9999',
      endereco: 'Rua Nova, 1',
      cidade: 'SP',
      estado: 'SP',
      cep: '01000-000',
    })
    expect(result.idFarmacia).toBe(2)
  })
})

// ─── Alertas ─────────────────────────────────────────────────────────────────
describe('alertasService', () => {
  it('listar returns unresolved alerts', async () => {
    const alertas = await alertasService.listar()
    expect(alertas).toHaveLength(2)
    expect(alertas.every((a) => !a.resolvido)).toBe(true)
  })

  it('has correct alert types', async () => {
    const alertas = await alertasService.listar()
    const tipos = alertas.map((a) => a.tipo)
    expect(tipos).toContain('estoque_baixo')
    expect(tipos).toContain('vencimento_proximo')
  })

  it('resolver resolves without error', async () => {
    await expect(alertasService.resolver(1)).resolves.not.toThrow()
  })
})

// ─── Auditoria ────────────────────────────────────────────────────────────────
describe('auditoriaService', () => {
  it('listar returns paginated logs', async () => {
    const result = await auditoriaService.listar()
    expect(result.items).toHaveLength(1)
    expect(result.items[0].entidade).toBe('Pedido')
    expect(result.items[0].usuarioPerfil).toBe('ADMIN')
  })

  it('porPedido returns logs for a specific pedido', async () => {
    const logs = await auditoriaService.porPedido(1)
    expect(logs).toHaveLength(1)
    expect(logs[0].acao).toBe('Criado')
    expect(logs[0].usuarioPerfil).toBe('FARMACIA')
  })
})
