using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OptionDataAPI.Models;

namespace OptionDataAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OptionResultsController : ControllerBase
    {
        private readonly OptionResultsContext _context;

        public OptionResultsController(OptionResultsContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Апи для получения id опционов
        /// </summary>
        /// <returns>id опцонов</returns>
        /// <example>GET: api/optionresults</example
        [HttpGet]
        public async Task<ActionResult<string[]>> GetOptionsId()
        {
            try
            {
                string[] results = await _context.Results.Select(e => e.OptionId).Distinct().ToArrayAsync();
                return results;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return NotFound();
        }

        /// <summary>
        /// Апи для получения результатов расчета опциона по id и типу
        /// </summary>
        /// <param name="id">Id опциона</param>
        /// <param name="type">Тип опциона (Call или Put)</param>
        /// <returns></returns>
        // GET api/optionresults/{id}&{type}
        [HttpGet("{id}")]
        public async Task<ActionResult<List<Result>>> GetOption(string id, bool type)
        {
            try
            {

                List<Result> optionResults = await _context.Results.Where(c => c.OptionId == id && c.OptionType == type).ToListAsync();

                if (optionResults.Count == 0)
                {
                    return NotFound($"Результаты для OptionId '{id}' не найдены");
                }

                return optionResults;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return NotFound();


        }
    }
}