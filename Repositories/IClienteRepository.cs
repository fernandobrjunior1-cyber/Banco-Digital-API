// Repositories/IClienteRepository.cs

using BancoDigitalAPI.Models;

namespace BancoDigitalAPI.Repositories;

public interface IClienteRepository
{
    Task<List<Cliente>> GetTodos(
        string? busca,
        int pagina,
        int tamanhoPagina,
        string? ordenarPor,
        string? direcao
    );

    Task<int> Contar(string? busca);

    Task<Cliente?> GetPorId(int id);

    Task Adicionar(Cliente cliente);

    Task Atualizar(Cliente cliente);

    Task Excluir(Cliente cliente);
}