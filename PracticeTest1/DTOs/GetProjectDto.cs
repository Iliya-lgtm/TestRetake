using System;
using System.Collections.Generic;

namespace PracticeTest1.DTOs;

public class GetProjectDto
{
    public int ProjectId { get; set; }
    public string Objective { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ArtifactInfoDto Artifact { get; set; } = new();
    public List<StaffAssignmentDto> StaffAssignments { get; set; } = [];
}

public class ArtifactInfoDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime OriginDate { get; set; }
    public InstitutionInfoDto Institution { get; set; } = new();
}

public class InstitutionInfoDto
{
    public int InstitutionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
}

public class StaffAssignmentDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string Role { get; set; } = string.Empty;
}