# 💊 Projeto Remedio

Guia de instalação e configuração do ambiente de desenvolvimento.

---

## 🧰 Tecnologias Utilizadas

- **Frontend:** React + Node.js
- **Backend:** C# com .NET
- **Banco de Dados:** SQL Server

---

## ✅ Pré-requisitos

Antes de começar, certifique-se de ter instalado em sua máquina:

- [Node.js](https://nodejs.org/) (versão LTS recomendada)
- [.NET SDK](https://dotnet.microsoft.com/download) (versão compatível com o projeto)
- [SQL Server](https://www.microsoft.com/pt-br/sql-server/sql-server-downloads)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/pt-br/sql/ssms/download-sql-server-management-studio-ssms) *(opcional, mas recomendado)*

---

## 🖥️ Frontend — React

### 1. Acesse a pasta do frontend

```bash
cd frontend
```

> Ajuste o caminho conforme a estrutura do seu projeto.

### 2. Instale as dependências

```bash
npm install
```

### 3. Inicie o servidor de desenvolvimento

```bash
npm run dev
```

O frontend estará disponível em `http://localhost:5173` (ou na porta configurada no projeto).

---

## ⚙️ Backend — C# e .NET

### 1. Acesse a pasta do backend

```bash
cd backend
```

> Ajuste o caminho conforme a estrutura do seu projeto.

### 2. Restaure as dependências do projeto

```bash
dotnet restore
```

### 3. Configure a string de conexão

No arquivo `appsettings.json` (ou `appsettings.Development.json`), configure a conexão com o SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProjetoRemedio;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Se estiver usando SQL Express usar
```json
{  
  "ConnectionStrings": {
        "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=REMEDIO;Trusted_Connection=True;TrustServerCertificate=True;"
    }
}
```
### 4. Execute as migrations (se houver)

```bash
dotnet ef database update
```

### 5. Inicie o servidor

```bash
dotnet run
```

A API estará disponível conforme configurado no projeto (ex: `https://localhost:7000`).

---

## 🗄️ Banco de Dados — SQL Server

### 1. Instale o SQL Server

Baixe e instale o SQL Server pela [página oficial da Microsoft](https://www.microsoft.com/pt-br/sql-server/sql-server-downloads).

### 2. Certifique-se de que o serviço está rodando

No Windows, verifique se o serviço **SQL Server** está ativo no **Gerenciador de Serviços** ou via terminal:

```bash
# PowerShell (Windows)
Get-Service -Name MSSQLSERVER
```

### 3. Crie o banco de dados

Conecte-se ao SQL Server com o SSMS ou via terminal e crie o banco:

```sql
CREATE DATABASE ProjetoRemedio;
```

> Se o projeto utiliza migrations do Entity Framework, o banco pode ser criado automaticamente com `dotnet ef database update`.

---

## 🚀 Resumo rápido

```bash
# Frontend
cd frontend
npm install
npm run dev

# Backend
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

---

## 🆘 Problemas comuns

- **Node não reconhecido:** Certifique-se de que o Node.js foi instalado corretamente e está no PATH.
- **dotnet não encontrado:** Instale o .NET SDK e reinicie o terminal.
- **Erro de conexão com o banco:** Verifique se o SQL Server está rodando e se a string de conexão está correta.
