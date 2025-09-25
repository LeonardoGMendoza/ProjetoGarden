using Garden.Domain.Entities;
using Garden.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens; // ✅ Funcionará com v8.14.0
using System.IdentityModel.Tokens.Jwt; // ✅ Funcionará com v8.14.0
using System.Security.Claims;
using System.Text;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly GardenDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(GardenDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Email == request.Username);

            if (cliente == null)
                return Unauthorized(new { message = "Usuário não encontrado" });

            if (!cliente.VerificarSenha(request.Password))
                return Unauthorized(new { message = "Senha incorreta" });

            cliente.UltimoLogin = DateTime.UtcNow;
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(cliente);

            return Ok(new
            {
                token,
                user = new
                {
                    id = cliente.IdCliente,
                    name = cliente.NomeCompleto,
                    username = cliente.Email,
                    telefone = cliente.Telefone
                }
            });
        }
        catch (Exception ex)
        {
            // ✅ MELHOR: Log do erro completo
            Console.WriteLine($"Erro no login: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            return StatusCode(500, new { message = "Erro interno no servidor", error = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            if (await _context.Clientes.AnyAsync(c => c.Email == request.Email))
                return BadRequest(new { message = "Email já cadastrado" });

            var cliente = new Cliente(
                request.NomeCompleto,
                request.Email,
                request.Password,
                request.Telefone
            );

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(cliente);

            return Ok(new
            {
                token,
                user = new
                {
                    id = cliente.IdCliente,
                    name = cliente.NomeCompleto,
                    username = cliente.Email,
                    telefone = cliente.Telefone
                }
            });
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no registro: {ex.Message}");
            return StatusCode(500, new { message = "Erro ao criar conta", error = ex.Message });
        }
    }

    private string GenerateJwtToken(Cliente cliente)
    {
        // ✅ CORREÇÃO: Verifique se a configuração existe
        var jwtKey = _configuration["Jwt:Key"];
        var jwtExpiry = _configuration["Jwt:ExpiryInMinutes"];
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];

        if (string.IsNullOrEmpty(jwtKey))
            throw new ArgumentNullException("Jwt:Key não configurado no appsettings.json");
        if (string.IsNullOrEmpty(jwtExpiry))
            throw new ArgumentNullException("Jwt:ExpiryInMinutes não configurado");
        if (string.IsNullOrEmpty(jwtIssuer))
            throw new ArgumentNullException("Jwt:Issuer não configurado");
        if (string.IsNullOrEmpty(jwtAudience))
            throw new ArgumentNullException("Jwt:Audience não configurado");

        var key = Encoding.ASCII.GetBytes(jwtKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, cliente.IdCliente.ToString()),
                new Claim(ClaimTypes.Name, cliente.NomeCompleto),
                new Claim(ClaimTypes.Email, cliente.Email),
                new Claim("Telefone", cliente.Telefone)
            }),
            Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtExpiry)),
            Issuer = jwtIssuer,
            Audience = jwtAudience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string NomeCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}