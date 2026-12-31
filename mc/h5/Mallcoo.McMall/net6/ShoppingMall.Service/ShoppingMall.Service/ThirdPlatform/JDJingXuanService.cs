using ShoppingMall.ContractModel;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Enum;
using ShoppingMall.Service.ChengQuan;
using ShoppingMall.Service.ThirdPlatform.Param;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ThirdPlatform
{
    /// <summary>
    /// 京东菁选
    /// </summary>
    public class JDJingXuanService : IThirdPlatformService
    {
        #region GetInstance
        private static Lazy<JDJingXuanService> _lazy = new Lazy<JDJingXuanService>(() => { return new JDJingXuanService(); });
        public static JDJingXuanService GetInstance
        {
            get { return _lazy.Value; }
        }
        private JDJingXuanService() { }

        #endregion

        public ProductSource3TP ProductSource3TP => ProductSource3TP.JDJingXuan;

        public async Task<ResponseModel> OrderPreCheck(ThirdOrderCheckParam param)
        {
            if (param.ProductSource3TP != ProductSource3TP)
            {
                return ResponseModel.Success();
            }
            var request = new JDJXOrderVerifyRequest();
            request.packageNo = param.ProductCode;
            request.itemNo = param.ProductSpecCode;
            request.mobile = param.Mobile;
            request.channelNo = JDJingXuanBaseConfig.ProjectId;
            request.requestId= param.Mobile+DateTime.Now.ToString("yyyyMMddHHmmss");
            request.userId = param.Mobile;

            var res = await JDJXOrderVerifyService.GetInstance.Execute(request, param.MallID, param.Mobile);
            if (res.status == 200)
            {
                return ResponseModel.Success();
            }
            return ResponseModel.Fail((int)DownstreamApiCode.MobileNotRegister, res.message);
        }
    }
}
