
using ZXing.QrCode.Internal;

namespace Mc.Mall.MP.Job
{
    public class QrCodeGenerator
    {

        public static string CreateQrBase64(string qrContent, int size = 330)
        {
            var qrcode = Web.Util.QRCode.CreateQrCodeImg(qrContent, size, size, errorCorrectionLevel: ErrorCorrectionLevel.H);
            string base64QrCode = Convert.ToBase64String(qrcode);
            return base64QrCode;
        }
    }
}
