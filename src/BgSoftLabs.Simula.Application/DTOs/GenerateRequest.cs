using System.ComponentModel.DataAnnotations;

namespace BgSoftLabs.Simula.Application.DTOs;

public class GenerateRequest
{
    [Range(1, 10000, ErrorMessage = "generateRecords must be between 1 and 10000.")]
    public int GenerateRecords { get; set; } = 1;

    /// <summary>
    /// Supported values: en-us, pt-br, es-es. Defaults to en-us.
    /// </summary>
    public string Locale { get; set; } = "en-us";
}
