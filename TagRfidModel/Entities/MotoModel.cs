namespace TagRfidModel.Entities;
using System.Text.Json.Serialization;

public class MotoModel
{
public required int id {get; set;}
public required string tipoMoto {get; set;}
public required string placa {get; set;}
public required string numChassi {get; set;}
public int? tagRfidId { get; set; }   // chave estrangeira
[JsonIgnore]
public Tag? tag { get; set; }         // propriedade de navegação

}