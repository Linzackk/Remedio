-- ============================================================
-- REMEDIO DISTRIBUIDORA — Script de Migração Inicial
-- SQL Server 2019+
-- Execute este script no banco criado antes de rodar a API
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'RemedioDB')
BEGIN
    CREATE DATABASE RemedioDB;
END
GO

USE RemedioDB;
GO

-- ── PERFIS ────────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Perfis')
BEGIN
    CREATE TABLE Perfis (
        IdPerfil INT IDENTITY(1,1) PRIMARY KEY,
        Nome     NVARCHAR(50) NOT NULL
    );
END
GO

-- ── USUARIOS ──────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        IdUsuario  INT IDENTITY(1,1) PRIMARY KEY,
        Nome       NVARCHAR(100) NOT NULL,
        Email      NVARCHAR(150) NOT NULL,
        SenhaHash  NVARCHAR(255) NOT NULL,
        IdPerfil   INT NOT NULL,
        Ativo      BIT NOT NULL DEFAULT 1,
        CriadoEm  DATETIME2 NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_Usuarios_Email FOREIGN KEY (IdPerfil) REFERENCES Perfis(IdPerfil),
        CONSTRAINT UQ_Email UNIQUE (Email)
    );
END
GO

-- ── CATEGORIAS ────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categorias')
BEGIN
    CREATE TABLE Categorias (
        IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
        Nome        NVARCHAR(100) NOT NULL,

        CONSTRAINT UQ_Categorias_Nome UNIQUE (Nome)
    );
END
GO

-- ── MEDICAMENTOS ──────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Medicamentos')
BEGIN
    CREATE TABLE Medicamentos (
        IdMedicamento INT IDENTITY(1,1) PRIMARY KEY,
        Nome          NVARCHAR(150) NOT NULL,
        Descricao     NVARCHAR(255) NULL,
        Dosagem       NVARCHAR(50)  NULL,
        Fabricante    NVARCHAR(100) NULL,
        Lote          NVARCHAR(50)  NOT NULL,
        Validade      DATE          NOT NULL,
        IdCategoria   INT           NOT NULL,
        PrecoUnitario DECIMAL(18,2) NOT NULL,
        Ativo         BIT           NOT NULL DEFAULT 1,

        CONSTRAINT FK_Medicamentos_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
    );
END
GO

-- ── ESTOQUES ──────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Estoques')
BEGIN
    CREATE TABLE Estoques (
        IdEstoque      INT IDENTITY(1,1) PRIMARY KEY,
        IdMedicamento  INT NOT NULL,
        Quantidade     INT NOT NULL,
        EstoqueMinimo  INT NOT NULL DEFAULT 0,
        DataEntrada    DATE NOT NULL DEFAULT GETDATE(),
        AtualizadoEm   DATETIME2 NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_Estoques_Medicamento UNIQUE (IdMedicamento),
        CONSTRAINT FK_Estoques_Medicamentos FOREIGN KEY (IdMedicamento) REFERENCES Medicamentos(IdMedicamento) ON DELETE CASCADE,
        CONSTRAINT CK_Estoque_Quantidade CHECK (Quantidade >= 0)
    );
END
GO

-- ── MOVIMENTACOES ─────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Movimentacoes')
BEGIN
    CREATE TABLE Movimentacoes (
        IdMovimentacao INT IDENTITY(1,1) PRIMARY KEY,
        IdMedicamento  INT          NOT NULL,
        IdUsuario      INT          NOT NULL,
        Tipo           NVARCHAR(20) NOT NULL CHECK (Tipo IN ('Entrada','Saida','Vencimento','Ajuste')),
        Quantidade     INT          NOT NULL,
        Observacao     NVARCHAR(500) NULL,
        Data           DATETIME2    NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_Movimentacoes_Medicamentos FOREIGN KEY (IdMedicamento) REFERENCES Medicamentos(IdMedicamento),
        CONSTRAINT FK_Movimentacoes_Usuarios     FOREIGN KEY (IdUsuario)     REFERENCES Usuarios(IdUsuario),
        CONSTRAINT CK_Movimentacao_Quantidade CHECK (Quantidade > 0)
    );
