using Microsoft.Data.SqlClient;
using PracticeTest1.DTOs;
using PracticeTest1.Exceptions;

namespace PracticeTest1.Services;

public class DbService : IDbService
{
    private readonly string _connectionString;

    public DbService(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
    }

    public async Task<GetProjectDto> GetProjectByIdAsync(int id)
    {
        var query = """
                    SELECT p.ProjectId, p.Objective, p.StartDate, p.EndDate,
                           a.ArtifactId, a.Name AS ArtifactName, a.OriginDate,
                           i.InstitutionId, i.Name AS InstitutionName, i.FoundedYear,
                           s.FirstName, s.LastName, s.HireDate, sa.Role
                    FROM Preservation_Project p
                    INNER JOIN Artifact a ON a.ArtifactId = p.ArtifactId
                    INNER JOIN Institution i ON i.InstitutionId = a.InstitutionId
                    LEFT JOIN Staff_Assignment sa ON sa.ProjectId = p.ProjectId
                    LEFT JOIN Staff s ON s.StaffId = sa.StaffId
                    WHERE p.ProjectId = @Id;
                    """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = query;
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        GetProjectDto? project = null;

        var ordProjectId        = reader.GetOrdinal("ProjectId");
        var ordObjective        = reader.GetOrdinal("Objective");
        var ordStartDate        = reader.GetOrdinal("StartDate");
        var ordEndDate          = reader.GetOrdinal("EndDate");
        var ordArtifactName     = reader.GetOrdinal("ArtifactName");
        var ordOriginDate       = reader.GetOrdinal("OriginDate");
        var ordInstitutionId    = reader.GetOrdinal("InstitutionId");
        var ordInstitutionName  = reader.GetOrdinal("InstitutionName");
        var ordFoundedYear      = reader.GetOrdinal("FoundedYear");
        var ordFirstName        = reader.GetOrdinal("FirstName");
        var ordLastName         = reader.GetOrdinal("LastName");
        var ordHireDate         = reader.GetOrdinal("HireDate");
        var ordRole             = reader.GetOrdinal("Role");

        while (await reader.ReadAsync())
        {
            if (project is null)
            {
                project = new GetProjectDto
                {
                    ProjectId = reader.GetInt32(ordProjectId),
                    Objective = reader.GetString(ordObjective),
                    StartDate = reader.GetDateTime(ordStartDate),
                    EndDate = reader.IsDBNull(ordEndDate) ? null : reader.GetDateTime(ordEndDate),
                    Artifact = new ArtifactInfoDto
                    {
                        Name = reader.GetString(ordArtifactName),
                        OriginDate = reader.GetDateTime(ordOriginDate),
                        Institution = new InstitutionInfoDto
                        {
                            InstitutionId = reader.GetInt32(ordInstitutionId),
                            Name = reader.GetString(ordInstitutionName),
                            FoundedYear = reader.GetInt32(ordFoundedYear)
                        }
                    },
                    StaffAssignments = []
                };
            }

            if (!reader.IsDBNull(ordFirstName))
            {
                project.StaffAssignments.Add(new StaffAssignmentDto
                {
                    FirstName = reader.GetString(ordFirstName),
                    LastName = reader.GetString(ordLastName),
                    HireDate = reader.GetDateTime(ordHireDate),
                    Role = reader.GetString(ordRole)
                });
            }
        }

        if (project is null)
            throw new NotFoundException($"Project with ID {id} not found.");

        return project;
    }

    public async Task<int> CreateArtifactWithProjectAsync(CreateArtifactWithProjectDto dto)
    {
        if (dto.Project.EndDate.HasValue && dto.Project.EndDate.Value < dto.Project.StartDate)
            throw new BadRequestException("EndDate cannot be earlier than StartDate.");

        var checkInstitutionQuery = "SELECT 1 FROM Institution WHERE InstitutionId = @InstitutionId;";
        var insertArtifactQuery = """
                                  INSERT INTO Artifact(Name, OriginDate, InstitutionId)
                                  VALUES(@Name, @OriginDate, @InstitutionId);
                                  SELECT SCOPE_IDENTITY();
                                  """;
        var insertProjectQuery = """
                                 INSERT INTO Preservation_Project(ArtifactId, StartDate, EndDate, Objective)
                                 VALUES(@ArtifactId, @StartDate, @EndDate, @Objective);
                                 SELECT SCOPE_IDENTITY();
                                 """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        await using var command = new SqlCommand();
        command.Connection = connection;
        command.Transaction = transaction as SqlTransaction;

        try
        {
            command.CommandText = checkInstitutionQuery;
            command.Parameters.AddWithValue("@InstitutionId", dto.Artifact.InstitutionId);
            var exists = await command.ExecuteScalarAsync();
            if (exists is null)
                throw new NotFoundException($"Institution with ID {dto.Artifact.InstitutionId} not found.");

            command.Parameters.Clear();
            command.CommandText = insertArtifactQuery;
            command.Parameters.AddWithValue("@Name", dto.Artifact.Name);
            command.Parameters.AddWithValue("@OriginDate", dto.Artifact.OriginDate);
            command.Parameters.AddWithValue("@InstitutionId", dto.Artifact.InstitutionId);
            var newArtifactObj = await command.ExecuteScalarAsync();
            var newArtifactId = Convert.ToInt32(newArtifactObj);

            command.Parameters.Clear();
            command.CommandText = insertProjectQuery;
            command.Parameters.AddWithValue("@ArtifactId", newArtifactId);
            command.Parameters.AddWithValue("@StartDate", dto.Project.StartDate);
            command.Parameters.AddWithValue("@EndDate",
                dto.Project.EndDate.HasValue ? dto.Project.EndDate.Value : DBNull.Value);
            command.Parameters.AddWithValue("@Objective", dto.Project.Objective);
            var newProjectObj = await command.ExecuteScalarAsync();
            var newProjectId = Convert.ToInt32(newProjectObj);

            await transaction.CommitAsync();
            return newProjectId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
