using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.HengTaiGroup;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 等级变更
    /// </summary>
    public class GradeChangeService
    {
        #region 卓越集团
        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> GradeChange_ZhuoYueGroup(MQGradeChangeRequest request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                if (mallCardInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCardInfo.Code,
                        Message = mallCardInfo.Message
                    };
                }
                string beforeCardCode = "", afterCardCode = "";
                var cardConfig = await CommonService.GetInstance.ClientUser_MemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });
                if (cardConfig.Code == 1)
                {
                    beforeCardCode = cardConfig.Data.FirstOrDefault(s => s.ID == request.Data.CardTypeBeforeID)?.Code;
                    afterCardCode = cardConfig.Data.FirstOrDefault(s => s.ID == request.Data.CardTypeAfterID)?.Code;
                }
                var jsonData = new
                {
                    mobile = mallCardInfo.Data.Mobile,
                    beforeCardCode = beforeCardCode,
                    afterCardCode = afterCardCode,
                    changeType = request.Data.GradeType,
                    changeTime = request.Data.CreateTime.DateTimeToString(),
                    remark = request.Data.Desc,
                    gradeChangeType = request.Data.GradeChangeType.Value,
                    gradeChangeID = request.Data.GradeChangeID,
                    registrationTime = mallCardInfo.Data.CreateTime.DateTimeToString(),
                    @operator = ""
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "UpdateMemberGrade",
                    Args = new List<string>() { jsonData }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

        #region 外滩壹号汇
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> GradeChange_OneExchange(MQGradeChangeRequest request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                if (mallCardInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCardInfo.Code,
                        Message = mallCardInfo.Message
                    };
                }
                var userInfo = await CommonService.GetInstance.GetUserinfo(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID
                });
                if (userInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }
                string vip_pict = "";
                if (!string.IsNullOrEmpty(userInfo.Data.Avatar) && !userInfo.Data.Avatar.StartsWith("http"))
                {
                    vip_pict = $"http://i1.mallcoo.cn/{userInfo.Data.Avatar.Replace("/", "").Replace("sp_mall", "sp_mall/")}";
                }
                var memberSynch = new
                {
                    member_source = "2",
                    data_type = "2",
                    current_member_points = mallCardInfo.Data.Bonus + "",
                    grade_code = ((int)mallCardInfo.Data.CardLevel) + "",
                    outside_id = mallCardInfo.Data.ID,
                    pid = "1015",
                    sum_amount = mallCardInfo.Data.TotalConsume + "",
                    uid = mallCardInfo.Data.CardNo,
                    vip_birthday = userInfo.Data.Birthday?.ToString("yyyy-MM-dd"),
                    vip_car_no = userInfo.Data.CarNO,
                    vip_city = mallCardInfo.Data.CityID + "",
                    vip_code = mallCardInfo.Data.CardNo,
                    vip_contact_letter = (userInfo.Data.IsPostal_New.HasValue ? userInfo.Data.IsPostal_New.Value : false) ? "1" : "0",
                    vip_area = userInfo.Data.AddressDetail()?["Districts"] + "",
                    vip_culture = userInfo.Data.EducationStr(),
                    vip_duty = userInfo.Data.Business,
                    vip_email = userInfo.Data.Email,
                    vip_id_number = userInfo.Data.IDNum,
                    vip_id_number_type = "0",
                    vip_income = userInfo.Data.IncomeStr(),
                    vip_manager = "",
                    vip_name = userInfo.Data.UserName,
                    vip_nickname = userInfo.Data.NickName,
                    vip_phone = userInfo.Data.Mobile,
                    vip_pict = vip_pict,
                    vip_status = mallCardInfo.Data.StatusStr(),
                    vip_registration_time = mallCardInfo.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    vip_profession = userInfo.Data.Business,
                    vip_province = userInfo.Data.AddressDetail()?["ProvinceID"] + "",
                    vip_sex = userInfo.Data.GenderStr(),
                    vip_street = "",
                    vip_type = "",
                    vip_workspace = "",
                    vip_year_date = "",
                    vip_zip_code = "",
                    year_amount = "",
                    year_grow_value = "",
                    year_qty = "",
                    vip_nation = "",
                    vip_nationality = "",
                    vip_memo = "",
                    vip_last_consume_time = "",
                    vip_first_consume_time = "",
                    vip_effective_date = "",
                    vip_electronic_no = mallCardInfo.Data.CardNo,
                    vip_channel = "",
                    vip_constellation = "",
                    vip_contact_wechat = "",
                    vip_contact_message = "",
                    vip_contact_phone = "",
                    channel_code = mallCardInfo.Data.DataSourceStr(),
                    vip_contact_address = "",
                    vip_contact_email = "",
                    vip_blood_type = "",
                    vip_charge = "",
                    store_code = "",
                    sum_grow_value = "",
                    sum_member_points = "",
                    sum_qty = "",
                };
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "MemberDataSync",
                    Args = new List<string>() { memberSynch.ToJson() }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

        #region 恒泰集团
        /// <summary>
        /// 恒泰 卡等级变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> GradeChange_HengTaiGroup(MQGradeChangeRequest request)
        {
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                List<HTCardLevelEntity> hTCardLevels = new List<HTCardLevelEntity>();
                string CardLevel = "";
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "HengTaiGroup_CardLevel"
                });
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    hTCardLevels = mallExtention.Data.ConfigValue.ToJsonObject<List<HTCardLevelEntity>>();
                }
                if (hTCardLevels != null && hTCardLevels.Any())
                {
                    CardLevel = hTCardLevels.FirstOrDefault(s => s.MCCardLevel == mallCard.Data.CardTypeID.ToString())?.CrmCardLevel;
                }

                string refid = mallCard.Data.CardNo;
                var jsonData = new
                {
                    custid = refid,
                    cid = refid,
                    point = 0,
                    ntype = CardLevel,
                    optype = request.Data.GradeType == 0 ? "U" : "D",
                    reason = request.Data.Desc
                }.ToJson();
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                     new MVip.Contract.Param.AnyParam()
                     {
                         MallID = request.Data.MallID,
                         Method = "MallCardGradeChange",
                         Args = new List<string>()
                         {
                             jsonData
                         }
                     })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
        #endregion

    }
}
