using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class MallController : BaseApiController
    {
        [HttpPost]
        public ResponseModel<string> GetMallName(MallNameRequest request)
        {
            var result = new ResponseModel<string>();
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest {
                MallID = request.MallID
            });
            if (mallRes.Code != 1)
            {
                result.Code = 0;
                result.Message = "商场不存在";
            }
            result.Data = mallRes.Data.MallName;
            return result;
        }


        #region 商场位置信息
        /// <summary>
        /// 获取商场位置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Service.ContractModel.ResponseModel<MallLocationModel> GetMallLocation(MallNameRequest request)
        {
            var result = new Service.ContractModel.ResponseModel<MallLocationModel>();
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1)
            {
                result.Code = 0;
                result.Message = "商场不存在";
                return result;
            }
            result.Data = Mc.Util.ModelConverter.ConvertObject<Mall.Service.ContractModel.MallInfoModel, MallLocationModel>(mallRes.Data);
            return result;
        }
        #endregion

    }
}
