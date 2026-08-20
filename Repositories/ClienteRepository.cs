// Repositories/ClienteRepository.cs

using BancoDigitalAPI.Data;
using BancoDigitalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigitalAPI.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> GetTodos(
        string? busca,
        int pagina,
        int tamanhoPagina,
        string? ordenarPor,
        string? direcao)
    {
        var query = _context.Clientes.AsQueryable();

        // Busca em vários campos
        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(c =>
                c.Nome.Contains(busca) ||
                c.Cidade.Contains(busca) ||
                c.Email.Contains(busca) ||
                c.Telefone.Contains(busca)
            );
        }

        // Define se a ordenação será decrescente
        bool descendente =
            direcao?.ToLower() == "desc";

        // Escolhe o campo usado para ordenar
        switch (ordenarPor?.ToLower())
        {
            case "nome":

                query = descendente
                    ? query.OrderByDescending(c => c.Nome)
                    : query.OrderBy(c => c.Nome);

                break;

            case "cidade":

                query = descendente
                    ? query.OrderByDescending(c => c.Cidade)
                    : query.OrderBy(c => c.Cidade);

                break;

            case "email":

                query = descendente
                    ? query.OrderByDescending(c => c.Email)
                    : query.OrderBy(c => c.Email);

                break;

            case "telefone":

                query = descendente
                    ? query.OrderByDescending(c => c.Telefone)
                    : query.OrderBy(c => c.Telefone);

                break;

            default:

                query = descendente
                    ? query.OrderByDescending(c => c.Id)
                    : query.OrderBy(c => c.Id);

                break;
        }

        // Paginação
        return await query
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();
    }

    public async Task<int> Contar(string? busca)
    {
        var query = _context.Clientes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(c =>
                c.Nome.Contains(busca) ||
                c.Cidade.Contains(busca) ||
                c.Email.Contains(busca) ||
                c.Telefone.Contains(busca)
            );
        }

        return await query.CountAsync();
    }

    public async Task<Cliente?> GetPorId(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task Adicionar(Cliente cliente)
    {
        _context.Clientes.Add(cliente);

        await _context.SaveChangesAsync();
    }

    public async Task Atualizar(Cliente cliente)
    {
        _context.Clientes.Update(cliente);

        await _context.SaveChangesAsync();
    }

    public async Task Excluir(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);

        await _context.SaveChangesAsync();
    }
}