END
GO

-- ── ALERTAS ───────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Alertas')
BEGIN
    CREATE TABLE Alertas (
        IdAlerta      INT IDENTITY(1,1) PRIMARY KEY,
        IdMedicamento INT           NOT NULL,
        Tipo          NVARCHAR(30)  NOT NULL CHECK (Tipo IN ('EstoqueBaixo','ValidadeProxima','Vencido')),
        Mensagem      NVARCHAR(255) NOT NULL,
        Ativo         BIT           NOT NULL DEFAULT 1,
        CriadoEm     DATETIME2     NOT NULL DEFAULT GETDATE(),
        ResolvidoEm  DATETIME2     NULL,

        CONSTRAINT FK_Alertas_Medicamentos FOREIGN KEY (IdMedicamento) REFERENCES Medicamentos(IdMedicamento) ON DELETE CASCADE
    );
END
GO

-- ── FARMACIAS ─────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Farmacias')
BEGIN
    CREATE TABLE Farmacias (
        IdFarmacia   INT IDENTITY(1,1) PRIMARY KEY,
        RazaoSocial  NVARCHAR(150) NOT NULL,
        NomeFantasia NVARCHAR(100) NOT NULL,
        Cnpj         NVARCHAR(18)  NOT NULL,
        Email        NVARCHAR(150) NOT NULL,
        Telefone     NVARCHAR(20)  NULL,
        Endereco     NVARCHAR(255) NULL,
        Cidade       NVARCHAR(100) NULL,
        Estado       NVARCHAR(2)   NULL,
        Cep          NVARCHAR(9)   NULL,
        Ativa        BIT           NOT NULL DEFAULT 1,
        CriadaEm    DATETIME2     NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_Farmacias_Cnpj UNIQUE (Cnpj)
    );
END
GO

-- ── PEDIDOS ───────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pedidos')
BEGIN
    CREATE TABLE Pedidos (
        IdPedido         INT IDENTITY(1,1) PRIMARY KEY,
        IdFarmacia       INT           NOT NULL,
        IdUsuario        INT           NOT NULL,
        Status           NVARCHAR(30)  NOT NULL DEFAULT 'Pendente'
                         CHECK (Status IN ('Pendente','Confirmado','EmSeparacao','Expedido','Entregue','Cancelado')),
        CriadoEm        DATETIME2     NOT NULL DEFAULT GETDATE(),
        AtualizadoEm    DATETIME2     NULL,
        ValorTotal       DECIMAL(18,2) NOT NULL,
        DescontoAplicado DECIMAL(18,2) NOT NULL DEFAULT 0,
        NumeroNfe        NVARCHAR(50)  NULL,
        Observacao       NVARCHAR(500) NULL,

        CONSTRAINT FK_Pedidos_Farmacias FOREIGN KEY (IdFarmacia) REFERENCES Farmacias(IdFarmacia),
        CONSTRAINT FK_Pedidos_Usuarios  FOREIGN KEY (IdUsuario)  REFERENCES Usuarios(IdUsuario)
    );
END
GO

-- ── ITENS PEDIDO ──────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ItensPedido')
BEGIN
    CREATE TABLE ItensPedido (
        IdItemPedido  INT IDENTITY(1,1) PRIMARY KEY,
        IdPedido      INT           NOT NULL,
        IdMedicamento INT           NOT NULL,
        Quantidade    INT           NOT NULL,
        PrecoUnitario DECIMAL(18,2) NOT NULL,

        CONSTRAINT FK_ItensPedido_Pedidos      FOREIGN KEY (IdPedido)      REFERENCES Pedidos(IdPedido) ON DELETE CASCADE,
        CONSTRAINT FK_ItensPedido_Medicamentos FOREIGN KEY (IdMedicamento) REFERENCES Medicamentos(IdMedicamento)
    );
