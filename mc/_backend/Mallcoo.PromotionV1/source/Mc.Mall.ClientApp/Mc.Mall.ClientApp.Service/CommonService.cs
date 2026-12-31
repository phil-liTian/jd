using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 直接调用Http链接
    /// </summary>
    public class CommonService
    {
        //static Raven.Rpc.HttpProtocol.RpcHttpClient client = null;
        //public static async Task<ResponseModel> PostHttpClient(string url, OrderDetailParam param)
        //{
        //    try
        //    {
        //        client = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["FunService"]);
        //        var res = await client.PostAsync<OrderDetailParam, string>(url, param);

        //    }
        //    catch (Exception e)
        //    {
        //    }

        //    return new ResponseModel() { Code = Code.CodeEnum.Success.GetValue(), Message = CodeEnum.Success.GetDesc() };
        //}
    }
}
