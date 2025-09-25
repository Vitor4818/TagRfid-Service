using Microsoft.EntityFrameworkCore;
using TagRfidBusiness.Exceptions;
using TagRfidData;
using TagRfidModel.Entities; // ValidationException, BusinessException, NotFoundException

namespace TagRfidBusiness
{
    public class MotoService
    {
        private readonly TagData _context;

        public MotoService(TagData context)
        {
            _context = context;
        }

        // Método paginado
        public async Task<MotoModel> CadastrarMotoAsync(MotoModel moto)
        {
            var errors = new Dictionary<string, string[]>();
            if (string.IsNullOrWhiteSpace(moto.tipoMoto))
                errors.Add("TipoMoto", new[] { "O campo TipoMoto é obrigatório." });
            if (string.IsNullOrWhiteSpace(moto.placa))
                errors.Add("Placa", new[] { "O campo Placa é obrigatório." });
            if (string.IsNullOrWhiteSpace(moto.numChassi))
                errors.Add("NumChassi", new[] { "O campo NumChassi é obrigatório." });

            if (errors.Count > 0)
                throw new ValidationException("Erro de validação", errors);

            try
            {
                await _context.Motos.AddAsync(moto);
                await _context.SaveChangesAsync();
                return moto;
            }
            catch (DbUpdateException ex)
            {
                throw new BusinessException("Erro ao salvar moto no banco de dados: " + ex.Message);
            }
        }
    public async Task<MotoModel?> BuscarPorIdAsync(int id)
    {
        return await _context.Motos.FindAsync(id);
        // ou, se preferir garantir a consulta completa:
        // return await _context.Motos.FirstOrDefaultAsync(m => m.id == id);
    }


public async Task<bool> AtualizarAsync(int id, UpdateMoto motoDto)
{
    var existente = await _context.Motos.FindAsync(id);
    if (existente == null)
        throw new NotFoundException($"Moto com ID {id} não encontrada.");

    // Validações
    var errors = new Dictionary<string, string[]>();
    if (motoDto.TipoMoto != null && string.IsNullOrWhiteSpace(motoDto.TipoMoto))
        errors.Add("TipoMoto", new[] { "O campo TipoMoto não pode ser vazio." });

    if (motoDto.Placa != null && string.IsNullOrWhiteSpace(motoDto.Placa))
        errors.Add("Placa", new[] { "O campo Placa não pode ser vazio." });

    if (motoDto.NumChassi != null && string.IsNullOrWhiteSpace(motoDto.NumChassi))
        errors.Add("NumChassi", new[] { "O campo NumChassi não pode ser vazio." });

    if (errors.Count > 0)
        throw new ValidationException("Erro de validação", errors);

    try
    {
        // Atualiza apenas os campos enviados
        if (motoDto.TipoMoto != null) existente.tipoMoto = motoDto.TipoMoto;
        if (motoDto.Placa != null) existente.placa = motoDto.Placa;
        if (motoDto.NumChassi != null) existente.numChassi = motoDto.NumChassi;
        if (motoDto.Tag.HasValue) existente.tagRfidId = motoDto.Tag.Value;

        _context.Motos.Update(existente);
        await _context.SaveChangesAsync();
        return true;
    }
    catch (DbUpdateException ex)
    {
        throw new BusinessException("Erro ao atualizar moto: " + ex.Message);
    }
}

    }
}
