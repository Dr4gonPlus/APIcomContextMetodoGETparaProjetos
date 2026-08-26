using Exo.WebApi.Models;
using Exo.WebApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Exo.WebApi.Controllers;

[ApiController]
[Route("api/projetos")]
public class ProjetosController : ControllerBase
{
	private readonly ProjetoRepository _repository;

	public ProjetosController(ProjetoRepository repository)
	{
		_repository = repository;
	}

	[HttpGet]
	public ActionResult<List<Projeto>> Get()
	{
		return Ok(_repository.Listar());
	}
}
