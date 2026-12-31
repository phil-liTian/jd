using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Mall.Controllers.V1
{
    /// <summary>
    /// 商场
    /// </summary>
    [Route("Mall/v1")]
    public class MallController : BaseController
    {
        /// <summary>
        /// 获取商场详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/Detail")]
        public APIResponse GetDetail()
        {
            return null;
        }

        #region 获取商场会员卡列表

        /// <summary>
        /// 获取商场会员卡列表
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

        #region 创建商场申请工单

        /// <summary>
        /// 创建商场申请工单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Create/MallApplication/")]
        public async Task<APIResponse<CreateMallApplicationModel>> CreateMallApplication([FromBody] MallApplicationParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.MallName) || !param.PrivateCRMMallID.HasValue || string.IsNullOrEmpty(param.MainMallID))
            {
                return ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.ParamsError);
            }

            try
            {
                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.BasicInfoIsNull);
                if (basicInfo.OrgType != 1)
                {
                    return ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.NotPermission);
                }
                var model = new MallApplicationModel()
                {
                    MallName = HttpUtility.UrlDecode(param.MallName),
                    PrivateCRMMallID = param.PrivateCRMMallID.Value,
                    MainID = param.MainMallID,
                    CreatorID = 0,
                    Creator = "开放平台接口:" + basicInfo.AppID

                };
                var res = await Mc.Mall.Client.APIClient.GetInstance.CreateMallApplication(model);
                if (res.Code != (int)ClientCode.Success || res.Data == null)
                {
                    if (res.Code == 3 && res.Data != null && res.Data.MallID > 0)
                    {
                        var resultFail = ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.MallNameIsExist, "创建商场工单失败：" + res.Message);
                        resultFail.Data = new CreateMallApplicationModel()
                        {
                            McMallID = res.Data.MallID,
                        };
                        return resultFail;

                    }
                    else
                    {
                        return ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.Fail, "创建商场工单失败：" + res.Message);
                    }
                }


                var result = ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.Success);
                result.Data = new CreateMallApplicationModel()
                {
                    McMallID = res.Data.MallID,
                };

                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<CreateMallApplicationModel>(ClientCode.Error, "接口异常：" + ex.Message);
            }
        }
        #endregion
    }
}
