using Remedio.API.Data;
using Remedio.API.Models;

namespace Remedio.API.Data;

/// <summary>
/// Dados mockados para demonstração do sistema REMEDIO.
/// Chamado automaticamente no startup via Program.cs.
/// </summary>
public static class DemoSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await SeedPerfisAsync(db);
        await SeedCategoriasAsync(db);
        await SeedUsuariosAsync(db);
        await SeedFarmaciasAsync(db);
        await SeedMedicamentosAsync(db);
        await SeedEstoquesAsync(db);
        await SeedAlertasAsync(db);
        await SeedPedidosAsync(db);
        await SeedAuditoriaAsync(db);
    }

    // ── PERFIS ────────────────────────────────────────────────────────────────
    private static async Task SeedPerfisAsync(ApplicationDbContext db)
    {
        if (db.Perfis.Any()) return;

        db.Perfis.AddRange(
            new Perfil { Nome = "ADMIN" },
            new Perfil { Nome = "GESTOR" },
            new Perfil { Nome = "OPERADOR" },
            new Perfil { Nome = "FARMACIA" }
        );
        await db.SaveChangesAsync();
    }

    // ── CATEGORIAS ────────────────────────────────────────────────────────────
    private static async Task SeedCategoriasAsync(ApplicationDbContext db)
    {
        if (db.Categorias.Any()) return;

        db.Categorias.AddRange(
            new Categoria { Nome = "Analgésico" },
            new Categoria { Nome = "Antibiótico" },
            new Categoria { Nome = "Anti-inflamatório" },
            new Categoria { Nome = "Antihipertensivo" },
            new Categoria { Nome = "Vitaminas e Suplementos" },
            new Categoria { Nome = "Antiácido" },
            new Categoria { Nome = "Antidiabético" },
            new Categoria { Nome = "Antialérgico" }
        );
        await db.SaveChangesAsync();
    }

    // ── USUÁRIOS ──────────────────────────────────────────────────────────────
    private static async Task SeedUsuariosAsync(ApplicationDbContext db)
    {
        if (db.Usuarios.Any()) return;

        var perfilAdmin = db.Perfis.First(p => p.Nome == "ADMIN").IdPerfil;
        var perfilGestor = db.Perfis.First(p => p.Nome == "GESTOR").IdPerfil;
        var perfilOperador = db.Perfis.First(p => p.Nome == "OPERADOR").IdPerfil;
        var perfilFarmacia = db.Perfis.First(p => p.Nome == "FARMACIA").IdPerfil;

        db.Usuarios.AddRange(
            new Usuario
            {
                Nome = "Administrador REMEDIO",
                Email = "admin@remedio.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                IdPerfil = perfilAdmin,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-6)
            },
            new Usuario
            {
                Nome = "Carlos Mendonça",
                Email = "carlos.gestor@remedio.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Gestor@123"),
                IdPerfil = perfilGestor,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-5)
            },
            new Usuario
            {
                Nome = "Ana Paula Ferreira",
                Email = "ana.operador@remedio.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Operador@123"),
                IdPerfil = perfilOperador,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-4)
            },
            new Usuario
            {
                Nome = "Lucas Oliveira",
                Email = "lucas.operador@remedio.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Operador@123"),
                IdPerfil = perfilOperador,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-3)
            },
            new Usuario
            {
                Nome = "Drogaria SP — Compras",
                Email = "compras@drogariasp.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Farmacia@123"),
                IdPerfil = perfilFarmacia,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-4)
            },
            new Usuario
            {
                Nome = "Saúde Total — Compras",
                Email = "compras@saudetotal.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Farmacia@123"),
                IdPerfil = perfilFarmacia,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-3)
            },
            new Usuario
            {
                Nome = "Bem Estar — Compras",
                Email = "compras@bemestar.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Farmacia@123"),
                IdPerfil = perfilFarmacia,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-2)
            },
            new Usuario
            {
                Nome = "FarmaClub — Compras",
                Email = "compras@farmaclub.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Farmacia@123"),
                IdPerfil = perfilFarmacia,
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddMonths(-1)
            }
        );
        await db.SaveChangesAsync();
    }

    // ── FARMÁCIAS ─────────────────────────────────────────────────────────────
    private static async Task SeedFarmaciasAsync(ApplicationDbContext db)
    {
        if (db.Farmacias.Any()) return;

        db.Farmacias.AddRange(
            new Farmacia
            {
                RazaoSocial = "Drogaria São Paulo Ltda",
                NomeFantasia = "Drogaria SP",
                Cnpj = "12.345.678/0001-90",
                Email = "contato@drogariasp.com",
                Telefone = "(11) 3333-4444",
                Endereco = "Av. Paulista, 1000",
                Cidade = "São Paulo",
                Estado = "SP",
                Cep = "01310-100",
                Ativa = true,
                CriadaEm = DateTime.UtcNow.AddMonths(-4)
            },
            new Farmacia
            {
                RazaoSocial = "Farmácia Saúde Total Ltda",
                NomeFantasia = "Saúde Total",
                Cnpj = "98.765.432/0001-10",
                Email = "contato@saudetotal.com",
                Telefone = "(21) 4444-5555",
                Endereco = "Rua das Flores, 200",
                Cidade = "Rio de Janeiro",
                Estado = "RJ",
                Cep = "20040-020",
                Ativa = true,
                CriadaEm = DateTime.UtcNow.AddMonths(-3)
            },
            new Farmacia
            {
                RazaoSocial = "Farmácias Bem Estar S/A",
                NomeFantasia = "Bem Estar",
                Cnpj = "11.222.333/0001-44",
                Email = "contato@bemestar.com",
                Telefone = "(31) 5555-6666",
                Endereco = "Rua da Saúde, 50",
                Cidade = "Belo Horizonte",
                Estado = "MG",
                Cep = "30112-000",
                Ativa = true,
                CriadaEm = DateTime.UtcNow.AddMonths(-2)
            },
            new Farmacia
            {
                RazaoSocial = "FarmaClub Comércio de Medicamentos Ltda",
                NomeFantasia = "FarmaClub",
                Cnpj = "55.666.777/0001-88",
                Email = "contato@farmaclub.com",
                Telefone = "(41) 7777-8888",
                Endereco = "Av. das Américas, 300",
                Cidade = "Curitiba",
                Estado = "PR",
                Cep = "80010-010",
                Ativa = true,
                CriadaEm = DateTime.UtcNow.AddMonths(-1)
            },
            new Farmacia
            {
                RazaoSocial = "Drogaria Norte Ltda",
                NomeFantasia = "Drogaria Norte",
                Cnpj = "33.444.555/0001-22",
                Email = "contato@drogarianorte.com",
                Telefone = "(92) 9999-0000",
                Endereco = "Rua Amazonas, 400",
                Cidade = "Manaus",
                Estado = "AM",
                Cep = "69010-010",
                Ativa = false,
                CriadaEm = DateTime.UtcNow.AddMonths(-6)
            }
        );
        await db.SaveChangesAsync();
    }

    // ── MEDICAMENTOS ──────────────────────────────────────────────────────────
    private static async Task SeedMedicamentosAsync(ApplicationDbContext db)
    {
        if (db.Medicamentos.Any()) return;

        var catAnalgesico = db.Categorias.First(c => c.Nome == "Analgésico").IdCategoria;
        var catAntibiotico = db.Categorias.First(c => c.Nome == "Antibiótico").IdCategoria;
        var catAntiInflam = db.Categorias.First(c => c.Nome == "Anti-inflamatório").IdCategoria;
        var catAntiHiper = db.Categorias.First(c => c.Nome == "Antihipertensivo").IdCategoria;
        var catVitaminas = db.Categorias.First(c => c.Nome == "Vitaminas e Suplementos").IdCategoria;
        var catAntiacido = db.Categorias.First(c => c.Nome == "Antiácido").IdCategoria;
        var catAntidiabetico = db.Categorias.First(c => c.Nome == "Antidiabético").IdCategoria;
        var catAntialergico = db.Categorias.First(c => c.Nome == "Antialérgico").IdCategoria;

        db.Medicamentos.AddRange(

            // ── ANALGÉSICOS ───────────────────────────────────────────────
            new Medicamento
            {
                Nome = "Paracetamol 500mg",
                Descricao = "Analgésico e antitérmico de uso geral",
                Dosagem = "500mg",
                Fabricante = "EMS Pharma",
                Lote = "EMS-2024-001",
                Validade = DateTime.UtcNow.AddMonths(18),
                IdCategoria = catAnalgesico,
                PrecoUnitario = 3.50m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Dipirona Sódica 1g",
                Descricao = "Analgésico e antitérmico potente",
                Dosagem = "1g",
                Fabricante = "Medley",
                Lote = "MDL-2024-002",
                Validade = DateTime.UtcNow.AddMonths(24),
                IdCategoria = catAnalgesico,
                PrecoUnitario = 4.80m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Codeína 30mg",
                Descricao = "Analgésico opioide para dores moderadas a intensas",
                Dosagem = "30mg",
                Fabricante = "Cristália",
                Lote = "CRI-2024-003",
                Validade = DateTime.UtcNow.AddMonths(12),
                IdCategoria = catAnalgesico,
                PrecoUnitario = 18.90m,
                Ativo = true
            },

            // ── ANTIBIÓTICOS ──────────────────────────────────────────────
            new Medicamento
            {
                Nome = "Amoxicilina 500mg",
                Descricao = "Antibiótico de amplo espectro — penicilínico",
                Dosagem = "500mg",
                Fabricante = "Eurofarma",
                Lote = "EUR-2024-004",
                Validade = DateTime.UtcNow.AddMonths(20),
                IdCategoria = catAntibiotico,
                PrecoUnitario = 12.50m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Azitromicina 500mg",
                Descricao = "Antibiótico macrolídeo de uso amplo",
                Dosagem = "500mg",
                Fabricante = "Sandoz",
                Lote = "SDZ-2024-005",
                Validade = DateTime.UtcNow.AddMonths(15),
                IdCategoria = catAntibiotico,
                PrecoUnitario = 22.00m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Ciprofloxacino 500mg",
                Descricao = "Fluoroquinolona de segunda geração",
                Dosagem = "500mg",
                Fabricante = "Bayer",
                Lote = "BAY-2024-006",
                Validade = DateTime.UtcNow.AddDays(25), // próximo do vencimento
                IdCategoria = catAntibiotico,
                PrecoUnitario = 19.90m,
                Ativo = true
            },

            // ── ANTI-INFLAMATÓRIOS ────────────────────────────────────────
            new Medicamento
            {
                Nome = "Ibuprofeno 600mg",
                Descricao = "Anti-inflamatório não esteroidal (AINE)",
                Dosagem = "600mg",
                Fabricante = "Hypermarcas",
                Lote = "HYP-2024-007",
                Validade = DateTime.UtcNow.AddMonths(22),
                IdCategoria = catAntiInflam,
                PrecoUnitario = 8.70m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Nimesulida 100mg",
                Descricao = "Anti-inflamatório seletivo COX-2",
                Dosagem = "100mg",
                Fabricante = "Aché",
                Lote = "ACH-2024-008",
                Validade = DateTime.UtcNow.AddMonths(10),
                IdCategoria = catAntiInflam,
                PrecoUnitario = 6.30m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Dexametasona 4mg",
                Descricao = "Corticosteroide anti-inflamatório potente",
                Dosagem = "4mg",
                Fabricante = "Teuto",
                Lote = "TEU-2024-009",
                Validade = DateTime.UtcNow.AddDays(-5), // VENCIDO
                IdCategoria = catAntiInflam,
                PrecoUnitario = 7.20m,
                Ativo = true
            },

            // ── ANTIHIPERTENSIVOS ─────────────────────────────────────────
            new Medicamento
            {
                Nome = "Losartana Potássica 50mg",
                Descricao = "Antagonista do receptor de angiotensina II",
                Dosagem = "50mg",
                Fabricante = "EMS Pharma",
                Lote = "EMS-2024-010",
                Validade = DateTime.UtcNow.AddMonths(30),
                IdCategoria = catAntiHiper,
                PrecoUnitario = 9.90m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Enalapril 10mg",
                Descricao = "Inibidor da enzima conversora de angiotensina",
                Dosagem = "10mg",
                Fabricante = "Merck",
                Lote = "MRK-2024-011",
                Validade = DateTime.UtcNow.AddMonths(28),
                IdCategoria = catAntiHiper,
                PrecoUnitario = 11.50m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Amlodipino 5mg",
                Descricao = "Bloqueador dos canais de cálcio",
                Dosagem = "5mg",
                Fabricante = "Pfizer",
                Lote = "PFZ-2024-012",
                Validade = DateTime.UtcNow.AddMonths(36),
                IdCategoria = catAntiHiper,
                PrecoUnitario = 14.00m,
                Ativo = true
            },

            // ── VITAMINAS ─────────────────────────────────────────────────
            new Medicamento
            {
                Nome = "Vitamina C 1000mg",
                Descricao = "Ácido ascórbico — reforço imunológico",
                Dosagem = "1000mg",
                Fabricante = "Vitamed",
                Lote = "VIT-2024-013",
                Validade = DateTime.UtcNow.AddMonths(24),
                IdCategoria = catVitaminas,
                PrecoUnitario = 18.00m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Vitamina D3 2000UI",
                Descricao = "Colecalciferol — saúde óssea e imunidade",
                Dosagem = "2000UI",
                Fabricante = "Natulab",
                Lote = "NAT-2024-014",
                Validade = DateTime.UtcNow.AddMonths(18),
                IdCategoria = catVitaminas,
                PrecoUnitario = 24.90m,
                Ativo = true
            },

            // ── ANTIÁCIDOS ────────────────────────────────────────────────
            new Medicamento
            {
                Nome = "Omeprazol 20mg",
                Descricao = "Inibidor da bomba de prótons",
                Dosagem = "20mg",
                Fabricante = "AstraZeneca",
                Lote = "AZN-2024-015",
                Validade = DateTime.UtcNow.AddMonths(14),
                IdCategoria = catAntiacido,
                PrecoUnitario = 7.50m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Pantoprazol 40mg",
                Descricao = "Inibidor da bomba de prótons de segunda geração",
                Dosagem = "40mg",
                Fabricante = "Takeda",
                Lote = "TKD-2024-016",
                Validade = DateTime.UtcNow.AddMonths(20),
                IdCategoria = catAntiacido,
                PrecoUnitario = 10.20m,
                Ativo = true
            },

            // ── ANTIDIABÉTICOS ────────────────────────────────────────────
            new Medicamento
            {
                Nome = "Metformina 850mg",
                Descricao = "Biguanida — antidiabético oral de primeira linha",
                Dosagem = "850mg",
                Fabricante = "Merck",
                Lote = "MRK-2024-017",
                Validade = DateTime.UtcNow.AddMonths(26),
                IdCategoria = catAntidiabetico,
                PrecoUnitario = 5.90m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Glibenclamida 5mg",
                Descricao = "Sulfonilureia — estimulante da secreção de insulina",
                Dosagem = "5mg",
                Fabricante = "Sanofi",
                Lote = "SNF-2024-018",
                Validade = DateTime.UtcNow.AddMonths(16),
                IdCategoria = catAntidiabetico,
                PrecoUnitario = 8.40m,
                Ativo = true
            },

            // ── ANTIALÉRGICOS ─────────────────────────────────────────────
            new Medicamento
            {
                Nome = "Loratadina 10mg",
                Descricao = "Anti-histamínico de segunda geração não sedante",
                Dosagem = "10mg",
                Fabricante = "Hypermarcas",
                Lote = "HYP-2024-019",
                Validade = DateTime.UtcNow.AddMonths(22),
                IdCategoria = catAntialergico,
                PrecoUnitario = 6.80m,
                Ativo = true
            },
            new Medicamento
            {
                Nome = "Cetirizina 10mg",
                Descricao = "Anti-histamínico potente de segunda geração",
                Dosagem = "10mg",
                Fabricante = "UCB Pharma",
                Lote = "UCB-2024-020",
                Validade = DateTime.UtcNow.AddDays(20), // próximo do vencimento
                IdCategoria = catAntialergico,
                PrecoUnitario = 9.10m,
                Ativo = true
            }
        );
        await db.SaveChangesAsync();
    }

    // ── ESTOQUES ──────────────────────────────────────────────────────────────
    private static async Task SeedEstoquesAsync(ApplicationDbContext db)
    {
        if (db.Estoques.Any()) return;

        var medicamentos = db.Medicamentos.ToList();

        // Mapeia nome → (quantidade, estoque mínimo)
        var config = new Dictionary<string, (int qtd, int min)>
        {
            ["Paracetamol 500mg"] = (850, 100),
            ["Dipirona Sódica 1g"] = (620, 80),
            ["Codeína 30mg"] = (180, 30),
            ["Amoxicilina 500mg"] = (540, 60),
            ["Azitromicina 500mg"] = (310, 50),
            ["Ciprofloxacino 500mg"] = (25, 40),   // abaixo do mínimo + quase vencido
            ["Ibuprofeno 600mg"] = (720, 80),
            ["Nimesulida 100mg"] = (390, 50),
            ["Dexametasona 4mg"] = (80, 40),   // vencido
            ["Losartana Potássica 50mg"] = (1100, 100),
            ["Enalapril 10mg"] = (760, 80),
            ["Amlodipino 5mg"] = (430, 60),
            ["Vitamina C 1000mg"] = (950, 100),
            ["Vitamina D3 2000UI"] = (580, 70),
            ["Omeprazol 20mg"] = (870, 90),
            ["Pantoprazol 40mg"] = (490, 60),
            ["Metformina 850mg"] = (1200, 120),
            ["Glibenclamida 5mg"] = (15, 50),   // muito abaixo do mínimo
            ["Loratadina 10mg"] = (640, 70),
            ["Cetirizina 10mg"] = (18, 40),   // abaixo do mínimo + quase vencido
        };

        foreach (var med in medicamentos)
        {
            if (!config.TryGetValue(med.Nome, out var c)) continue;

            db.Estoques.Add(new Estoque
            {
                IdMedicamento = med.IdMedicamento,
                Quantidade = c.qtd,
                EstoqueMinimo = c.min,
                DataEntrada = DateTime.UtcNow.AddDays(-Random.Shared.Next(10, 90)),
                AtualizadoEm = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 10))
            });
        }
        await db.SaveChangesAsync();
    }

    // ── ALERTAS ───────────────────────────────────────────────────────────────
    private static async Task SeedAlertasAsync(ApplicationDbContext db)
    {
        if (db.Alertas.Any()) return;

        var ciprofloxacino = db.Medicamentos.FirstOrDefault(m => m.Nome == "Ciprofloxacino 500mg");
        var dexametasona = db.Medicamentos.FirstOrDefault(m => m.Nome == "Dexametasona 4mg");
        var glibenclamida = db.Medicamentos.FirstOrDefault(m => m.Nome == "Glibenclamida 5mg");
        var cetirizina = db.Medicamentos.FirstOrDefault(m => m.Nome == "Cetirizina 10mg");

        if (ciprofloxacino is not null)
        {
            db.Alertas.AddRange(
                new Alerta
                {
                    IdMedicamento = ciprofloxacino.IdMedicamento,
                    Tipo = TipoAlerta.EstoqueBaixo,
                    Mensagem = $"Ciprofloxacino 500mg está abaixo do estoque mínimo (25/40 unidades).",
                    Ativo = true,
                    CriadoEm = DateTime.UtcNow.AddDays(-2)
                },
                new Alerta
                {
                    IdMedicamento = ciprofloxacino.IdMedicamento,
                    Tipo = TipoAlerta.ValidadeProxima,
                    Mensagem = $"Ciprofloxacino 500mg vence em 25 dias — lote BAY-2024-006.",
                    Ativo = true,
                    CriadoEm = DateTime.UtcNow.AddDays(-1)
                }
            );
        }

        if (dexametasona is not null)
        {
            db.Alertas.Add(new Alerta
            {
                IdMedicamento = dexametasona.IdMedicamento,
                Tipo = TipoAlerta.Vencido,
                Mensagem = "Dexametasona 4mg — lote TEU-2024-009 está VENCIDO. Remover do estoque imediatamente.",
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddDays(-5)
            });
        }

        if (glibenclamida is not null)
        {
            db.Alertas.Add(new Alerta
            {
                IdMedicamento = glibenclamida.IdMedicamento,
                Tipo = TipoAlerta.EstoqueBaixo,
                Mensagem = "Glibenclamida 5mg está criticamente abaixo do mínimo (15/50 unidades). Reposição urgente.",
                Ativo = true,
                CriadoEm = DateTime.UtcNow.AddDays(-3)
            });
        }

        if (cetirizina is not null)
        {
            db.Alertas.AddRange(
                new Alerta
                {
                    IdMedicamento = cetirizina.IdMedicamento,
                    Tipo = TipoAlerta.EstoqueBaixo,
                    Mensagem = "Cetirizina 10mg abaixo do mínimo (18/40 unidades).",
                    Ativo = true,
                    CriadoEm = DateTime.UtcNow.AddDays(-1)
                },
                new Alerta
                {
                    IdMedicamento = cetirizina.IdMedicamento,
                    Tipo = TipoAlerta.ValidadeProxima,
                    Mensagem = "Cetirizina 10mg vence em 20 dias — lote UCB-2024-020.",
                    Ativo = true,
                    CriadoEm = DateTime.UtcNow
                }
            );
        }

        // Alerta já resolvido (histórico)
        var paracetamol = db.Medicamentos.FirstOrDefault(m => m.Nome == "Paracetamol 500mg");
        if (paracetamol is not null)
        {
            db.Alertas.Add(new Alerta
            {
                IdMedicamento = paracetamol.IdMedicamento,
                Tipo = TipoAlerta.EstoqueBaixo,
                Mensagem = "Paracetamol 500mg estava abaixo do mínimo — reposição realizada.",
                Ativo = false,
                CriadoEm = DateTime.UtcNow.AddDays(-15),
                ResolvidoEm = DateTime.UtcNow.AddDays(-14)
            });
        }

        await db.SaveChangesAsync();
    }

    // ── PEDIDOS ───────────────────────────────────────────────────────────────
    private static async Task SeedPedidosAsync(ApplicationDbContext db)
    {
        if (db.Pedidos.Any()) return;

        var farmDrogariaSP = db.Farmacias.First(f => f.NomeFantasia == "Drogaria SP");
        var farmSaudTotal = db.Farmacias.First(f => f.NomeFantasia == "Saúde Total");
        var farmBemEstar = db.Farmacias.First(f => f.NomeFantasia == "Bem Estar");
        var farmFarmaClub = db.Farmacias.First(f => f.NomeFantasia == "FarmaClub");

        var usuAdmin = db.Usuarios.First(u => u.Email == "admin@remedio.com");
        var usuOperador = db.Usuarios.First(u => u.Email == "ana.operador@remedio.com");
        var usuGestor = db.Usuarios.First(u => u.Email == "carlos.gestor@remedio.com");
        var usuDrogSP = db.Usuarios.First(u => u.Email == "compras@drogariasp.com");
        var usuSaudTotal = db.Usuarios.First(u => u.Email == "compras@saudetotal.com");
        var usuBemEstar = db.Usuarios.First(u => u.Email == "compras@bemestar.com");
        var usuFarmaClub = db.Usuarios.First(u => u.Email == "compras@farmaclub.com");

        var paracetamol = db.Medicamentos.First(m => m.Nome == "Paracetamol 500mg");
        var dipirona = db.Medicamentos.First(m => m.Nome == "Dipirona Sódica 1g");
        var amoxicilina = db.Medicamentos.First(m => m.Nome == "Amoxicilina 500mg");
        var ibuprofeno = db.Medicamentos.First(m => m.Nome == "Ibuprofeno 600mg");
        var losartana = db.Medicamentos.First(m => m.Nome == "Losartana Potássica 50mg");
        var omeprazol = db.Medicamentos.First(m => m.Nome == "Omeprazol 20mg");
        var metformina = db.Medicamentos.First(m => m.Nome == "Metformina 850mg");
        var vitamC = db.Medicamentos.First(m => m.Nome == "Vitamina C 1000mg");
        var loratadina = db.Medicamentos.First(m => m.Nome == "Loratadina 10mg");
        var azitromicina = db.Medicamentos.First(m => m.Nome == "Azitromicina 500mg");
        var enalapril = db.Medicamentos.First(m => m.Nome == "Enalapril 10mg");
        var vitamD = db.Medicamentos.First(m => m.Nome == "Vitamina D3 2000UI");

        var pedidos = new List<Pedido>
        {
            // ── Pedido 1 — Entregue com NF-e ─────────────────────────────
            new Pedido
            {
                IdFarmacia = farmDrogariaSP.IdFarmacia,
                IdUsuario = usuDrogSP.IdUsuario,
                Status = StatusPedido.Entregue,
                CriadoEm = DateTime.UtcNow.AddDays(-30),
                AtualizadoEm = DateTime.UtcNow.AddDays(-28),
                ValorTotal = 0,
                DescontoAplicado = 0,
                NumeroNfe = "NFE-20240322-000001",
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = paracetamol.IdMedicamento, Quantidade = 100, PrecoUnitario = paracetamol.PrecoUnitario },
                    new() { IdMedicamento = dipirona.IdMedicamento,    Quantidade = 80,  PrecoUnitario = dipirona.PrecoUnitario },
                    new() { IdMedicamento = omeprazol.IdMedicamento,   Quantidade = 60,  PrecoUnitario = omeprazol.PrecoUnitario }
                }
            },

            // ── Pedido 2 — Entregue com desconto ─────────────────────────
            new Pedido
            {
                IdFarmacia = farmSaudTotal.IdFarmacia,
                IdUsuario = usuSaudTotal.IdUsuario,
                Status = StatusPedido.Entregue,
                CriadoEm = DateTime.UtcNow.AddDays(-25),
                AtualizadoEm = DateTime.UtcNow.AddDays(-23),
                ValorTotal = 0,
                DescontoAplicado = 0,
                NumeroNfe = "NFE-20240327-000002",
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = losartana.IdMedicamento,   Quantidade = 200, PrecoUnitario = losartana.PrecoUnitario },
                    new() { IdMedicamento = enalapril.IdMedicamento,   Quantidade = 150, PrecoUnitario = enalapril.PrecoUnitario },
                    new() { IdMedicamento = metformina.IdMedicamento,  Quantidade = 120, PrecoUnitario = metformina.PrecoUnitario }
                }
            },

            // ── Pedido 3 — Expedido (NF-e emitida) ───────────────────────
            new Pedido
            {
                IdFarmacia = farmBemEstar.IdFarmacia,
                IdUsuario = usuBemEstar.IdUsuario,
                Status = StatusPedido.Expedido,
                CriadoEm = DateTime.UtcNow.AddDays(-5),
                AtualizadoEm = DateTime.UtcNow.AddDays(-2),
                ValorTotal = 0,
                DescontoAplicado = 0,
                NumeroNfe = "NFE-20240417-000003",
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = amoxicilina.IdMedicamento,  Quantidade = 50, PrecoUnitario = amoxicilina.PrecoUnitario },
                    new() { IdMedicamento = azitromicina.IdMedicamento, Quantidade = 40, PrecoUnitario = azitromicina.PrecoUnitario },
                    new() { IdMedicamento = ibuprofeno.IdMedicamento,   Quantidade = 80, PrecoUnitario = ibuprofeno.PrecoUnitario }
                }
            },

            // ── Pedido 4 — Em Separação ───────────────────────────────────
            new Pedido
            {
                IdFarmacia = farmFarmaClub.IdFarmacia,
                IdUsuario = usuFarmaClub.IdUsuario,
                Status = StatusPedido.EmSeparacao,
                CriadoEm = DateTime.UtcNow.AddDays(-3),
                AtualizadoEm = DateTime.UtcNow.AddDays(-1),
                ValorTotal = 0,
                DescontoAplicado = 0,
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = vitamC.IdMedicamento,    Quantidade = 60,  PrecoUnitario = vitamC.PrecoUnitario },
                    new() { IdMedicamento = vitamD.IdMedicamento,    Quantidade = 40,  PrecoUnitario = vitamD.PrecoUnitario },
                    new() { IdMedicamento = loratadina.IdMedicamento, Quantidade = 100, PrecoUnitario = loratadina.PrecoUnitario }
                }
            },

            // ── Pedido 5 — Confirmado com desconto ───────────────────────
            new Pedido
            {
                IdFarmacia = farmDrogariaSP.IdFarmacia,
                IdUsuario = usuDrogSP.IdUsuario,
                Status = StatusPedido.Confirmado,
                CriadoEm = DateTime.UtcNow.AddDays(-2),
                AtualizadoEm = DateTime.UtcNow.AddDays(-1),
                ValorTotal = 0,
                DescontoAplicado = 0,
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = metformina.IdMedicamento, Quantidade = 200, PrecoUnitario = metformina.PrecoUnitario },
                    new() { IdMedicamento = losartana.IdMedicamento,  Quantidade = 150, PrecoUnitario = losartana.PrecoUnitario }
                }
            },

            // ── Pedido 6 — Pendente ───────────────────────────────────────
            new Pedido
            {
                IdFarmacia = farmSaudTotal.IdFarmacia,
                IdUsuario = usuSaudTotal.IdUsuario,
                Status = StatusPedido.Pendente,
                CriadoEm = DateTime.UtcNow.AddHours(-4),
                ValorTotal = 0,
                DescontoAplicado = 0,
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = paracetamol.IdMedicamento, Quantidade = 50, PrecoUnitario = paracetamol.PrecoUnitario },
                    new() { IdMedicamento = dipirona.IdMedicamento,    Quantidade = 30, PrecoUnitario = dipirona.PrecoUnitario },
                    new() { IdMedicamento = omeprazol.IdMedicamento,   Quantidade = 25, PrecoUnitario = omeprazol.PrecoUnitario }
                }
            },

            // ── Pedido 7 — Cancelado ──────────────────────────────────────
            new Pedido
            {
                IdFarmacia = farmBemEstar.IdFarmacia,
                IdUsuario = usuBemEstar.IdUsuario,
                Status = StatusPedido.Cancelado,
                CriadoEm = DateTime.UtcNow.AddDays(-10),
                AtualizadoEm = DateTime.UtcNow.AddDays(-9),
                ValorTotal = 0,
                DescontoAplicado = 0,
                Observacao = "Farmácia solicitou cancelamento por erro no pedido.",
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = ibuprofeno.IdMedicamento, Quantidade = 30, PrecoUnitario = ibuprofeno.PrecoUnitario }
                }
            },

            // ── Pedido 8 — Pendente recente ───────────────────────────────
            new Pedido
            {
                IdFarmacia = farmFarmaClub.IdFarmacia,
                IdUsuario = usuFarmaClub.IdUsuario,
                Status = StatusPedido.Pendente,
                CriadoEm = DateTime.UtcNow.AddMinutes(-30),
                ValorTotal = 0,
                DescontoAplicado = 0,
                Itens = new List<ItemPedido>
                {
                    new() { IdMedicamento = amoxicilina.IdMedicamento, Quantidade = 40, PrecoUnitario = amoxicilina.PrecoUnitario },
                    new() { IdMedicamento = loratadina.IdMedicamento,  Quantidade = 60, PrecoUnitario = loratadina.PrecoUnitario }
                }
            }
        };

        // Calcula ValorTotal de cada pedido
        foreach (var pedido in pedidos)
        {
            pedido.ValorTotal = pedido.Itens.Sum(i => i.Quantidade * i.PrecoUnitario);
        }

        // Aplica desconto de 8% nos pedidos Entregues (simulação de negociação)
        pedidos[0].DescontoAplicado = Math.Round(pedidos[0].ValorTotal * 0.08m, 2);
        pedidos[1].DescontoAplicado = Math.Round(pedidos[1].ValorTotal * 0.10m, 2);
        pedidos[4].DescontoAplicado = Math.Round(pedidos[4].ValorTotal * 0.05m, 2);

        db.Pedidos.AddRange(pedidos);
        await db.SaveChangesAsync();

        // Adiciona NF-e para pedidos que têm NumeroNfe
        foreach (var pedido in pedidos.Where(p => p.NumeroNfe != null))
        {
            db.NotasFiscais.Add(new NotaFiscal
            {
                IdPedido = pedido.IdPedido,
                Numero = pedido.NumeroNfe!,
                ChaveAcesso = Guid.NewGuid().ToString("N").ToUpper(),
                XmlConteudo = $"<?xml version=\"1.0\"?><nfeProc><NFe><infNFe><ide><nNF>{pedido.NumeroNfe}</nNF></ide></infNFe></NFe></nfeProc>",
                Status = StatusNfe.Autorizada,
                EmitidaEm = pedido.AtualizadoEm ?? pedido.CriadoEm,
                ValorTotal = pedido.ValorTotal - pedido.DescontoAplicado
            });
        }
        await db.SaveChangesAsync();
    }

    // ── AUDITORIA ─────────────────────────────────────────────────────────────
    private static async Task SeedAuditoriaAsync(ApplicationDbContext db)
    {
        if (db.AuditoriaLogs.Any()) return;

        var admin = db.Usuarios.First(u => u.Email == "admin@remedio.com");
        var gestor = db.Usuarios.First(u => u.Email == "carlos.gestor@remedio.com");
        var operador = db.Usuarios.First(u => u.Email == "ana.operador@remedio.com");

        db.AuditoriaLogs.AddRange(
            new AuditoriaLog
            {
                IdUsuario = admin.IdUsuario,
                Entidade = "Medicamento",
                EntidadeId = 1,
                Acao = "Criado",
                ValorAnterior = null,
                ValorNovo = "Paracetamol 500mg",
                IpOrigem = "192.168.1.10",
                OcorridoEm = DateTime.UtcNow.AddDays(-30)
            },
            new AuditoriaLog
            {
                IdUsuario = operador.IdUsuario,
                Entidade = "Estoque",
                EntidadeId = 1,
                Acao = "Entrada",
                ValorAnterior = "200",
                ValorNovo = "850",
                IpOrigem = "192.168.1.12",
                OcorridoEm = DateTime.UtcNow.AddDays(-15)
            },
            new AuditoriaLog
            {
                IdUsuario = gestor.IdUsuario,
                Entidade = "Pedido",
                EntidadeId = 1,
                Acao = "DescontoAplicado",
                ValorAnterior = "0",
                ValorNovo = "8% - Negociação volume",
                IpOrigem = "192.168.1.11",
                OcorridoEm = DateTime.UtcNow.AddDays(-28)
            },
            new AuditoriaLog
            {
                IdUsuario = operador.IdUsuario,
                Entidade = "Pedido",
                EntidadeId = 3,
                Acao = "StatusAtualizado",
                ValorAnterior = "Confirmado",
                ValorNovo = "Expedido",
                IpOrigem = "192.168.1.12",
                OcorridoEm = DateTime.UtcNow.AddDays(-2)
            },
            new AuditoriaLog
            {
                IdUsuario = admin.IdUsuario,
                Entidade = "Alerta",
                EntidadeId = 1,
                Acao = "Resolvido",
                ValorAnterior = "Ativo",
                ValorNovo = "Resolvido",
                IpOrigem = "192.168.1.10",
                OcorridoEm = DateTime.UtcNow.AddDays(-14)
            },
            new AuditoriaLog
            {
                IdUsuario = gestor.IdUsuario,
                Entidade = "Medicamento",
                EntidadeId = 9,
                Acao = "Atualizado",
                ValorAnterior = "Dexametasona 4mg",
                ValorNovo = "Dexametasona 4mg",
                IpOrigem = "192.168.1.11",
                OcorridoEm = DateTime.UtcNow.AddDays(-5)
            },
            new AuditoriaLog
            {
                IdUsuario = operador.IdUsuario,
                Entidade = "Pedido",
                EntidadeId = 7,
                Acao = "StatusAtualizado",
                ValorAnterior = "Pendente",
                ValorNovo = "Cancelado",
                IpOrigem = "192.168.1.12",
                OcorridoEm = DateTime.UtcNow.AddDays(-9)
            }
        );
        await db.SaveChangesAsync();
    }
}
