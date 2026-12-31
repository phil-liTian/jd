using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Mall.Controllers.V1
{
    /// <summary>
    /// 商场
    /// </summary>
    [Route("Mall/Card/v1")]
    public class CardController : BaseController
    {
        #region 获取商场会员卡列表

        /// <summary>
        /// 获取商场会员卡列表 单日13000
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/CardTypeList/")]
        public async Task<APIResponse<List<GetCardTypeModel>>> GetCardTypeList()
        {
            try
            {
                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create<List<GetCardTypeModel>>(ClientCode.BasicInfoIsNull);

                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest { MallID = basicInfo.MallID });
                if (cardRes.Code != (int)ClientCode.Success || cardRes.Data == null || cardRes.Data.Count == 0)
                    return ResponseBuilder.Create<List<GetCardTypeModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<GetCardTypeModel>>(ClientCode.Success);
                result.Data = new List<GetCardTypeModel>();
                foreach (var c in cardRes.Data)
                {
                    GetCardTypeModel cardTypeModel = new GetCardTypeModel
                    {
                        MallCardTypeID = c.ID,
                        MallCardName = c.Title,
                        CardCode = c.Code,
                        Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(c.Photo),
                        IsDefault = c.IsDefault,
                        CardLevel= c.CardLevel
                    };
                    result.Data.Add(cardTypeModel);
                }
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<GetCardTypeModel>>(ClientCode.Error);
            }
        }
        #endregion
    }
}
