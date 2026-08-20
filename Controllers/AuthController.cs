using BancoDigitalAPI.Data;
using BancoDigitalAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BancoDigitalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;

    public AuthController(
        IConfiguration configuration,
        AppDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        // Usuário temporário somente para estudo
        if (dto.Email != "admin@bancodigital.com" ||
            dto.Senha != "123456")
        {
            return Unauthorized(
                new
                {
                    mensagem = "Email ou senha inválidos."
                }
            );
        }

        // Procura o usuário no banco
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(
                u => u.Email == dto.Email
            );

        if (usuario == null)
        {
            return Unauthorized(
                new
                {
                    mensagem = "Usuário não encontrado no banco."
                }
            );
        }

        // Gera o Access Token
        var token = GerarToken(usuario.Email);

        // Gera o Refresh Token
        var refreshToken = GerarRefreshToken();

        // Salva o Refresh Token no usuário
        usuario.RefreshToken = refreshToken;

        usuario.RefreshTokenExpiracao =
            DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            token,
            refreshToken
        });
    }

    [HttpPost("refresh")]
public async Task<IActionResult> Refresh(
    RefreshTokenDTO dto)
{
    var usuario = await _context.Usuarios
        .FirstOrDefaultAsync(
            u => u.RefreshToken == dto.RefreshToken
        );

    if (usuario == null)
    {
        return Unauthorized(
            new
            {
                mensagem = "Refresh Token inválido."
            }
        );
    }

    if (usuario.RefreshTokenExpiracao < DateTime.UtcNow)
    {
        return Unauthorized(
            new
            {
                mensagem = "Refresh Token expirado."
            }
        );
    }

    // Gera novo Access Token
    var novoAccessToken =
        GerarToken(usuario.Email);

    // Gera novo Refresh Token
    var novoRefreshToken =
        GerarRefreshToken();

    // Substitui o Refresh Token antigo
    usuario.RefreshToken =
        novoRefreshToken;

    // Renova a validade
    usuario.RefreshTokenExpiracao =
        DateTime.UtcNow.AddDays(7);

    // Salva no banco
    await _context.SaveChangesAsync();

    return Ok(new
    {
        accessToken = novoAccessToken,
        refreshToken = novoRefreshToken
    });
}

    private string GerarToken(string email)
    {
        var claims = new[]
        {
            new Claim(
                ClaimTypes.Email,
                email
            ),

            new Claim(
                ClaimTypes.Name,
                "Administrador"
            )
        };

        var chave =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

        var credenciais =
            new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
            );

        var expiracao =
            DateTime.UtcNow.AddMinutes(
                int.Parse(
                    _configuration[
                        "Jwt:ExpiresMinutes"
                    ]!
                )
            );

        var token =
            new JwtSecurityToken(
                issuer:
                    _configuration["Jwt:Issuer"],

                audience:
                    _configuration["Jwt:Audience"],

                claims: claims,

                expires: expiracao,

                signingCredentials:
                    credenciais
            );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }

    private string GerarRefreshToken()
    {
        var bytes =
            RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(bytes);
    }

    [HttpPost("logout")]
public async Task<IActionResult> Logout(
    RefreshTokenDTO dto)
{
    var usuario = await _context.Usuarios
        .FirstOrDefaultAsync(
            u => u.RefreshToken == dto.RefreshToken
        );

    if (usuario == null)
    {
        return Unauthorized(
            new
            {
                mensagem = "Refresh Token inválido."
            }
        );
    }

    usuario.RefreshToken = null;
    usuario.RefreshTokenExpiracao = null;

    await _context.SaveChangesAsync();

    return Ok(
        new
        {
            mensagem = "Logout realizado com sucesso."
        }
    );
}
}