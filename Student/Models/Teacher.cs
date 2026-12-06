using System.ComponentModel.DataAnnotations;

namespace Student.Models;

public class Teacher
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string EMail { get; set; } = string.Empty;

    [StringLength(500)]
    public string? UrlLattes { get; set; }

    public DateTime DataAdmissao { get; set; }
}
