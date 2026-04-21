using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Remedio.API.DTOs;
using Remedio.API.Services.Interfaces;

namespace Remedio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseController : ControllerBase
{
    protected int GetUsuarioId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    protected string GetPerfil() =>
        User.FindFirstValue(ClaimTypes.Role) ?? "FARMACIA";

    protected string GetIp() =>
        HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}

// ── AUTH ──────────────────────────────────────────────────────────────────────
[AllowAnonymous]
public class AuthController : BaseController
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>Autentica um usuário e retorna o token JWT.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }

    /// <summary>Cadastra um novo usuário (somente ADMIN).</summary>
    [HttpPost("register")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Register([FromBody] RegisterUsuarioDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>Lista todos os usuários (somente ADMIN ou GESTOR).</summary>
    [HttpGet("usuarios")]
    [Authorize(Roles = "ADMIN,GESTOR")]
    public async Task<IActionResult> GetUsuarios()
    {
        var result = await _authService.GetUsuariosAsync();
        return Ok(result);
    }

    /// <summary>Desativa um usuário (somente ADMIN).</summary>
    [HttpDelete("usuarios/{id:int}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DesativarUsuario(int id)
    {
        await _authService.DesativarUsuarioAsync(id, GetUsuarioId());
        return NoContent();
    }
}

// ── MEDICAMENTOS ──────────────────────────────────────────────────────────────
[Authorize]
public class MedicamentosController : BaseController
{
    private readonly IMedicamentoService _service;
    public MedicamentosController(IMedicamentoService service) => _service = service;

    /// <summary>Lista todos os medicamentos ativos com estoque.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>Retorna um medicamento pelo ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));

    /// <summary>Cria um novo medicamento e seu estoque inicial (ADMIN/GESTOR/OPERADOR).</summary>
    [HttpPost]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> Create([FromBody] CreateMedicamentoDto dto)
    {
        var result = await _service.CreateAsync(dto, GetUsuarioId());
        return CreatedAtAction(nameof(GetById), new { id = result.IdMedicamento }, result);
    }

    /// <summary>Atualiza dados de um medicamento (ADMIN/GESTOR/OPERADOR).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicamentoDto dto)
        => Ok(await _service.UpdateAsync(id, dto, GetUsuarioId()));

    /// <summary>Desativa um medicamento (ADMIN/GESTOR).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,GESTOR")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id, GetUsuarioId());
        return NoContent();
    }

    /// <summary>Lista medicamentos próximos do vencimento ou vencidos.</summary>
    [HttpGet("alertas-vencimento")]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> AlertasVencimento()
        => Ok(await _service.GetAlertasVencimentoAsync());
}

// ── ESTOQUE ───────────────────────────────────────────────────────────────────
[Authorize]
public class EstoqueController : BaseController
{
    private readonly IEstoqueService _service;
    public EstoqueController(IEstoqueService service) => _service = service;

    /// <summary>Lista o estoque completo.</summary>
    [HttpGet]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>Retorna o estoque de um medicamento específico.</summary>
    [HttpGet("medicamento/{idMedicamento:int}")]
    public async Task<IActionResult> GetByMedicamento(int idMedicamento)
        => Ok(await _service.GetByMedicamentoAsync(idMedicamento));

    /// <summary>Ajusta manualmente o estoque (entrada/saída/ajuste).</summary>
    [HttpPost("ajuste")]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> Ajustar([FromBody] AjusteEstoqueDto dto)
        => Ok(await _service.AjustarEstoqueAsync(dto, GetUsuarioId()));

    /// <summary>Lista itens com estoque abaixo do mínimo configurado.</summary>
    [HttpGet("abaixo-minimo")]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> AbaixoDoMinimo()
        => Ok(await _service.GetAbaixoDoMinimoAsync());
}

// ── PEDIDOS ───────────────────────────────────────────────────────────────────
[Authorize]
public class PedidosController : BaseController
{
    private readonly IPedidoService _service;
    public PedidosController(IPedidoService service) => _service = service;

    /// <summary>Cria um novo pedido pelo portal de autoatendimento.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePedidoDto dto)
    {
        var result = await _service.CreateAsync(dto, GetUsuarioId());
        return CreatedAtAction(nameof(GetById), new { id = result.IdPedido }, result);
    }

    /// <summary>Retorna um pedido pelo ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id, GetUsuarioId(), GetPerfil()));

    /// <summary>Lista pedidos de uma farmácia (paginado).</summary>
    [HttpGet("farmacia/{idFarmacia:int}")]
    public async Task<IActionResult> GetByFarmacia(int idFarmacia, [FromQuery] int pagina = 1, [FromQuery] int tamanho = 20)
        => Ok(await _service.GetByFarmaciaAsync(idFarmacia, pagina, tamanho));

    /// <summary>Lista todos os pedidos — somente ADMIN/GESTOR/OPERADOR (paginado).</summary>
    [HttpGet]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> GetAll([FromQuery] int pagina = 1, [FromQuery] int tamanho = 20)
        => Ok(await _service.GetAllAsync(pagina, tamanho));

    /// <summary>Atualiza o status de um pedido (ADMIN/GESTOR/OPERADOR).</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> AtualizarStatus(int id, [FromBody] AtualizarStatusPedidoDto dto)
        => Ok(await _service.AtualizarStatusAsync(id, dto, GetUsuarioId()));

    /// <summary>Aplica desconto em um pedido — somente ADMIN/GESTOR.</summary>
    [HttpPatch("{id:int}/desconto")]
    [Authorize(Roles = "ADMIN,GESTOR")]
    public async Task<IActionResult> AplicarDesconto(int id, [FromBody] AplicarDescontoDto dto)
        => Ok(await _service.AplicarDescontoAsync(id, dto, GetUsuarioId()));

    /// <summary>Emite NF-e para um pedido expedido — somente ADMIN/GESTOR/OPERADOR.</summary>
    [HttpPost("{id:int}/nota-fiscal")]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> EmitirNfe(int id)
        => Ok(await _service.EmitirNotaFiscalAsync(id, GetUsuarioId()));
}

// ── ALERTAS ───────────────────────────────────────────────────────────────────
[Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
public class AlertasController : BaseController
{
    private readonly IAlertaService _service;
    public AlertasController(IAlertaService service) => _service = service;

    /// <summary>Lista todos os alertas ativos.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAtivos() => Ok(await _service.GetAtivosAsync());

    /// <summary>Marca um alerta como resolvido.</summary>
    [HttpPatch("{id:int}/resolver")]
    public async Task<IActionResult> Resolver(int id)
    {
        await _service.ResolverAlertaAsync(id, GetUsuarioId());
        return NoContent();
    }
}

// ── FARMACIAS ─────────────────────────────────────────────────────────────────
[Authorize]
public class FarmaciasController : BaseController
{
    private readonly IFarmaciaService _service;
    public FarmaciasController(IFarmaciaService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "ADMIN,GESTOR,OPERADOR")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,GESTOR")]
    public async Task<IActionResult> Create([FromBody] CreateFarmaciaDto dto)
    {
        var result = await _service.CreateAsync(dto, GetUsuarioId());
        return CreatedAtAction(nameof(GetById), new { id = result.IdFarmacia }, result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Desativar(int id)
    {
        await _service.DesativarAsync(id, GetUsuarioId());
        return NoContent();
    }
}

// ── AUDITORIA ─────────────────────────────────────────────────────────────────
[Authorize(Roles = "ADMIN,GESTOR")]
public class AuditoriaController : BaseController
{
    private readonly IAuditoriaService _service;
    public AuditoriaController(IAuditoriaService service) => _service = service;

    /// <summary>Lista logs de auditoria paginados.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pagina = 1, [FromQuery] int tamanho = 50)
        => Ok(await _service.GetAllAsync(pagina, tamanho));

    /// <summary>Histórico de auditoria de uma entidade específica.</summary>
    [HttpGet("{entidade}/{id:int}")]
    public async Task<IActionResult> GetByEntidade(string entidade, int id)
        => Ok(await _service.GetByEntidadeAsync(entidade, id));
}
