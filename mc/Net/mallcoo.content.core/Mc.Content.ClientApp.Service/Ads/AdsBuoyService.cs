using Mc.Content.ClientApp.Repository.Ads;
using Mc.Content.ClientApp.Service.ContractModel.Ads;
using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.Ads
{
    /// <summary>
    /// 
    /// </summary>
    public class AdsBuoyService
    {
        private AdsBuoyRepo adsMaskRepo = new AdsBuoyRepo();

        public async Task<AdsBuoyResponse> GetBuoy(AdsBuoyRequest request)
        {
            var result = new AdsBuoyResponse();
            result.Data = new AdsBuoyModel();
            if (request == null || request.MallID < 1 || request.ShowEnvironment < 1)
            {
                result.Code = Code.CodeEnum.ParamErr.GetValue();
                result.Message = Code.CodeEnum.ParamErr.GetDesc();
                return result;
            }
            var buoyEn = await adsMaskRepo.GetByMallID(request.MallID);
            if (buoyEn == null || buoyEn.ID < 1)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message ="浮标广告配置不存在";
                return result;
            }
            if (!buoyEn.ShowEnvironment.Contains(request.ShowEnvironment))
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = $"{GetShowEnvironmentDesc(request.ShowEnvironment)}环境下浮标广告配置不存在";
                return result;
            }
            if(request.ShowLocation > 0)
            {
                if (!buoyEn.ShowLocation.Contains(request.ShowLocation))
                {
                    result.Code = Code.CodeEnum.Tost.GetValue();
                    result.Message = $"{GetLocationDesc(request.ShowLocation)}浮标广告配置不存在";
                    return result;
                }
            }
            result.Data.Img = buoyEn.Photo;
            result.Data.ShowLocation = buoyEn.ShowLocation;
            if (buoyEn.SysfunctionResID > 0)
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                {
                    MallID = request.MallID,
                    SysfunctionResID = buoyEn.SysfunctionResID
                });
                if (res.Code == 1 && res.Data != null)
                {
                    result.Data.Url = string.IsNullOrWhiteSpace(res.Data.Url) ? string.Empty : res.Data.Url;
                }
            }
            return result;
        }

        private string GetShowEnvironmentDesc(int showEnvironment)
        {
            var showEnvironmentDesc = "";
            switch(showEnvironment)
            {
                case 1:
                    showEnvironmentDesc = "微信";
                    break;
                case 2:
                    showEnvironmentDesc = "H5";
                    break;
                case 4:
                    showEnvironmentDesc = "支付宝";
                    break;
                default:
                    break;
            }
            return showEnvironmentDesc;
        }
        
        private string GetLocationDesc(int showLocation)
        {
            var location = "";
            switch(showLocation)
            {
                case 1:
                    location = "首页";
                    break;
                case 2:
                    location = "团购";
                    break;
                case 3:
                    location = "优惠";
                    break;
                case 4:
                    location = "活动";
                    break;
                case 5:
                    location = "商户";
                    break;
                case 6:
                    location = "个人中心";
                    break;
                case 7:
                    location = "停车场";
                    break;
                case 8:
                    location = "公共设施";
                    break;
                default:
                    break;
            }
            return location;
        }
    }
}
