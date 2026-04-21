// ─── Auth ────────────────────────────────────────────────────────────────────
export type UserRole = 'ADMIN' | 'GESTOR' | 'OPERADOR' | 'FARMACIA'

export interface User {
  id: number
  nome: string
  email: string
  perfil: UserRole
}

export interface AuthResponse {
  token: string
  nomeUsuario: string
  perfil: UserRole
  expiracao: string
}

export interface LoginCredentials {
  email: string
  senha: string
}

// ─── Farmácia ─────────────────────────────────────────────────────────────────
export interface Farmacia {
  idFarmacia: number
  razaoSocial: string
  nomeFantasia: string
  cnpj: string
  email: string
  telefone: string
  endereco: string
  cidade: string
  estado: string
  cep: string
  ativo: boolean
}

export interface CreateFarmaciaDTO {
  razaoSocial: string
  nomeFantasia: string
  cnpj: string
  email: string
  telefone: string
  endereco: string
  cidade: string
  estado: string
  cep: string
}

// ─── Medicamento ──────────────────────────────────────────────────────────────
export interface Medicamento {
  idMedicamento: number
  nome: string
  descricao: string
  dosagem: string
  fabricante: string
  lote: string
  validade: string
  idCategoria: number
  precoUnitario: number
  quantidadeEstoque: number
  estoqueMinimo: number
  ativo: boolean
}

export interface CreateMedicamentoDTO {
  nome: string
  descricao: string
  dosagem: string
  fabricante: string
  lote: string
  validade: string
  idCategoria: number
  precoUnitario: number
  quantidadeInicial: number
  estoqueMinimo: number
}

// ─── Estoque ──────────────────────────────────────────────────────────────────
export type TipoAjuste = 1 | 2 | 3 | 4

export const TIPO_AJUSTE_LABELS: Record<TipoAjuste, string> = {
  1: 'Entrada',
  2: 'Saída',
  3: 'Vencimento',
  4: 'Ajuste',
}

export interface EstoqueItem {
  idMedicamento: number
  nomeMedicamento: string
  quantidadeAtual: number
  estoqueMinimo: number
  lote: string
  validade: string
  statusAlerta: 'normal' | 'baixo' | 'critico'
}

export interface AjusteEstoqueDTO {
  idMedicamento: number
  quantidade: number
  tipo: TipoAjuste
  observacao: string
}

// ─── Pedido ───────────────────────────────────────────────────────────────────
export type StatusPedido = 1 | 2 | 3 | 4 | 5 | 6

export const STATUS_PEDIDO_LABELS: Record<StatusPedido, string> = {
  1: 'Pendente',
  2: 'Confirmado',
  3: 'Em Separação',
  4: 'Expedido',
  5: 'Entregue',
  6: 'Cancelado',
}

export const STATUS_PEDIDO_COLORS: Record<StatusPedido, string> = {
  1: 'status-pending',
  2: 'status-confirmed',
  3: 'status-separating',
  4: 'status-shipped',
  5: 'status-delivered',
  6: 'status-cancelled',
}

export interface ItemPedido {
  idMedicamento: number
  nomeMedicamento: string
  quantidade: number
  precoUnitario: number
  subtotal: number
}

export interface Pedido {
  idPedido: number
  idFarmacia: number
  nomeFarmacia: string
  status: StatusPedido
  itens: ItemPedido[]
  valorTotal: number
  percentualDesconto: number
  valorComDesconto: number
  observacao: string
  criadoEm: string
  atualizadoEm: string
}

export interface CreatePedidoDTO {
  idFarmacia: number
  itens: { idMedicamento: number; quantidade: number }[]
  observacao?: string
}

export interface AvancarStatusDTO {
  novoStatus: StatusPedido
  observacao?: string
}

export interface AplicarDescontoDTO {
  percentualDesconto: number
  justificativa: string
}

// ─── Nota Fiscal ──────────────────────────────────────────────────────────────
export interface NotaFiscal {
  numero: string
  chaveAcesso: string
  status: string
  xmlConteudo: string
  valorTotal: number
}

// ─── Alertas ─────────────────────────────────────────────────────────────────
export type TipoAlerta = 'estoque_baixo' | 'vencimento_proximo' | 'vencimento_critico' | 'pedido'

export interface Alerta {
  idAlerta: number
  tipo: TipoAlerta
  mensagem: string
  idMedicamento?: number
  nomeMedicamento?: string
  criadoEm: string
  resolvido: boolean
}

// ─── Auditoria ────────────────────────────────────────────────────────────────
export interface LogAuditoria {
  idLog: number
  entidade: string
  idEntidade: number
  acao: string
  usuarioNome: string
  usuarioPerfil: UserRole
  detalhes: string
  criadoEm: string
}

export interface PaginatedResponse<T> {
  items: T[]
  totalItems: number
  paginaAtual: number
  totalPaginas: number
}

// ─── API ──────────────────────────────────────────────────────────────────────
export interface ApiError {
  message: string
  statusCode: number
  errors?: Record<string, string[]>
}
