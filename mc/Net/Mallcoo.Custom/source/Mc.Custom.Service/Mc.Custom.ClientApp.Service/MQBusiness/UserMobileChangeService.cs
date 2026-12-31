using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.Util;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness
{
    /// <summary>
    /// 用户手机号变更
    /// </summary>
    public class UserMobileChangeService
    {
        /// <summary>
        /// 用户手机号变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQUserMobileChangeResponse> UserMobileChange_HengTaiGroup(MQUserMobileChangeRequest request)
        {
            #region 获取外部编号
            var mallCardReq = new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Data.MallID, UserID = request.Data.UserID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                return new MQUserMobileChangeResponse()
                {
                    Code = mallCardRes.Code,
                    Message = mallCardRes.Message
                };
            }
            var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UserID
            });
            if (userInfo.Code != 1)
            {
                return new MQUserMobileChangeResponse()
                {
                    Code = userInfo.Code,
                    Message = userInfo.Message
                };
            }
            ProvincialAreasModel provincialAreas = new ProvincialAreasModel();
            string email = "";
            if (userInfo.Data != null)
            {
                if (userInfo.Data.ProvincialAreas != null && !userInfo.Data.ProvincialAreas.ToString().IsNullOrWhiteSpace())
                {
                    provincialAreas = userInfo.Data.ProvincialAreas.ToString().ToObject<ProvincialAreasModel>();
                }
                email = userInfo.Data.Email.ToNullTrim();
            }
            #endregion
            var openMallCard = mallCardRes.Data;
            var json = new
            {
                channel_id = "Mallcoo",
                batch_registe = new List<object>()
                    {
                        new {
                            cid=openMallCard.RefID.IsNullOrWhiteSpace()?openMallCard.CardNo:openMallCard.RefID,
                            cust_type=openMallCard.CardLevel,
                            cmmobile1=openMallCard.Mobile,
                            cmmobile2=request.Data.NewMobile,
                            cmmkt=openMallCard.MallID,
                            reg_method="2",
                            reg_keyword=openMallCard.Mobile,
                            cmidtype=userInfo.Data.CredentialsType.ToCredentialsType("","1","5","2","6","6","6"),
                            cmidno=userInfo.Data.Credentials,
                            cmname=userInfo.Data.UserName,
                            cmsex=userInfo.Data.Gender_New.ToGender("M","F","","M"),
                            cmbirthtype="1",
                            cmbirthday=userInfo.Data.Birthday.HasValue?userInfo.Data.Birthday.Value.ToString("yyyy-MM-dd"):"",
                            cmnickname=userInfo.Data.NickName,
                            cmflag2="04",
                            cchr1=userInfo.Data.CarNO,
                            cmkhdate=userInfo.Data.CreateTime.ToString("yyyy-MM-dd"),
                            cmadd1=provincialAreas?.Province,
                            cmadd2=provincialAreas?.City,
                            cmadd3=provincialAreas?.Districts,
                            cmaddr=userInfo.Data.Address,
                            cmtotjf=openMallCard.Bonus,
                            cmxfje=openMallCard.TotalConsume
                        }
                    }
            }.ToJson();
            var ModifyMobileRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Data.MallID,
                Method = "MallCardOpenOrBind",
                Args = new List<string> { json }
            })).ConfigureAwait(false);
            return new MQUserMobileChangeResponse()
            {

                Code = ModifyMobileRes.Code,
                Message = $"{ModifyMobileRes.Message}:{ModifyMobileRes.Data}"
            };
        }
    }
}
