using System.Threading.Tasks;
using BulkCaseProcessor.Models;

namespace BulkCaseProcessor.Services
{
    public interface ICaseSender
    {
        Task<bool> SendCaseAsync(WebAppCase payload);
    }
}
