using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Shop.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Shop.Model;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.Mall.Code;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Park.Controllers.V1
{
    ///// <summary>
    ///// 商户信息
    ///// </summary>
    //[Route("Customization/Shop/v1")]
    //public class CustomShopController : BaseController
    //{
    //    [HttpPost]
    //    [Route("Suggest")]
    //    public async Task<APIResponse<IEnumerable<GetShopListModel>>> GetShopList([FromBody]GetShopListParam param)
    //    {
    //        var result = new APIResponse<IEnumerable<GetShopListModel>>();
    //        if (string.IsNullOrWhiteSpace(param.Keyword))
    //        {
    //            result.Code = ClientCode.ParamsError.GetValue();
    //            result.Message = ClientCode.ParamsError.GetDesc();
    //            return result;
    //        }
    //        var basicInfo = GetBasicInfo();
    //        var customRes = await Custom.Client.APIClient.GetInstance.OpenPlatformGetShopList(new Custom.ClientApp.Service.ContractModel.Shop.GetShopListRequest()
    //        {
    //            MallID = basicInfo.MallID,
    //            Keyword = param.Keyword,
    //        });
    //        if (customRes.Code != 1)
    //        {
    //            return new APIResponse<IEnumerable<GetShopListModel>>()
    //            {
    //                Code = 0,
    //                Message = customRes.Message
    //            };
    //        }
    //        result.Data = customRes.Data.Select(o => new GetShopListModel()
    //        {
    //            id = o.id,
    //            title = o.title,
    //            summary = o.summary,
    //            tag = o.tag,
    //            label = o.label,
    //            thumbnail = o.thumbnail,
    //            auchor = o.auchor,
    //            testId = o.testId,
    //        });
    //        return result;
    //    }
    //}
}
