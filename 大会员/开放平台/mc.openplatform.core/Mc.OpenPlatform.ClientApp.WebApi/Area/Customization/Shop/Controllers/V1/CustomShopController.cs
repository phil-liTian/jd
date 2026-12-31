using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Shop.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Param;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Shop.Controllers.V1
{
    /// <summary>
    /// 定制商家接口。专门为香港置地定制。
    /// </summary>
    [Route("Customization/Shop/v1")]
    public class CustomShopController : BaseController
    {
        /// <summary>
        /// 商家服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        /// <summary>
        /// 定制获取商家列表。专门为香港置地定制。
        /// 返回字段与 Shop/v1/GetList 一致，并额外返回电话、简介（最长 2000 个字符）和营业时间。
        /// </summary>
        [HttpPost]
        [Route("GetCustomList")]
        public async Task<APIResponse<IEnumerable<CustomShopListModel>>> GetCustomList([FromBody] GetShopListParam param)
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                return ResponseBuilder.Create<IEnumerable<CustomShopListModel>>(ClientCode.BasicInfoIsNull);
            }
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<IEnumerable<CustomShopListModel>>(ClientCode.ParamsError);
            }

            param.PageSize = param.PageSize.HasValue ? param.PageSize : int.MaxValue;
            return await shopService.GetCustomListAsync(basicInfo.MallID, HttpUtility.UrlDecode(param.Keyword), param.FloorID, param.BlockID, param.CommercialTypeID, param.PageIndex, param.PageSize.Value);
        }
    }
}
