using System.ComponentModel.DataAnnotations;

namespace PracticeTest1.DTOs;

public class CreateArtifactWithProjectDto
{
    [Required]
    public CreateArtifactDto Artifact { get; set; } = new();

    [Required]
    public CreateProjectDto Project { get; set; } = new();
}

public class CreateArtifactDto
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime OriginDate { get; set; }

    [Required]
    public int InstitutionId { get; set; }
}

public class CreateProjectDto
{
    [Required]
    [StringLength(200)]
    public string Objective { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}
