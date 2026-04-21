# 💊 REMÉDIO — Frontend Portal de Farmácias

Stack: **React 18 + TypeScript + Vite + Vitest + TDD**

---

## 📁 Estrutura do Projeto

```
src/
├── types/          # Interfaces e tipos TypeScript
├── services/       # Clientes HTTP (axios) por domínio
├── store/          # Estado global (Zustand)
├── utils/          # Funções utilitárias puras
├── components/
│   ├── ui/         # Button, Badge, Modal, Card, etc.
│   ├── layout/     # AppShell, Sidebar
│   └── auth/       # ProtectedRoute, RoleGuard
├── pages/
│   ├── auth/       # LoginPage
│   ├── dashboard/  # DashboardPage
│   ├── pedidos/    # PedidosPage
│   ├── estoque/    # EstoquePage
│   ├── farmacias/  # FarmaciasPage
│   └── alertas/    # AlertasPage, AuditoriaPage
├── styles/         # global.css com design system completo
└── tests/
    ├── mocks/      # MSW handlers (mock de toda a API)
    ├── unit/       # utils, store, services
    └── integration/# componentes e páginas
```

---

## 🚀 Setup

```bash
npm install
npm run dev        # http://localhost:5173
```

### Variável de ambiente

```env
VITE_API_URL=http://localhost:5001
```

---

## 🧪 Testes (TDD — meta ≥ 85%)

```bash
# Rodar todos os testes
npm test

# Modo watch
npm run test:watch

# Coverage HTML
npm run test:coverage
# Abrir: coverage/index.html
```

### Arquivos de teste

| Arquivo | Tipo | Cobertura |
|---|---|---|
| `unit/utils.test.ts` | Unitário | formatCurrency, formatDate, isValidCNPJ, etc. |
| `unit/authStore.test.ts` | Unitário | Zustand store + hierarquia de roles |
| `unit/authService.test.ts` | Unitário | login, logout, persistSession, isTokenExpired |
| `unit/pedidosService.test.ts` | Unitário | listar, criar, avançar, desconto, NF-e |
| `unit/services.test.ts` | Unitário | estoque, farmácias, alertas, auditoria |
| `integration/components.test.tsx` | Integração | Button, Badge, Modal, Card, EmptyState |
| `integration/LoginPage.test.tsx` | Integração | Login completo com validações |
| `integration/ProtectedRoute.test.tsx` | Integração | Guards e redirect |
| `integration/Sidebar.test.tsx` | Integração | Navegação por role |
| `integration/DashboardPage.test.tsx` | Integração | Stats e tabela por role |
| `integration/PedidosPage.test.tsx` | Integração | CRUD, modal, status, NF-e |
| `integration/EstoquePage.test.tsx` | Integração | Listagem e ajuste |
| `integration/FarmaciasPage.test.tsx` | Integração | Listagem e cadastro com validação |
| `integration/AlertasAuditoria.test.tsx` | Integração | Alertas e logs |

---

## 🔐 Hierarquia de Acesso

| Perfil | Acesso |
|---|---|
| **ADMIN** | Tudo |
| **GESTOR** | Tudo + dados financeiros + descontos |
| **OPERADOR** | Estoque, pedidos, alertas, NF-e |
| **FARMACIA** | Apenas pedidos próprios |

---

## 🎨 Design System

Design **dark pharmaceutical** com tokens CSS em `src/styles/global.css`:

- **Cores**: `--clr-primary` (#00c2ff), `--clr-accent` (#00ffb3), `--clr-danger` (#ff4b6e)
- **Tipografia**: Syne (display) + DM Sans (body) + DM Mono (código)
- **Componentes**: cards, badges, tabelas, formulários, modais

---

## 🌐 Integração com API

Todos os endpoints do `GUIA_TESTE_API.md` estão mapeados em `src/services/`.

O interceptor Axios em `src/services/api.ts`:
- Injeta `Authorization: Bearer {token}` automaticamente
- Redireciona para `/login` em caso de 401
- Normaliza erros para o tipo `ApiError`
