using Microsoft.AspNetCore.Mvc;
using mirian.Api.Models.DTOs;
using mirian.Api.Services.Contracts;

namespace mirian.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatrixController : ControllerBase
    {
        private readonly ICdtos _cdtos;

        public MatrixController(ICdtos cdtos)
        {
            _cdtos = cdtos;
        }

        [HttpPost("countzero")]
        public ActionResult<Ejecis> CountZero([FromBody] Ejecis model)
        {
            if (model == null) return BadRequest();
            var count = _cdtos.GetCountZero(model.MatrizOrigin);
            model.ZeroCount = new System.Collections.Generic.List<int> { count };
            return Ok(model);
        }

        [HttpPost("checkmagic")]
        public ActionResult<Ejecis> CheckMagic([FromBody] Ejecis model)
        {
            if (model == null) return BadRequest();
            var isMagic = _cdtos.CheckMagic(model.MatrizOrigin);
            model.IsMagic = isMagic;
            if (isMagic)
            {
                var n = model.MatrizOrigin.GetLength(1);
                int sum = 0;
                for (int j = 0; j < n; j++) sum += model.MatrizOrigin[0, j];
                model.ConstMag = sum;
            }
            else model.ConstMag = null;
            return Ok(model);
        }

        [HttpPost("operation")]
        public ActionResult<int> Operation([FromBody] CdtosController.TwoMatricesDto payload)
        {
            if (payload?.Matrix1 == null || payload.Matrix2 == null) return BadRequest();
            var m1 = To2D(payload.Matrix1);
            var m2 = To2D(payload.Matrix2);
            var result = _cdtos.OperacionMatrix(m1, m2);
            return Ok(result);
        }

        [HttpPost("generic")]
        public ActionResult<Ejecis> Generic([FromBody] Ejecis model)
        {
            if (model == null) return BadRequest();
            model.GebericMatrix = _cdtos.GebericMatrix(model.MatrizOrigin);
            return Ok(model);
        }

        private static int[,] To2D(int[][] source)
        {
            if (source == null || source.Length == 0) return new int[0, 0];
            int rows = source.Length;
            int cols = source[0].Length;
            var dest = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                if (source[i].Length != cols) throw new System.ArgumentException("Filas con diferentes longitudes");
                for (int j = 0; j < cols; j++) dest[i, j] = source[i][j];
            }
            return dest;
        }
    }
}
