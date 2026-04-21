using Remedio.API.Models;

namespace Remedio.API.Repositories.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<int> SaveChangesAsync();
}

public interface IMedicamentoRepository : IRepository<Medicamento>
{
    Task<IEnumerable<Medicamento>> GetAllComEstoqueAsync();
    Task<IEnumerable<Medicamento>> GetVencidosOuProximosAsync(int diasAntecedencia = 30);
    Task<Medicamento?> GetByIdComEstoqueAsync(int id);
}

public interface IEstoqueRepository : IRepository<Estoque>
{
    Task<Estoque?> GetByMedicamentoIdAsync(int idMedicamento);
    Task<IEnumerable<Estoque>> GetAbaixoDoMinimoAsync();
    Task AtualizarQuantidadeAsync(int idMedicamento, int delta);
}

public interface IPedidoRepository : IRepository<Pedido>
{
    Task<Pedido?> GetByIdComItensAsync(int id);
    Task<IEnumerable<Pedido>> GetByFarmaciaAsync(int idFarmacia, int pagina, int tamanho);
    Task<int> CountByFarmaciaAsync(int idFarmacia);
    Task<IEnumerable<Pedido>> GetAllPagedAsync(int pagina, int tamanho);
    Task<int> CountAllAsync();
}

public interface IAlertaRepository : IRepository<Alerta>
{
    Task<IEnumerable<Alerta>> GetAtivosAsync();
    Task DesativarAlertaAsync(int idAlerta);
    Task<IEnumerable<Alerta>> GetByMedicamentoAsync(int idMedicamento);
}

public interface IAuditoriaRepository
{
    Task RegistrarAsync(AuditoriaLog log);
    Task<IEnumerable<AuditoriaLog>> GetByEntidadeAsync(string entidade, int entidadeId);
    Task<IEnumerable<AuditoriaLog>> GetByUsuarioAsync(int idUsuario, int pagina, int tamanho);
    Task<IEnumerable<AuditoriaLog>> GetAllPagedAsync(int pagina, int tamanho);
}

public interface IFarmaciaRepository : IRepository<Farmacia>
{
    Task<Farmacia?> GetByCnpjAsync(string cnpj);
}

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<bool> EmailExisteAsync(string email);
}
