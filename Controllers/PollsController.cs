
using SurveyBasket.Services;

namespace SurveyBasket.Controllers
{
     
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController : ControllerBase
    {
        private readonly IPollService _pollService;

        public PollsController(IPollService pollService)
        {
            _pollService = pollService;
        }

        [HttpGet("")]
        public IEnumerable<Poll> GetAll()
        {
            var polls = _pollService.GetAll();
            return polls;
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var poll = _pollService.Get(id);

            return poll is null ? NotFound() : Ok(poll);
        }

        [HttpPost("")]
        public IActionResult Create([FromBody] Poll poll)
        {
            if (poll == null)
            {
                return BadRequest();
            }

            _pollService.Add(poll);

            return CreatedAtAction(nameof(Get), new { id = poll.Id }, poll);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Poll poll)
        {
            if (poll == null)
                return BadRequest();

            if (!_pollService.Update(id, poll))
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult Delete(int id)
        {
            var poll = _pollService.Get(id);
            if (poll == null)
                return NotFound();
            _pollService.Delete(id);
            return NoContent();
        }
    }
}
