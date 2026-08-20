using Asp.Versioning;
using BancoDigitalAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoDigitalAPI.Controllers;

[ApiController]
[ApiVersion(2.0)]
[Route("api/v{version:apiVersion}/clientes")]
public class ClientesV2Controller : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesV2Controller(
        IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        string? busca = null,
        int pagina = 1,
        int tamanhoPagina = 10,
        string? ordenarPor = null,
        string? direcao = null)
    {
        var resultado = await _clienteService.GetTodos(
            busca,
            pagina,
            tamanhoPagina,
            ordenarPor,
            direcao
        );

        return Ok(new
        {
            versao = "2.0",
            resultado
        });
    }
}