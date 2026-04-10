namespace TodoNet.Api.Dtos;

public record ErrorResponse(string Error, List<string>? Details = null);
