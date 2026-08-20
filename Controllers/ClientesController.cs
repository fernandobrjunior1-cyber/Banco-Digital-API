using BancoDigitalAPI.DTOs;
using BancoDigitalAPI.Models;
using BancoDigitalAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;

namespace BancoDigitalAPI.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    // Injeta o ClienteService no Controller
    public ClientesController(IClienteService service)
    {
        _service = service;
    }


    // =====================================================
    // GET TODOS
    // Busca + paginação + ordenação
    //
    // Exemplo:
    // GET /api/clientes
    //
    // GET /api/clientes?busca=Belo
    //
    // GET /api/clientes?busca=Belo
    //     &pagina=1
    //     &tamanhoPagina=10
    //     &ordenarPor=nome
    //     &direcao=asc
    // =====================================================

    [HttpGet]
    [ProducesResponseType(
        typeof(PaginacaoDTO<Cliente>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginacaoDTO<Cliente>>> GetTodos(
        string? busca = null,
        int pagina = 1,
        int tamanhoPagina = 10,
        string? ordenarPor = "id",
        string? direcao = "asc")
    {
        // Página não pode ser menor que 1
        if (pagina < 1)
        {
            return BadRequest(
                "A página deve ser maior que zero."
            );
        }


        // Permitimos entre 1 e 100 registros por página
        if (tamanhoPagina < 1 || tamanhoPagina > 100)
        {
            return BadRequest(
                "O tamanho da página deve estar entre 1 e 100."
            );
        }


        // Converte ASC, Asc, DESC etc. para minúsculas
        direcao = direcao?.ToLower();


        // Só aceitamos asc ou desc
        if (direcao != "asc" && direcao != "desc")
        {
            return BadRequest(
                "A direção deve ser 'asc' ou 'desc'."
            );
        }


        // Envia os parâmetros para o Service
        var resultado = await _service.GetTodos(
            busca,
            pagina,
            tamanhoPagina,
            ordenarPor,
            direcao
        );


        return Ok(resultado);
    }


    // =====================================================
    // GET POR ID
    //
    // GET /api/clientes/2
    // =====================================================

    [HttpGet("{id}")]
    [ProducesResponseType(
        typeof(Cliente),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Cliente>> Get(int id)
    {
        var cliente = await _service.GetPorId(id);


        if (cliente == null)
        {
            return NotFound(
                $"Cliente com ID {id} não encontrado."
            );
        }


        return Ok(cliente);
    }


    // =====================================================
    // POST
    //
    // POST /api/clientes
    // =====================================================

    [HttpPost]
    [ProducesResponseType(
        typeof(Cliente),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Cliente>> Post(
        ClienteDTO dto)
    {
        var cliente = await _service.Criar(dto);


        return CreatedAtAction(
            nameof(Get),
            new { id = cliente.Id },
            cliente
        );
    }


    // =====================================================
    // PUT
    //
    // PUT /api/clientes/2
    // =====================================================

    [HttpPut("{id}")]
    [ProducesResponseType(
        typeof(Cliente),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Cliente>> Put(
        int id,
        ClienteDTO dto)
    {
        var cliente = await _service.Atualizar(
            id,
            dto
        );


        if (cliente == null)
        {
            return NotFound(
                $"Cliente com ID {id} não encontrado."
            );
        }


        return Ok(cliente);
    }


    // =====================================================
    // DELETE
    //
    // DELETE /api/clientes/2
    // =====================================================

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var excluido = await _service.Excluir(id);


        if (!excluido)
        {
            return NotFound(
                $"Cliente com ID {id} não encontrado."
            );
        }


        return NoContent();
    }
}