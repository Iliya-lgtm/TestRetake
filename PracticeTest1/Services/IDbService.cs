using System.Threading.Tasks;
using PracticeTest1.DTOs;

namespace PracticeTest1.Services;

public interface IDbService
{
    Task<GetProjectDto> GetProjectByIdAsync(int id);
    Task<int> CreateArtifactWithProjectAsync(CreateArtifactWithProjectDto dto);
}