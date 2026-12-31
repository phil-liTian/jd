using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.Entity;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 积分修改
    /// </summary>
    public class BonusChangeService
    {
        #region 卓越集团
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BonusChange_ZhuoYueGroup(MQBonusChangeRequest request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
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
                var jsonData = new
                {
                    userId = request.Data.UserID,
                    cardNo = request.Data.CardNo,
                    mobile = mallCardInfo.Data.Mobile,
                    bonusTime = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    businessOrderNo = request.Data.RefID,
                    changeBonus = request.Data.GetBonus,
                    bonus = request.Data.AfterBonus,
                    desc = request.Data.Desc,
                    mallId = request.Data.MallID,
                    createTime = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    bonusAction = request.Data.BonusAction,
                    actionName = ((Mc.ClientUser.Enum.BonusAction)request.Data.BonusAction).GetDesc()
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ModifyPoint",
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
        /// 外滩壹号汇
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BonusChange_OneExchange(MQBonusChangeRequest request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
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
                var memberPointsSync = new
                {
                    change_member_points = request.Data.GetBonus + "",
                    channel_code = mallCardInfo.Data.DataSourceStr(),
                    pid = "1015",
                    trans_type = request.Data.BonusActionStr(),
                    vip_code = request.Data.CardNo,
                    vip_phone = mallCardInfo.Data.Mobile,
                    vip_uid = request.Data.CardNo,
                    change_cause = request.Data.Desc,
                    change_cause_code = request.Data.RefID,
                    change_explain = request.Data.Desc,
                    create_user = "",
                    occur_time = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    outside_id = "",
                    vip_channel = "",
                    vip_id_number = "",
                    vip_id_number_type = ""
                };
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ModifyBonusDataSync",
                    Args = new List<string>() { memberPointsSync.ToJson() }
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
        /// 恒泰 积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BonusChange_HengTaiGroup(MQBonusChangeRequest request)
        {
            try
            {
                MQNoResultResponse response = new MQNoResultResponse();
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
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
                string refid = mallCard.Data.CardNo;
                var result = await MallCardHelper.MallCardOutSideHelper.ModifyUserBonusAsync(new MVip.Contract.Param.ModifyBonusParam()
                {
                    MallID = request.Data.MallID,
                    Query = refid,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    QueryMode = new MVip.Contract.Param.QueryMode()
                    {
                        CardNo = refid,
                        Mobile = mallCard.Data.Mobile
                    },
                    Bonus = request.Data.GetBonus,
                    Reason = request.Data.Desc
                });
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion

        #region 绿地集团

        private static MLong_CustomRepostory<MallRelationShip> mallRelationShipRepository
                    => RepositoryContainer.Resolve<MLong_CustomRepostory<MallRelationShip>>();

        /// <summary>
        /// 绿地 积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BonusChange_LD(MQBonusChangeRequest request)
        {
            try
            {
                MQNoResultResponse response = new MQNoResultResponse();
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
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
                var mallMapping = await mallRelationShipRepository.GetAsync(e => !e.IsDel && e.MallID == request.Data.MallID);
                if (mallMapping == null)
                {
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = "商场映射不存在"
                    };
                }

                var syncBonus = new
                {
                    Integralid = request.Data.EventID,
                    Memberid = mallCard.Data.RefID,
                    Integralchannel = request.Data.BonusAction,
                    Marketid = mallMapping.CrmMallID,
                    Consumptiontime = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Integraltime = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Integralidnum = request.Data.GetBonus,
                };
                var sync_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = mallCard.Data.MallID,
                    Method = "LDSyncMemberBonus",
                    Args = new List<string> { DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), syncBonus.SerializeObject() }
                });
                if (sync_res.Code == -1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = -1,
                        Message = "接口超时"
                    };
                }
                var ret_status = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("status");
                return new MQNoResultResponse() { Code = ret_status == "1" ? 1 : 0, Message = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("message") };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion
    }
}
