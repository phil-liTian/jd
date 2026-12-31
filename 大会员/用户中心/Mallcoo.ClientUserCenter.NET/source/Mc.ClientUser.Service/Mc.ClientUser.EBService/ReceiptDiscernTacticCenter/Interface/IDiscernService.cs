using Mc.MVip.Contract.Model;
using Mc.MVip.Contract.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.Interface
{
    public interface IDiscernService
    {
        /// <summary>
        /// 小票识别
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<ApiResult<RecognizeReceiptModel>> GetRecognizeReceipt(RecognizeReceiptParam param);
    }
}
