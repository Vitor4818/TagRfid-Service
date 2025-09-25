using Microsoft.EntityFrameworkCore;
using TagRfidData;
using TagRfidModel.Entities;
using TagRfidModel.DTOs;
using TagRfidBusiness.Exceptions;
using TagModel.DTOs;

namespace TagRfidBusiness
{
    public class TagService
    {
        private readonly TagData _context;

        public TagService(TagData context)
        {
            _context = context;
        }

        // GET paginado
        public PagedResult<Tag> ListarTodas(int pageNumber, int pageSize)
        {
            var query = _context.Tags.Include(t => t.Moto).AsQueryable();

            var totalItems = query.Count();

            var items = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Tag>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        // GET por ID
        public Tag ObterPorId(int id)
        {
            var tag = _context.Tags
                              .Include(t => t.Moto)
                              .FirstOrDefault(t => t.Id == id);

            if (tag == null)
                throw new NotFoundException($"Tag com ID {id} não encontrada.");

            return tag;
        }

        // CREATE
        public Tag Cadastrar(Tag tag)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(tag.FaixaFrequencia))
                errors.Add("FaixaFrequencia", new[] { "O campo FaixaFrequencia é obrigatório." });
            if (string.IsNullOrWhiteSpace(tag.Banda))
                errors.Add("Banda", new[] { "O campo Banda é obrigatório." });
            if (string.IsNullOrWhiteSpace(tag.Aplicacao))
                errors.Add("Aplicacao", new[] { "O campo Aplicacao é obrigatório." });
            if (tag.MotoId <= 0)
                errors.Add("MotoId", new[] { "É necessário informar uma moto válida." });

            if (errors.Count > 0)
                throw new ValidationException("Erro de validação", errors);

            try
            {
                _context.Tags.Add(tag);
                _context.SaveChanges();
                return tag;
            }
            catch (DbUpdateException ex)
            {
                throw new BusinessException("Erro ao salvar tag no banco de dados: " + ex.Message);
            }
        }

        // UPDATE parcial
        public bool Atualizar(int id, UpdateTagDto tagDto)
        {
            var existente = _context.Tags.Find(id);
            if (existente == null)
                throw new NotFoundException($"Tag com ID {id} não encontrada.");

            // Atualiza apenas os campos que foram enviados
            if (!string.IsNullOrWhiteSpace(tagDto.FaixaFrequencia))
                existente.FaixaFrequencia = tagDto.FaixaFrequencia;

            if (!string.IsNullOrWhiteSpace(tagDto.Banda))
                existente.Banda = tagDto.Banda;

            if (!string.IsNullOrWhiteSpace(tagDto.Aplicacao))
                existente.Aplicacao = tagDto.Aplicacao;

            if (tagDto.MotoId.HasValue && tagDto.MotoId.Value > 0)
                existente.MotoId = tagDto.MotoId.Value;

            try
            {
                _context.Tags.Update(existente);
                _context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                throw new BusinessException("Erro ao atualizar tag: " + ex.Message);
            }
        }

        // DELETE
        public bool Remover(int id)
        {
            var tag = _context.Tags.Find(id);
            if (tag == null)
                throw new NotFoundException($"Tag com ID {id} não encontrada.");

            try
            {
                _context.Tags.Remove(tag);
                _context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                throw new BusinessException("Erro ao remover tag: " + ex.Message);
            }
        }
    }
}
