using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.Util
{
    public class HttpRequestUtil
    {
        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <returns>HTTP响应</returns>
        public async Task<DiscountService.ContractModel.ResponseModel<ParkExternCall>> DoPost(string data, string url, long mallID)
        {
            DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

            try
            {
                var method = url;
                if (url.Contains("http://park.discount-t.mallcoo.cn/"))
                    method = url.Replace("http://park.discount-t.mallcoo.cn/", "");
                else if (url.Contains("http://park.discount.mallcoo.cn/"))
                    method = url.Replace("http://park.discount.mallcoo.cn/", "");
                res.Data = await ParkServiceProxy.Request(mallID, method, url, data, "application/json;charset=utf-8", "POST", "优惠查询", null);
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }

            return res;
        }
    }
}
