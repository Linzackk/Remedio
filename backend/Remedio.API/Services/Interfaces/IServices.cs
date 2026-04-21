using Remedio.API.DTOs;
using Remedio.API.Models;

namespace Remedio.API.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    Task<UsuarioResponseDto> RegisterAsync(RegisterUsuarioDto dto);
    Task<IEnumerable<UsuarioResponseDto>> GetUsuariosAsync();
    Task DesativarUsuarioAsync(int idUsuario, int idRequisitante);
}

public interface IMedicamentoService
{
    Task<IEnumerable<MedicamentoResponseDto>> GetAllAsync();
    Task<MedicamentoResponseDto> GetByIdAsync(int id);
    Task<MedicamentoResponseDto> CreateAsync(CreateMedicamentoDto dto, int idUsuario);
    Task<MedicamentoResponseDto> UpdateAsync(int id, UpdateMedicamentoDto dto, int idUsuario);
    Task DeleteAsync(int id, int idUsuario);
    Task<IEnumerable<AlertaResponseDto>> GetAlertasVencimentoAsync();
}

public interface IEstoqueService
{
    Task<IEnumerable<EstoqueResponseDto>> GetAllAsync();
    Task<EstoqueResponseDto> GetByMedicamentoAsync(int idMedicamento);
    Task<EstoqueResponseDto> AjustarEstoqueAsync(AjusteEstoqueDto dto, int idUsuario);
    Task<IEnumerable<EstoqueResponseDto>> GetAbaixoDoMinimoAsync();
    Task VerificarEGerarAlertasAsync();
}

public interface IPedidoService
{
    Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto, int idUsuario);
    Task<PedidoResponseDto> GetByIdAsync(int id, int idUsuario, string perfil);
    Task<PagedResultDto<PedidoResponseDto>> GetByFarmaciaAsync(int idFarmacia, int pagina, int tamanho);
    Task<PagedResultDto<PedidoResponseDto>> GetAllAsync(int pagina, int tamanho);
    Task<PedidoResponseDto> AtualizarStatusAsync(int id, AtualizarStatusPedidoDto dto, int idUsuario);
    Task<PedidoResponseDto> AplicarDescontoAsync(int id, AplicarDescontoDto dto, int idUsuario);
    Task<NotaFiscalResponseDto> EmitirNotaFiscalAsync(int idPedido, int idUsuario);
}

public interface IAlertaService
{
    Task<IEnumerable<AlertaResponseDto>> GetAtivosAsync();
    Task ResolverAlertaAsync(int idAlerta, int idUsuario);
}

public interface INfeService
{
    Task<NotaFiscal> EmitirAsync(Pedido pedido);
}

public interface IAuditoriaService
{
    Task RegistrarAsync(int idUsuario, string entidade, int entidadeId,
        string acao, string? valorAnterior, string? valorNovo, string ipOrigem);
    Task<IEnumerable<AuditoriaResponseDto>> GetByEntidadeAsync(string entidade, int entidadeId);
    Task<PagedResultDto<AuditoriaResponseDto>> GetAllAsync(int pagina, int tamanho);
}

public interface IFarmaciaService
{
    Task<IEnumerable<FarmaciaResponseDto>> GetAllAsync();
    Task<FarmaciaResponseDto> GetByIdAsync(int id);
    Task<FarmaciaResponseDto> CreateAsync(CreateFarmaciaDto dto, int idUsuario);
    Task DesativarAsync(int id, int idUsuario);
}
