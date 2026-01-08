using MorgueManager.Core.Interfaces.Services;
using QRCoder;

namespace MorgueManager.Infrastructure.Services
{
    public class QRService : IQRService
    {
        public byte[] GenerateQRCode(string content)
        {
            using (var qrGenerator = new QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new PngByteQRCode(qrCodeData))
                {
                    return qrCode.GetGraphic(20);
                }
            }
        }
    }
}
