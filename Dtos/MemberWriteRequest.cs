using System.ComponentModel.DataAnnotations;

namespace ChoirManagementSystem.Dtos;

public class MemberWriteRequest
{
    [Required, StringLength(20)]
    public string NIM { get; set; } = "";

    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Required, StringLength(20)]
    public string VoiceType { get; set; } = "";

    public bool IsActive { get; set; } = true;
}