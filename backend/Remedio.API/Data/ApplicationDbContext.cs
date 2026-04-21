using Microsoft.EntityFrameworkCore;
using Remedio.API.Models;

namespace Remedio.API.Data;

/// <summary>
/// Contexto principal do banco de dados SQL Server.
/// Configurações de relacionamentos, constraints e índices seguem a modelagem oficial.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Perfil> Perfis { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Medicamento> Medicamentos { get; set; }
    public DbSet<Estoque> Estoques { get; set; }
    public DbSet<Movimentacao> Movimentacoes { get; set; }
    public DbSet<Alerta> Alertas { get; set; }
    public DbSet<Farmacia> Farmacias { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }
    public DbSet<NotaFiscal> NotasFiscais { get; set; }
    public DbSet<AuditoriaLog> AuditoriaLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── PERFIL ──────────────────────────────────────────────────────
        modelBuilder.Entity<Perfil>(e =>
        {
            e.HasKey(p => p.IdPerfil);
            e.Property(p => p.Nome).IsRequired().HasMaxLength(50);
        });

        // ── USUARIO ─────────────────────────────────────────────────────
        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(u => u.IdUsuario);
            e.Property(u => u.Nome).IsRequired().HasMaxLength(100);
            e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.SenhaHash).IsRequired().HasMaxLength(255);
            e.Property(u => u.Ativo).HasDefaultValue(true);

            e.HasOne(u => u.Perfil)
             .WithMany(p => p.Usuarios)
             .HasForeignKey(u => u.IdPerfil)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── CATEGORIA ────────────────────────────────────────────────────
        modelBuilder.Entity<Categoria>(e =>
        {
            e.HasKey(c => c.IdCategoria);
            e.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            e.HasIndex(c => c.Nome).IsUnique();
        });

        // ── MEDICAMENTO ──────────────────────────────────────────────────
        modelBuilder.Entity<Medicamento>(e =>
        {
            e.HasKey(m => m.IdMedicamento);
            e.Property(m => m.Nome).IsRequired().HasMaxLength(150);
            e.Property(m => m.Descricao).HasMaxLength(255);
            e.Property(m => m.Dosagem).HasMaxLength(50);
            e.Property(m => m.Fabricante).HasMaxLength(100);
            e.Property(m => m.Lote).IsRequired().HasMaxLength(50);
            e.Property(m => m.Validade).IsRequired();
            e.Property(m => m.PrecoUnitario).HasColumnType("decimal(18,2)");

            e.HasOne(m => m.Categoria)
             .WithMany(c => c.Medicamentos)
             .HasForeignKey(m => m.IdCategoria)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── ESTOQUE ──────────────────────────────────────────────────────
        modelBuilder.Entity<Estoque>(e =>
        {
            e.HasKey(es => es.IdEstoque);
            e.HasIndex(es => es.IdMedicamento).IsUnique();
            e.Property(es => es.Quantidade).IsRequired();
            e.Property(es => es.EstoqueMinimo).HasDefaultValue(0);
            e.Property(es => es.DataEntrada).HasDefaultValueSql("GETDATE()");

            e.HasCheckConstraint("CK_Estoque_Quantidade", "[Quantidade] >= 0");

            e.HasOne(es => es.Medicamento)
             .WithOne(m => m.Estoque)
             .HasForeignKey<Estoque>(es => es.IdMedicamento)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── MOVIMENTACAO ─────────────────────────────────────────────────
        modelBuilder.Entity<Movimentacao>(e =>
        {
            e.HasKey(mv => mv.IdMovimentacao);
            e.Property(mv => mv.Tipo).IsRequired()
             .HasConversion<string>()
             .HasMaxLength(20);
            e.Property(mv => mv.Quantidade).IsRequired();
            e.Property(mv => mv.Data).HasDefaultValueSql("GETDATE()");
            e.HasCheckConstraint("CK_Movimentacao_Quantidade", "[Quantidade] > 0");

            e.HasOne(mv => mv.Medicamento)
             .WithMany(m => m.Movimentacoes)
             .HasForeignKey(mv => mv.IdMedicamento)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(mv => mv.Usuario)
             .WithMany(u => u.Movimentacoes)
             .HasForeignKey(mv => mv.IdUsuario)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── ALERTA ───────────────────────────────────────────────────────
        modelBuilder.Entity<Alerta>(e =>
        {
            e.HasKey(a => a.IdAlerta);
            e.Property(a => a.Tipo).IsRequired().HasConversion<string>().HasMaxLength(30);
            e.Property(a => a.Mensagem).IsRequired().HasMaxLength(255);
            e.Property(a => a.Ativo).HasDefaultValue(true);

            e.HasOne(a => a.Medicamento)
             .WithMany(m => m.Alertas)
             .HasForeignKey(a => a.IdMedicamento)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── FARMACIA ─────────────────────────────────────────────────────
        modelBuilder.Entity<Farmacia>(e =>
        {
            e.HasKey(f => f.IdFarmacia);
            e.Property(f => f.RazaoSocial).IsRequired().HasMaxLength(150);
            e.Property(f => f.NomeFantasia).IsRequired().HasMaxLength(100);
            e.Property(f => f.Cnpj).IsRequired().HasMaxLength(18);
            e.HasIndex(f => f.Cnpj).IsUnique();
            e.Property(f => f.Email).IsRequired().HasMaxLength(150);
            e.Property(f => f.Telefone).HasMaxLength(20);
            e.Property(f => f.Endereco).HasMaxLength(255);
            e.Property(f => f.Cidade).HasMaxLength(100);
            e.Property(f => f.Estado).HasMaxLength(2);
            e.Property(f => f.Cep).HasMaxLength(9);
        });

        // ── PEDIDO ───────────────────────────────────────────────────────
        modelBuilder.Entity<Pedido>(e =>
        {
            e.HasKey(p => p.IdPedido);
            e.Property(p => p.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            e.Property(p => p.ValorTotal).HasColumnType("decimal(18,2)");
            e.Property(p => p.DescontoAplicado).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            e.Property(p => p.NumeroNfe).HasMaxLength(50);
            e.Property(p => p.Observacao).HasMaxLength(500);

            e.HasOne(p => p.Farmacia)
             .WithMany(f => f.Pedidos)
             .HasForeignKey(p => p.IdFarmacia)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Usuario)
             .WithMany()
             .HasForeignKey(p => p.IdUsuario)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── ITEM PEDIDO ──────────────────────────────────────────────────
        modelBuilder.Entity<ItemPedido>(e =>
        {
            e.HasKey(ip => ip.IdItemPedido);
            e.Property(ip => ip.PrecoUnitario).HasColumnType("decimal(18,2)");
            e.Ignore(ip => ip.Subtotal);

            e.HasOne(ip => ip.Pedido)
             .WithMany(p => p.Itens)
             .HasForeignKey(ip => ip.IdPedido)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(ip => ip.Medicamento)
             .WithMany(m => m.ItensPedido)
             .HasForeignKey(ip => ip.IdMedicamento)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── NOTA FISCAL ──────────────────────────────────────────────────
        modelBuilder.Entity<NotaFiscal>(e =>
        {
            e.HasKey(nf => nf.IdNotaFiscal);
            e.Property(nf => nf.Numero).IsRequired().HasMaxLength(50);
            e.Property(nf => nf.ChaveAcesso).IsRequired().HasMaxLength(100);
            e.Property(nf => nf.XmlConteudo).IsRequired().HasColumnType("nvarchar(max)");
            e.Property(nf => nf.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            e.Property(nf => nf.ValorTotal).HasColumnType("decimal(18,2)");

            e.HasOne(nf => nf.Pedido)
             .WithOne(p => p.NotaFiscal)
             .HasForeignKey<NotaFiscal>(nf => nf.IdPedido)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── AUDITORIA LOG (append-only) ──────────────────────────────────
        modelBuilder.Entity<AuditoriaLog>(e =>
        {
            e.HasKey(al => al.IdAuditoria);
            e.Property(al => al.Entidade).IsRequired().HasMaxLength(100);
            e.Property(al => al.Acao).IsRequired().HasMaxLength(50);
            e.Property(al => al.ValorAnterior).HasColumnType("nvarchar(max)");
            e.Property(al => al.ValorNovo).HasColumnType("nvarchar(max)");
            e.Property(al => al.IpOrigem).HasMaxLength(45);
            e.Property(al => al.OcorridoEm).HasDefaultValueSql("GETDATE()");

            e.HasOne(al => al.Usuario)
             .WithMany(u => u.AuditoriaLogs)
             .HasForeignKey(al => al.IdUsuario)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── SEED DATA ────────────────────────────────────────────────────
        modelBuilder.Entity<Perfil>().HasData(
            new Perfil { IdPerfil = 1, Nome = "ADMIN" },
            new Perfil { IdPerfil = 2, Nome = "GESTOR" },
            new Perfil { IdPerfil = 3, Nome = "OPERADOR" },
            new Perfil { IdPerfil = 4, Nome = "FARMACIA" }
        );

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { IdCategoria = 1, Nome = "Analgésico" },
            new Categoria { IdCategoria = 2, Nome = "Antibiótico" },
            new Categoria { IdCategoria = 3, Nome = "Anti-inflamatório" },
            new Categoria { IdCategoria = 4, Nome = "Antihipertensivo" },
            new Categoria { IdCategoria = 5, Nome = "Vitaminas e Suplementos" }
        );
    }
}
