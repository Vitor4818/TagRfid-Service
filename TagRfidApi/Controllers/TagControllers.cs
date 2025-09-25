using Microsoft.AspNetCore.Mvc;
using TagRfidBusiness;
using TagRfidModel.Entities;
using TagRfidModel.DTOs;
using TagRfidBusiness.Exceptions;

namespace TagRfidApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagController : ControllerBase
    {
        private readonly TagService _tagService;

        public TagController(TagService tagService)
        {
            _tagService = tagService;
        }

        // GET: api/tag?pageNumber=1&pageSize=10
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = _tagService.ListarTodas(pageNumber, pageSize);

            if (!result.Items.Any())
                return NoContent();

            var response = new
            {
                result.Items,
                result.TotalItems,
                result.PageNumber,
                result.PageSize,
                result.TotalPages,
                _links = new
                {
                    self = Url.Action(nameof(GetPaged), new { pageNumber, pageSize }),
                    next = pageNumber < result.TotalPages ? Url.Action(nameof(GetPaged), new { pageNumber = pageNumber + 1, pageSize }) : null,
                    prev = pageNumber > 1 ? Url.Action(nameof(GetPaged), new { pageNumber = pageNumber - 1, pageSize }) : null
                }
            };

            return Ok(response);
        }

        // GET: api/tag/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            try
            {
                var tag = _tagService.ObterPorId(id);

                var response = new
                {
                    tag.Id,
                    tag.FaixaFrequencia,
                    tag.Banda,
                    tag.Aplicacao,
                    tag.MotoId,
                    _links = new
                    {
                        self = Url.Action(nameof(GetById), new { id }),
                        update = Url.Action(nameof(Update), new { id }),
                        delete = Url.Action(nameof(Delete), new { id })
                    }
                };

                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        // POST: api/tag
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] Tag tag)
        {
            try
            {
                var created = _tagService.Cadastrar(tag);

                var response = new
                {
                    created.Id,
                    created.FaixaFrequencia,
                    created.Banda,
                    created.Aplicacao,
                    created.MotoId,
                    _links = new
                    {
                        self = Url.Action(nameof(GetById), new { id = created.Id }),
                        update = Url.Action(nameof(Update), new { id = created.Id }),
                        delete = Url.Action(nameof(Delete), new { id = created.Id })
                    }
                };

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, response);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { ex.Message, ex.Errors });
            }
            catch (BusinessException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { ex.Message });
            }
        }

        // PUT: api/tag/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] UpdateTagDto tagDto)
        {
            if (tagDto == null)
                return BadRequest("Dados do corpo não podem ser nulos.");

            try
            {
                _tagService.Atualizar(id, tagDto);

                var response = new
                {
                    id,
                    _links = new
                    {
                        self = Url.Action(nameof(GetById), new { id }),
                        delete = Url.Action(nameof(Delete), new { id })
                    }
                };

                return Ok(response);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { ex.Message, ex.Errors });
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { ex.Message });
            }
            catch (BusinessException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { ex.Message });
            }
        }

        // DELETE: api/tag/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            try
            {
                _tagService.Remover(id);

                var response = new
                {
                    message = $"Tag {id} removida com sucesso",
                    _links = new
                    {
                        create = Url.Action(nameof(Create)),
                        list = Url.Action(nameof(GetPaged))
                    }
                };

                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { ex.Message });
            }
            catch (BusinessException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { ex.Message });
            }
        }
    }
}
