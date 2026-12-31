using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户自提地址配置
    /// </summary>
    public class StorePickUpConfigController : BaseApiController
    {

        /// <summary>
        /// 获取自提列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpGet]
        public Result<List<StorePickUpConfigResponse>> GetList(long mallID,long shopID) {
            var result = new Result<List<StorePickUpConfigResponse>>();
            var list = StorePickUpConfigBusiness.GetInstance.GetList(mallID, shopID);
            result.Data = list;
            return result;
        }


        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        public Result Save(StorePickUpConfigRequest m) {
            var result = new Result();
            try
            {
                StorePickUpConfigBusiness.GetInstance.Save(m);
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result DelPickUpConfig(DelPickUpConfigRequest request) {

            return StorePickUpConfigBusiness.GetInstance.DelPickUpConfig(request.MallID, request.PickUpConfigID,CurrentCMSUser);
        }
    }
}
