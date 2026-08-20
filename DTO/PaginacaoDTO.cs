namespace BancoDigitalAPI.DTOs;

public class PaginacaoDTO<T>
{
    public int Pagina { get; set; }

    public int TamanhoPagina { get; set; }

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public List<T> Dados { get; set; } = [];
}