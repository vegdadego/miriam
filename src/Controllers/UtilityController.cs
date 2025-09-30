using Microsoft.AspNetCore.Mvc;
using mirian.Api.Models.DTOs;
using mirian.Api.Services.Contracts;

namespace mirian.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UtilityController : ControllerBase
    {
        private readonly ICdtos _cdtos;

        public UtilityController(ICdtos cdtos)
        {
            _cdtos = cdtos;
        }

        [HttpGet("random")]
        public ActionResult<Ejecis> Random()
        {
            var e = new Ejecis();
            e.RandomMatrixAverage = _cdtos.RandoMatrixProm();
            return Ok(e);
        }

        [HttpGet("bought")]
        public ActionResult<Ejecis> Bought()
        {
            var e = new Ejecis { BoughtTotal = _cdtos.AnalizyBought() };
            return Ok(e);
        }

        [HttpPost("grades")]
        public ActionResult<Ejecis> Grades([FromBody] Ejecis model)
        {
            if (model == null) return BadRequest();
            var avg = _cdtos.AnalizyGrades();
            model.GradesAverage = (int)System.Math.Round(avg);
            return Ok(model);
        }
    }
}