END
GO

-- ── NOTAS FISCAIS ─────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NotasFiscais')
BEGIN
    CREATE TABLE NotasFiscais (
        IdNotaFiscal INT IDENTITY(1,1) PRIMARY KEY,
        IdPedido     INT           NOT NULL,
        Numero       NVARCHAR(50)  NOT NULL,
        ChaveAcesso  NVARCHAR(100) NOT NULL,
        XmlConteudo  NVARCHAR(MAX) NOT NULL,
        Status       NVARCHAR(20)  NOT NULL DEFAULT 'Emitida'
                     CHECK (Status IN ('Emitida','Autorizada','Cancelada','Rejeitada')),
        EmitidaEm   DATETIME2     NOT NULL DEFAULT GETDATE(),
        ValorTotal   DECIMAL(18,2) NOT NULL,

        CONSTRAINT UQ_NotasFiscais_Pedido UNIQUE (IdPedido),
        CONSTRAINT FK_NotasFiscais_Pedidos FOREIGN KEY (IdPedido) REFERENCES Pedidos(IdPedido) ON DELETE CASCADE
    );
END
GO

-- ── AUDITORIA LOGS (append-only) ─────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditoriaLogs')
BEGIN
    CREATE TABLE AuditoriaLogs (
        IdAuditoria    BIGINT IDENTITY(1,1) PRIMARY KEY,
        IdUsuario      INT            NOT NULL,
        Entidade       NVARCHAR(100)  NOT NULL,
        EntidadeId     INT            NOT NULL,
        Acao           NVARCHAR(50)   NOT NULL,
        ValorAnterior  NVARCHAR(MAX)  NULL,
        ValorNovo      NVARCHAR(MAX)  NULL,
        IpOrigem       NVARCHAR(45)   NOT NULL DEFAULT '',
        OcorridoEm    DATETIME2      NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_AuditoriaLogs_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
    );
END
GO

-- ── ÍNDICES PARA PERFORMANCE ──────────────────────────────────────────────────
CREATE INDEX IF NOT EXISTS IX_Medicamentos_Validade   ON Medicamentos (Validade);
CREATE INDEX IF NOT EXISTS IX_Pedidos_IdFarmacia       ON Pedidos (IdFarmacia);
CREATE INDEX IF NOT EXISTS IX_Pedidos_Status           ON Pedidos (Status);
CREATE INDEX IF NOT EXISTS IX_AuditoriaLogs_Entidade   ON AuditoriaLogs (Entidade, EntidadeId);
CREATE INDEX IF NOT EXISTS IX_AuditoriaLogs_OcorridoEm ON AuditoriaLogs (OcorridoEm DESC);
GO

-- ── SEED DE DADOS INICIAIS ────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Perfis)
BEGIN
    INSERT INTO Perfis (Nome) VALUES ('ADMIN'), ('GESTOR'), ('OPERADOR'), ('FARMACIA');
END
GO

IF NOT EXISTS (SELECT 1 FROM Categorias)
BEGIN
    INSERT INTO Categorias (Nome) VALUES
        ('Analgésico'), ('Antibiótico'), ('Anti-inflamatório'),
        ('Antihipertensivo'), ('Vitaminas e Suplementos');
END
GO

-- Admin padrão — senha: Admin@123 (bcrypt hash)
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'admin@remedio.com')
BEGIN
    INSERT INTO Usuarios (Nome, Email, SenhaHash, IdPerfil, Ativo)
    VALUES (
        'Administrador REMEDIO',
        'admin@remedio.com',
        '$2a$12$YourBCryptHashHere_ReplaceWithRealHash',
        1, 1
    );
END
GO

PRINT 'Migração inicial concluída com sucesso!'
GO
