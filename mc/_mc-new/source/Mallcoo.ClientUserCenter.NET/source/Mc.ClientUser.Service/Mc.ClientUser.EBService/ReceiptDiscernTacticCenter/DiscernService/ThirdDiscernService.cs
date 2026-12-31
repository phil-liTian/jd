using Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.Interface;
using Mc.MVip.Contract.Model;
using Mc.MVip.Contract.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.DiscernService
{
    public class ThirdDiscernService : IDiscernService
    {
        public async Task<ApiResult<RecognizeReceiptModel>> GetRecognizeReceipt(RecognizeReceiptParam param)
        {
            var result = await MallCardHelper.MallCardOutSideHelper.RecognizeReceiptAsync(new MVip.Contract.Param.RecognizeReceiptParam()
            {
                MallID = param.MallID,
                ImageData = param.ImageData,
                TraceId = param.TraceId
            });
            return result;
        }

    }
}
