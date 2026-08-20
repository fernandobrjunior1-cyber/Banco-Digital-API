using BancoDigitalAPI.DTOs;
using BancoDigitalAPI.Models;

namespace BancoDigitalAPI.Services;

public interface IClienteService
{
    // GET TODOS
    // Busca + paginação + ordenação
    Task<PaginacaoDTO<Cliente>> GetTodos(
        string? busca,
        int pagina,
        int tamanhoPagina,
        string? ordenarPor,
        string? direcao
    );


    // GET POR ID
    Task<Cliente?> GetPorId(int id);


    // CRIAR CLIENTE
    Task<Cliente> Criar(ClienteDTO dto);


    // ATUALIZAR CLIENTE
    Task<Cliente?> Atualizar(
        int id,
        ClienteDTO dto
    );


    // EXCLUIR CLIENTE
    Task<bool> Excluir(int id);
}