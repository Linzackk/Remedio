using Microsoft.EntityFrameworkCore;
using Remedio.API.Data;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;

namespace Remedio.API.Repositories;

// ── MEDICAMENTO ───────────────────────────────────────────────────────────────
public class MedicamentoRepository : Repository<Medicamento>, IMedicamentoRepository
{
    public MedicamentoRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Medicamento>> GetAllComEstoqueAsync() =>
        await _dbSet
            .Include(m => m.Categoria)
            .Include(m => m.Estoque)
            .Where(m => m.Ativo)
            .OrderBy(m => m.Nome)
            .ToListAsync();

    public async Task<Medicamento?> GetByIdComEstoqueAsync(int id) =>
        await _dbSet
            .Include(m => m.Categoria)
            .Include(m => m.Estoque)
            .FirstOrDefaultAsync(m => m.IdMedicamento == id);

    public async Task<IEnumerable<Medicamento>> GetVencidosOuProximosAsync(int diasAntecedencia = 30)
    {
        var limite = DateTime.UtcNow.AddDays(diasAntecedencia);
        return await _dbSet
            .Include(m => m.Estoque)
            .Where(m => m.Ativo && m.Validade <= limite)
            .OrderBy(m => m.Validade)
            .ToListAsync();
    }
}

// ── ESTOQUE ───────────────────────────────────────────────────────────────────
public class EstoqueRepository : Repository<Estoque>, IEstoqueRepository
{
    public EstoqueRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Estoque?> GetByMedicamentoIdAsync(int idMedicamento) =>
        await _dbSet
            .Include(e => e.Medicamento)
            .FirstOrDefaultAsync(e => e.IdMedicamento == idMedicamento);

    public async Task<IEnumerable<Estoque>> GetAbaixoDoMinimoAsync() =>
        await _dbSet
            .Include(e => e.Medicamento)
            .Where(e => e.Quantidade <= e.EstoqueMinimo)
            .ToListAsync();

    public async Task AtualizarQuantidadeAsync(int idMedicamento, int delta)
    {
        var estoque = await _dbSet.FirstOrDefaultAsync(e => e.IdMedicamento == idMedicamento)
            ?? throw new InvalidOperationException($"Estoque do medicamento {idMedicamento} não encontrado.");

        estoque.Quantidade += delta;
        estoque.AtualizadoEm = DateTime.UtcNow;

        if (estoque.Quantidade < 0)
            throw new InvalidOperationException("Operação resultaria em estoque negativo.");
    }
}

// ── PEDIDO ────────────────────────────────────────────────────────────────────
public class PedidoRepository : Repository<Pedido>, IPedidoRepository
{
    public PedidoRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Pedido?> GetByIdComItensAsync(int id) =>
        await _dbSet
            .Include(p => p.Farmacia)
            .Include(p => p.Itens).ThenInclude(i => i.Medicamento)
            .Include(p => p.NotaFiscal)
            .FirstOrDefaultAsync(p => p.IdPedido == id);

    public async Task<IEnumerable<Pedido>> GetByFarmaciaAsync(int idFarmacia, int pagina, int tamanho) =>
        await _dbSet
            .Include(p => p.Itens)
            .Where(p => p.IdFarmacia == idFarmacia)
            .OrderByDescending(p => p.CriadoEm)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync();

    public async Task<int> CountByFarmaciaAsync(int idFarmacia) =>
        await _dbSet.CountAsync(p => p.IdFarmacia == idFarmacia);

    public async Task<IEnumerable<Pedido>> GetAllPagedAsync(int pagina, int tamanho) =>
        await _dbSet
            .Include(p => p.Farmacia)
            .Include(p => p.Itens)
            .OrderByDescending(p => p.CriadoEm)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync();

    public async Task<int> CountAllAsync() => await _dbSet.CountAsync();
}

// ── ALERTA ────────────────────────────────────────────────────────────────────
public class AlertaRepository : Repository<Alerta>, IAlertaRepository
{
    public AlertaRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Alerta>> GetAtivosAsync() =>
        await _dbSet
            .Include(a => a.Medicamento)
            .Where(a => a.Ativo)
            .OrderByDescending(a => a.CriadoEm)
            .ToListAsync();

    public async Task DesativarAlertaAsync(int idAlerta)
    {
        var alerta = await _dbSet.FindAsync(idAlerta);
        if (alerta is not null)
        {
            alerta.Ativo = false;
            alerta.ResolvidoEm = DateTime.UtcNow;
        }
    }

    public async Task<IEnumerable<Alerta>> GetByMedicamentoAsync(int idMedicamento) =>
        await _dbSet
            .Where(a => a.IdMedicamento == idMedicamento)
            .OrderByDescending(a => a.CriadoEm)
            .ToListAsync();
}

// ── AUDITORIA ─────────────────────────────────────────────────────────────────
public class AuditoriaRepository : IAuditoriaRepository
{
    private readonly ApplicationDbContext _context;

    public AuditoriaRepository(ApplicationDbContext context) => _context = context;

    public async Task RegistrarAsync(AuditoriaLog log)
    {
        await _context.AuditoriaLogs.AddAsync(log);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<AuditoriaLog>> GetByEntidadeAsync(string entidade, int entidadeId) =>
        await _context.AuditoriaLogs
            .Include(a => a.Usuario)
            .Where(a => a.Entidade == entidade && a.EntidadeId == entidadeId)
            .OrderByDescending(a => a.OcorridoEm)
            .ToListAsync();

    public async Task<IEnumerable<AuditoriaLog>> GetByUsuarioAsync(int idUsuario, int pagina, int tamanho) =>
        await _context.AuditoriaLogs
            .Include(a => a.Usuario)
            .Where(a => a.IdUsuario == idUsuario)
            .OrderByDescending(a => a.OcorridoEm)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync();

    public async Task<IEnumerable<AuditoriaLog>> GetAllPagedAsync(int pagina, int tamanho) =>
        await _context.AuditoriaLogs
            .Include(a => a.Usuario)
            .OrderByDescending(a => a.OcorridoEm)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync();
}

// ── FARMACIA ──────────────────────────────────────────────────────────────────
public class FarmaciaRepository : Repository<Farmacia>, IFarmaciaRepository
{
    public FarmaciaRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Farmacia?> GetByCnpjAsync(string cnpj) =>
        await _dbSet.FirstOrDefaultAsync(f => f.Cnpj == cnpj);
}

// ── USUARIO ───────────────────────────────────────────────────────────────────
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Usuario?> GetByEmailAsync(string email) =>
        await _dbSet
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> EmailExisteAsync(string email) =>
        await _dbSet.AnyAsync(u => u.Email == email);
}
