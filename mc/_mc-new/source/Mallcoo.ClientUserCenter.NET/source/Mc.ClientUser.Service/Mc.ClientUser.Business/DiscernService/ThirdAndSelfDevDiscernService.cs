using Mc.ClientUser.Business;
using Mc.MVip.Contract.Model;
using Mc.MVip.Contract.Param;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class ThirdAndSelfDevDiscernService : IDiscernService
    {
        public async Task<ApiResult<RecognizeReceiptModel>> GetRecognizeReceipt(RecognizeReceiptParam param)
        {
            var result = await MallCardHelper.MallCardOutSideHelper.RecognizeReceiptAsync(new MVip.Contract.Param.RecognizeReceiptParam()
            {
                MallID = param.MallID,
                ImageData = param.ImageData,
                TraceId = param.TraceId
            });
            _ = Task.Run(async () =>
            {
                await OCR.Client.Factories.OcrRecognizeServiceFactory.Instance.PostAsync(param.MallID, new OCR.Client.Models.OcrRecognizeRequest()
                {
                    ImageUrl = param.ImageData,
                    TraceID = param.TraceId,
                });
            });
            return result;
        }
    }
}
