using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IS3Service
    {
        Task<string> UploadImageAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            CancellationToken cancellationToken = default);
    }
}