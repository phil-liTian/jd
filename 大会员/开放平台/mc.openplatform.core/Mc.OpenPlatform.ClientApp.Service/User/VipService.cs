using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.User
{
    /// <summary>
    /// 付费会员
    /// </summary>
    public class VipService
    {

        #region 通过手机号or会员卡号查询付费会员相关信息
        /// <summary>
        /// 通过手机号or会员卡号查询付费会员相关信息 单日3万次
        /// </summary>
        /// <param name="param">入参</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<APIResponse<GetVipByMobileOrCardModel>> GetVipInfoByMobileOrCard(GetVipByMobileOrCardParam param,long mallID)
        {
            var result = new APIResponse<GetVipByMobileOrCardModel>();
            
            #region 通过条件换取猫酷系统下的用户ID
            long userID = 0;
            var userParam = new MallCardGetRequest();
            userParam.MallID = mallID;
            userParam.IsCardDegree = false;
            userParam.ISRealBonus = false;
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                userParam.Mobile = param.Mobile;
                userParam.CardNO = "";

                #region 通过手机号查询
                try
                {
                    var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                    if (mallCardResult.Code == 1)
                    {
                        userID = mallCardResult.Data.UID;
                    }
                }
                catch (Exception ex)
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ex.Message;
                    return result;
                }
                #endregion
            }

            #region 通过会员卡号查询
            if (userID < 1)
            {
                if (!string.IsNullOrEmpty(param.MallCardNo))
                {
                    userParam.Mobile = "";
                    userParam.CardNO = param.MallCardNo;
                    try
                    {
                        var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                        if (mallCardResult.Code == 1)
                        {
                            userID = mallCardResult.Data.UID;
                        }
                        else
                        {
                            result.Code = (int)ClientCode.UserIsNull;
                            result.Message = mallCardResult.Message;
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ex.Message;
                        return result;
                    }
                }
                else
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull.Description();
                    return result;
                }
            }
            #endregion

            #endregion

            #region 通过条件查询付费会员信息
            try
            {
                var vipInfoModel = new GetVipByMobileOrCardModel();
                var vipParam = new GetInfoByUIDRequest();
                vipParam.MallID = mallID;
                vipParam.UserID = userID;
                var vipInfoResponse = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(request: vipParam);
                if (vipInfoResponse.Code == 1 && vipInfoResponse.Data != null)
                {
                    vipInfoModel.MemberPlusStatus = vipInfoResponse.Data.MemberPlusStatus;
                    vipInfoModel.MemberPlusLevelID = vipInfoResponse.Data.CardLevelID;
                    vipInfoModel.MemberPlusLevelName = vipInfoResponse.Data.CardLevelName;
                    if (vipInfoResponse.Data.ExpireTime > DateTime.MinValue)
                    {
                        vipInfoModel.ExpireTime = vipInfoResponse.Data.ExpireTime;
                    }
                    if (vipInfoResponse.Data.FirstBuyTime > DateTime.MinValue)
                    {
                        vipInfoModel.FirstBuyTime = vipInfoResponse.Data.FirstBuyTime;
                    }
                    if (vipInfoResponse.Data.EnableTime > DateTime.MinValue)
                    {
                        vipInfoModel.EnableTime = vipInfoResponse.Data.EnableTime;
                    }
                    if (vipInfoResponse.Data.CurrentPeriodEnableTime > DateTime.MinValue)
                    {
                        vipInfoModel.CurEnableTime = vipInfoResponse.Data.CurrentPeriodEnableTime;
                    }
                    if (vipInfoResponse.Data.CurrentPeriodExpireTime > DateTime.MinValue)
                    {
                        vipInfoModel.CurExpireTime = vipInfoResponse.Data.CurrentPeriodExpireTime;
                    }

                    result.Data = vipInfoModel;
                    result.Code = 1;
                    return result;
                }
                result.Code = (int)vipInfoResponse.Code;
                result.Message = vipInfoResponse.Message;
                return result;
            }
            catch(Exception ex)
            {
                result.Code = (int)ClientCode.Error;
                result.Message = ex.Message;
                return result;
            }
            #endregion

        }
        #endregion

        #region 通过用户ID查询付费会员相关信息
        /// <summary>
        /// 通过用户ID查询付费会员相关信息，一年没有访问量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<APIResponse<GetVipByOpenUserIDModel>> GetByOpenUserID(long mallID,long userID)
        {
            var result = new APIResponse<GetVipByOpenUserIDModel>();

            #region 参数判断
            if (mallID<1 || userID < 1)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            #region 通过条件查询付费会员信息
            try
            {
                var vipInfoModel = new GetVipByOpenUserIDModel();
                var vipParam = new GetInfoByUIDRequest();
                vipParam.MallID = mallID;
                vipParam.UserID = userID;
                var vipInfoResponse = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(request: vipParam);
                if (vipInfoResponse.Code == 1 && vipInfoResponse.Data != null)
                {
                    vipInfoModel.MemberPlusStatus = vipInfoResponse.Data.MemberPlusStatus;
                    vipInfoModel.MemberPlusLevelID = vipInfoResponse.Data.CardLevelID;
                    vipInfoModel.MemberPlusLevelName = vipInfoResponse.Data.CardLevelName;
                    if (vipInfoResponse.Data.ExpireTime > DateTime.MinValue)
                    {
                        vipInfoModel.ExpireTime = vipInfoResponse.Data.ExpireTime;
                    }
                    if (vipInfoResponse.Data.FirstBuyTime > DateTime.MinValue)
                    {
                        vipInfoModel.FirstBuyTime = vipInfoResponse.Data.FirstBuyTime;
                    }
                    if (vipInfoResponse.Data.EnableTime > DateTime.MinValue)
                    {
                        vipInfoModel.EnableTime = vipInfoResponse.Data.EnableTime;
                    }
                    if (vipInfoResponse.Data.CurrentPeriodEnableTime > DateTime.MinValue)
                    {
                        vipInfoModel.CurEnableTime = vipInfoResponse.Data.CurrentPeriodEnableTime;
                    }
                    if (vipInfoResponse.Data.CurrentPeriodExpireTime > DateTime.MinValue)
                    {
                        vipInfoModel.CurExpireTime = vipInfoResponse.Data.CurrentPeriodExpireTime;
                    }

                    result.Data = vipInfoModel;
                    result.Code = 1;
                    return result;
                }
                result.Code = (int)vipInfoResponse.Code;
                result.Message = vipInfoResponse.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = (int)ClientCode.Error;
                result.Message = ex.Message;
                return result;
            }
            #endregion

        }

        #endregion


        #region 通过手机号|会员卡号传入付费会员发放记录，一年没有访问量

        public async Task<APIResponse> UploadRightByMobileOrCardNo(UploadRightByMobileOrCardNoParam param,long mallID)
        {
            var result = new APIResponse();
            //var data = new UploadRightByMobileOrCardNoModel();
            #region 通过条件换取猫酷系统下的用户ID
            long userID = 0;
            var userParam = new MallCardGetRequest();
            userParam.MallID = mallID;
            userParam.IsCardDegree = false;
            userParam.ISRealBonus = false;

            #region 通过手机号查询
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                userParam.Mobile = param.Mobile;
                userParam.CardNO = "";
                try
                {
                    var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                    if (mallCardResult.Code == 1)
                    {
                        userID = mallCardResult.Data.UID;
                    }
                    else
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ClientCode.UserIsNull.Description();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ex.Message;
                    return result;
                }
            }
            #endregion

            #region 通过会员卡号查询

            if (userID<1)
            {
                if (!string.IsNullOrEmpty(param.MallCardNo))
                {
                    userParam.Mobile = "";
                    userParam.CardNO = param.MallCardNo;

                    try
                    {
                        var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                        if (mallCardResult.Code == 1)
                        {
                            userID = mallCardResult.Data.UID;
                        }
                        else
                        {
                            result.Code = (int)ClientCode.UserIsNull;
                            result.Message = ClientCode.UserIsNull.Description();
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ex.Message;
                        return result;
                    }
                }
                else
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull.Description();
                    return result;
                }
            }
            #endregion

            #endregion

            #region 调用付费会员接口

            var grantContent = "";
            if (!string.IsNullOrEmpty(param.GrantContent))
            {
                grantContent = System.Web.HttpUtility.UrlDecode(param.GrantContent);
            }

            return await UploadRight(transID: param.TransID, grantChannel: param.GrantChannel, grantType: param.GrantType, privilegeID: param.PrivilegeID,
                grantContent: grantContent, cost: param.Cost, grantTime: param.GrantTime, userID: userID, mallID: mallID);

            //result.Code = vipResultData.Code;
            //data.IsDispose = vipResultData.Data.IsDispose;
            //data.Msg = vipResultData.Data.Msg;
            //result.Data = data;
            //return result;
            //if (vipResultData.Code == 1)
            //{
            //    data.IsDispose = true;
            //    result.Data = data;
            //    return result;
            //}
            //else
            //{
            //    data.IsDispose = false;
            //    result.Data.Msg = vipResultData.Data != null ? vipResultData.Data.Msg : "";
            //    result.Data = data;
            //    return result;
            //}              
            #endregion
        }

        #endregion

        #region 调用付费会员接口
        /// <summary>
        /// 调用付费会员接口，一年没有访问量
        /// </summary>
        /// <param name="transID">唯一标识</param>
        /// <param name="grantChannel">发放渠道</param>
        /// <param name="grantType">权益发放类型</param>
        /// <param name="privilegeID">权益ID</param>
        /// <param name="grantContent">权益发放详细描述</param>
        /// <param name="cost">权益对应的优惠价值</param>
        /// <param name="grantTime">权益发放时间</param>
        /// <param name="userID">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<APIResponse> UploadRight(string transID,MemberPro.Enum.PrivilegeGrantChannel grantChannel, 
            MemberPro.Enum.PrivilegeGrantType grantType, long privilegeID, string grantContent,double cost,DateTime grantTime, long userID,long mallID)
        {
            var result = new APIResponse();

            #region 调用付费会员接口
            var vipParam = new MemberPro.ContractModel.Service.V1.Privilege.UploadDataRequest();
            vipParam.RequestID = transID;
            vipParam.UserID = userID;
            vipParam.MallID = mallID;
            vipParam.PrivilegeID = privilegeID;
            vipParam.GrantChannel = grantChannel;
            vipParam.Type = MemberPro.Enum.PrivilegeType.Third_Party;
            vipParam.GrantType = grantType;
            vipParam.GrantContent = grantContent;
            vipParam.Cost = cost;
            vipParam.GrantTime = grantTime;            
            try
            {
                var vipResponse = await Mc.MemberPro.Service.Client.APIClient.GetInstance.PrivilegeRecordUploadDataAsync(request: vipParam);
                result.Code = vipResponse.Code;
                result.Message = vipResponse.Message;
                return result;
                //if (vipResponse.Code == 1 )
                //{
                //    result.Code = (int)ClientCode.Success;
                //    resultData.IsDispose = true;
                //}
                //else if (vipResponse.Code == 3)
                //{
                //    result.Code = (int)ClientCode.RepeatSubmit;
                //    resultData.IsDispose = true;
                //    resultData.Msg = vipResponse.Message;
                //}
                //else
                //{
                //    result.Code = (int)ClientCode.ParamsError;
                //    resultData.IsDispose = false;
                //    resultData.Msg = vipResponse.Message;
                //}
            }
            catch
            {
                result.Code = (int)ClientCode.Overtime;
                //resultData.IsDispose = false;
                result.Message = "权益记录调用超时";
                return result;
            }
            #endregion            
        }
        #endregion

    }
}
