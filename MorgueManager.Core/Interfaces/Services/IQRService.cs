using System.Drawing;

namespace MorgueManager.Core.Interfaces.Services
{
    public interface IQRService
    {
        byte[] GenerateQRCode(string content);
    }
}
