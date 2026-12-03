using Microsoft.AspNetCore.Mvc;
using JobsApi.Models;
using JobsApi.Repositories;

namespace JobsApi.Controllers;

[Route("api/jobs")]
[ApiController]
public class JobsController : ControllerBase
{
    private readonly JobRepository _jobRepository;

    public JobsController(JobRepository jobRepository)
    {
        _jobRepository = jobRepository;
    }

    [HttpGet]
    public IActionResult GetJobs()
    {
        var jobs = _jobRepository.GetAllJobs();
        return Ok(new { data = jobs });
    }

    // Nuevo endpoint POST
    [HttpPost]
    public IActionResult CreateJob([FromBody] Job newJob)
    {
        if (newJob == null)
        {
            return BadRequest("Los datos del empleo son inválidos.");
        }

        _jobRepository.AddJob(newJob);
        return Ok(new { message = "Empleo creado con éxito en la base de datos.", data = newJob });
    }
}