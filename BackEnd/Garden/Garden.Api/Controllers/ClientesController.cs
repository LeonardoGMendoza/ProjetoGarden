using MediatR;
using Microsoft.AspNetCore.Mvc;
using Garden.Application.Commands;
using Garden.Application.DTOs;
using Garden.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace Garden.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IClienteQueryService _query;

        public ClientesController(IMediator mediator, IClienteQueryService query)
        {
            _mediator = mediator;
            _query = query;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClienteDto dto)
        {
            var id = await _mediator.Send(new CreateClienteCommand
            {
                NomeCompleto = dto.NomeCompleto,
                Email = dto.Email,
                Senha = dto.Senha,
                Telefone = dto.Telefone
            });

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _query.GetClientesCompactAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _query.GetByIdAsync(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }
    }
}