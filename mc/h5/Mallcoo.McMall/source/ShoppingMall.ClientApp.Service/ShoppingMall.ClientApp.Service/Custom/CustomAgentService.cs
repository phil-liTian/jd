using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 酉无忌经销商相关
    /// </summary>
    public class CustomAgentService
    {
        #region GetInstance

        private static Lazy<CustomAgentService> _instance = new Lazy<CustomAgentService>(() => new CustomAgentService());
        public static CustomAgentService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取经销商信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetAgentInfoModel>> GetAgentInfo(GetAgentInfoRequest request)
        {
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                return ResponseModel<GetAgentInfoModel>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var res = await CustomBusiness.GetInstance.GetAgentInfo(request);
            if (res.Code != Code.CodeEnum.Success)
            {
                return ResponseModel<GetAgentInfoModel>.Error(res.Code, res.Message);
            }
            if (res.Data.Type != (int)DrpUserType.Agency)
            {
                return ResponseModel<GetAgentInfoModel>.Error(Code.CodeEnum.Error, "当前用户不是经销商");
            }
            return res;
        }
    }
}
