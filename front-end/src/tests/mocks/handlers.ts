import { http, HttpResponse } from 'msw'

const BASE = 'http://localhost:5001'

export const handlers = [
  // ─── Auth ──────────────────────────────────────────────────────────────────
  http.post(`${BASE}/api/auth/login`, async ({ request }) => {
    const body = await request.json() as Record<string, string>
    if (body.email === 'admin@remedio.com' && body.senha === 'Admin@123') {
      return HttpResponse.json({
        token: 'mock-jwt-token-admin',
        nomeUsuario: 'Administrador REMEDIO',
        perfil: 'ADMIN',
        expiracao: '2099-01-01T20:00:00Z',
      })
    }
    if (body.email === 'farmacia@teste.com' && body.senha === 'Farmacia@123') {
      return HttpResponse.json({
        token: 'mock-jwt-token-farmacia',
        nomeUsuario: 'Drogaria Teste',
        perfil: 'FARMACIA',
        expiracao: '2099-01-01T20:00:00Z',
      })
    }
    return HttpResponse.json({ message: 'Credenciais inválidas' }, { status: 401 })
  }),

  http.post(`${BASE}/api/auth/register`, () => {
    return HttpResponse.json({ message: 'Usuário criado com sucesso' }, { status: 201 })
  }),

  // ─── Health ────────────────────────────────────────────────────────────────
  http.get(`${BASE}/health`, () => {
    return HttpResponse.text('Healthy')
  }),

  // ─── Medicamentos ──────────────────────────────────────────────────────────
  http.get(`${BASE}/api/medicamentos`, () => {
    return HttpResponse.json([
      {
        idMedicamento: 1,
        nome: 'Paracetamol 500mg',
        descricao: 'Analgésico e antitérmico',
        dosagem: '500mg',
        fabricante: 'EMS Pharma',
        lote: 'LOTE-2024-001',
        validade: '2026-12-31',
        idCategoria: 1,
        precoUnitario: 3.50,
        quantidadeEstoque: 500,
        estoqueMinimo: 50,
        ativo: true,
      },
      {
        idMedicamento: 2,
        nome: 'Dipirona 1g',
        descricao: 'Analgésico',
        dosagem: '1g',
        fabricante: 'Genérico',
        lote: 'LOTE-2024-002',
        validade: '2025-06-30',
        idCategoria: 1,
        precoUnitario: 2.80,
        quantidadeEstoque: 30,
        estoqueMinimo: 50,
        ativo: true,
      },
    ])
  }),

  http.post(`${BASE}/api/medicamentos`, () => {
    return HttpResponse.json(
      { idMedicamento: 3, nome: 'Ibuprofeno 400mg', ativo: true },
      { status: 201 }
    )
  }),

  // ─── Estoque ───────────────────────────────────────────────────────────────
  http.get(`${BASE}/api/estoque`, () => {
    return HttpResponse.json([
      {
        idMedicamento: 1,
        nomeMedicamento: 'Paracetamol 500mg',
        quantidadeAtual: 500,
        estoqueMinimo: 50,
        lote: 'LOTE-2024-001',
        validade: '2026-12-31',
        statusAlerta: 'normal',
      },
      {
        idMedicamento: 2,
        nomeMedicamento: 'Dipirona 1g',
        quantidadeAtual: 30,
        estoqueMinimo: 50,
        lote: 'LOTE-2024-002',
        validade: '2025-06-30',
        statusAlerta: 'critico',
      },
    ])
  }),

  http.post(`${BASE}/api/estoque/ajuste`, () => {
    return HttpResponse.json({ message: 'Ajuste realizado com sucesso' })
  }),

  // ─── Pedidos ───────────────────────────────────────────────────────────────
  http.get(`${BASE}/api/pedidos`, () => {
    return HttpResponse.json({
      items: [
        {
          idPedido: 1,
          idFarmacia: 1,
          nomeFarmacia: 'Drogaria SP',
          status: 1,
          itens: [{ idMedicamento: 1, nomeMedicamento: 'Paracetamol 500mg', quantidade: 20, precoUnitario: 3.50, subtotal: 70 }],
          valorTotal: 70,
          percentualDesconto: 0,
          valorComDesconto: 70,
          observacao: '',
          criadoEm: '2024-01-01T10:00:00Z',
          atualizadoEm: '2024-01-01T10:00:00Z',
        },
      ],
      totalItems: 1,
      paginaAtual: 1,
      totalPaginas: 1,
    })
  }),

  http.post(`${BASE}/api/pedidos`, () => {
    return HttpResponse.json(
      {
        idPedido: 2,
        status: 1,
        nomeFarmacia: 'Drogaria SP',
        valorTotal: 70,
        percentualDesconto: 0,
        valorComDesconto: 70,
        criadoEm: '2024-01-01T10:00:00Z',
        atualizadoEm: '2024-01-01T10:00:00Z',
      },
      { status: 201 }
    )
  }),

  http.patch(`${BASE}/api/pedidos/:id/status`, () => {
    return HttpResponse.json({ idPedido: 1, status: 2 })
  }),

  http.patch(`${BASE}/api/pedidos/:id/desconto`, () => {
    return HttpResponse.json({ idPedido: 1, percentualDesconto: 10, valorComDesconto: 63 })
  }),

  http.post(`${BASE}/api/pedidos/:id/nota-fiscal`, () => {
    return HttpResponse.json({
      numero: 'NFE-20240101-000001',
      chaveAcesso: 'ABC123',
      status: 'Autorizada',
      xmlConteudo: '<?xml version="1.0"?>',
      valorTotal: 70,
    })
  }),

  // ─── Farmácias ─────────────────────────────────────────────────────────────
  http.get(`${BASE}/api/farmacias`, () => {
    return HttpResponse.json([
      {
        idFarmacia: 1,
        razaoSocial: 'Drogaria São Paulo Ltda',
        nomeFantasia: 'Drogaria SP',
        cnpj: '12.345.678/0001-90',
        email: 'contato@drogariasp.com',
        telefone: '(11) 3333-4444',
        endereco: 'Rua das Farmácias, 100',
        cidade: 'São Paulo',
        estado: 'SP',
        cep: '01310-100',
        ativo: true,
      },
    ])
  }),

  http.post(`${BASE}/api/farmacias`, () => {
    return HttpResponse.json({ idFarmacia: 2, nomeFantasia: 'Nova Farmácia' }, { status: 201 })
  }),

  // ─── Alertas ───────────────────────────────────────────────────────────────
  http.get(`${BASE}/api/alertas`, () => {
    return HttpResponse.json([
      {
        idAlerta: 1,
        tipo: 'estoque_baixo',
        mensagem: 'Dipirona 1g abaixo do estoque mínimo',
        idMedicamento: 2,
        nomeMedicamento: 'Dipirona 1g',
        criadoEm: '2024-01-01T08:00:00Z',
        resolvido: false,
      },
      {
        idAlerta: 2,
        tipo: 'vencimento_proximo',
        mensagem: 'Dipirona 1g vence em 30 dias',
        idMedicamento: 2,
        nomeMedicamento: 'Dipirona 1g',
        criadoEm: '2024-01-01T08:00:00Z',
        resolvido: false,
      },
    ])
  }),

  http.patch(`${BASE}/api/alertas/:id/resolver`, () => {
    return HttpResponse.json({ message: 'Alerta resolvido' })
  }),

  // ─── Auditoria ─────────────────────────────────────────────────────────────
  http.get(`${BASE}/api/auditoria`, () => {
    return HttpResponse.json({
      items: [
        {
          idLog: 1,
          entidade: 'Pedido',
          idEntidade: 1,
          acao: 'StatusAlterado',
          usuarioNome: 'Admin',
          usuarioPerfil: 'ADMIN',
          detalhes: 'Status alterado de Pendente para Confirmado',
          criadoEm: '2024-01-01T11:00:00Z',
        },
      ],
      totalItems: 1,
      paginaAtual: 1,
      totalPaginas: 1,
    })
  }),

  http.get(`${BASE}/api/auditoria/Pedido/:id`, () => {
    return HttpResponse.json([
      {
        idLog: 1,
        entidade: 'Pedido',
        idEntidade: 1,
        acao: 'Criado',
        usuarioNome: 'Farmácia SP',
        usuarioPerfil: 'FARMACIA',
        detalhes: 'Pedido criado',
        criadoEm: '2024-01-01T10:00:00Z',
      },
    ])
  }),
]
