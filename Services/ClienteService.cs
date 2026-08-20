using BancoDigitalAPI.DTOs;
using BancoDigitalAPI.Models;
using BancoDigitalAPI.Repositories;

namespace BancoDigitalAPI.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    // Injeta o Repository no Service
    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }


    // =====================================================
    // GET TODOS
    // Busca + paginação + ordenação
    // =====================================================

    public async Task<PaginacaoDTO<Cliente>> GetTodos(
        string? busca,
        int pagina,
        int tamanhoPagina,
        string? ordenarPor,
        string? direcao)
    {
        // Busca os clientes no Repository
        var clientes = await _repository.GetTodos(
            busca,
            pagina,
            tamanhoPagina,
            ordenarPor,
            direcao
        );


        // Conta quantos registros existem
        // considerando também o filtro de busca
        var totalRegistros =
            await _repository.Contar(busca);


        // Calcula o total de páginas
        var totalPaginas = (int)Math.Ceiling(
            totalRegistros / (double)tamanhoPagina
        );


        // Monta a resposta paginada
        return new PaginacaoDTO<Cliente>
        {
            Pagina = pagina,

            TamanhoPagina = tamanhoPagina,

            TotalRegistros = totalRegistros,

            TotalPaginas = totalPaginas,

            Dados = clientes
        };
    }


    // =====================================================
    // GET POR ID
    // =====================================================

    public async Task<Cliente?> GetPorId(int id)
    {
        return await _repository.GetPorId(id);
    }


    // =====================================================
    // CRIAR CLIENTE
    // =====================================================

    public async Task<Cliente> Criar(ClienteDTO dto)
    {
        // Converte o DTO em Cliente
        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Cidade = dto.Cidade,
            Email = dto.Email,
            Telefone = dto.Telefone
        };


        // Salva no banco
        await _repository.Adicionar(cliente);


        // Retorna o cliente criado
        return cliente;
    }


    // =====================================================
    // ATUALIZAR CLIENTE
    // =====================================================

    public async Task<Cliente?> Atualizar(
        int id,
        ClienteDTO dto)
    {
        // Procura o cliente no banco
        var cliente =
            await _repository.GetPorId(id);


        // Se não encontrou
        if (cliente == null)
        {
            return null;
        }


        // Atualiza os dados
        cliente.Nome = dto.Nome;

        cliente.Cidade = dto.Cidade;

        cliente.Email = dto.Email;

        cliente.Telefone = dto.Telefone;


        // Salva as alterações
        await _repository.Atualizar(cliente);


        // Retorna o cliente atualizado
        return cliente;
    }


    // =====================================================
    // EXCLUIR CLIENTE
    // =====================================================

    public async Task<bool> Excluir(int id)
    {
        // Procura o cliente
        var cliente =
            await _repository.GetPorId(id);


        // Cliente não existe
        if (cliente == null)
        {
            return false;
        }


        // Exclui
        await _repository.Excluir(cliente);


        return true;
    }
}