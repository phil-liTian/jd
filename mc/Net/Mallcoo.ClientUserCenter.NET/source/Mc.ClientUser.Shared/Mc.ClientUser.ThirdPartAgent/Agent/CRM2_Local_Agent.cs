using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.ClientUser.Util;
using Mc.CRM.Code;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    /// <summary>
    /// crm2.0 本地agent
    /// </summary>
    public class CRM2_Local_Agent : CRM0_Agent
    {
        public override async Task<BonusUpdateDModel> UpdateBonus(long mallid, long userid, double bonus, string password, BonusAction bonusAction, string reason = "", string refID = "", double cost = 0, string other = "", string shopName = "", int businessSourceID = 0, string businessSourceData = "", bool isAsynchronous = false, DateTime? BonusTime = null, long creatorID = 0, string creator = "", DateTime? bonusClearTime = null, string oriRefID_Revoke = "")
        {
            BonusUpdateDModel res = new BonusUpdateDModel();
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallid);
            if (mallCardSetting == null)
            {
                res.DStatus = CodeEnum.MallCardSettingIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null || mallcard.Status != Status.Normal)
            {
                res.DStatus = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            //if (bonus == 0)
            //{
            //    return res;
            //}
            var bac = (MVip.Code.Enum.BonusAction)ThirdCRMBonusAction(bonusAction);
            //修改第三方积分
            //var result = MallCardHelper.MallCardOutSideHelper.ModifyUserBonus(mallid, bonus, reason, cost, MallCardHelper.QueryType.CardNo, mallcard.RefID, userid, bonusAction: bac, TradeSerialNo: refID);
            var resCode = 1;
            var resBusCode = 1;
            var resMessage = "";
            long cardTypeID = 0;
            MVip.Contract.Model.ApiResult<ModifyBonusModel> result = new ApiResult<ModifyBonusModel>();
            try
            {
                result = MallCardHelper.MallCardOutSideHelper.ModifyMemberBonus(new MVip.Contract.Param.ModifyBonusParam()
                {
                    MallID = mallid,
                    Bonus = bonus,
                    Reason = reason,
                    Amount = cost,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo, Mobile = mallcard.Mobile },
                    //QueryType = MVip.Code.Enum.QueryType.CardNo,
                    //Query = mallcard.RefID,
                    BonusAction = bac,
                    TradeSerialNo = refID,
                    Other = other,
                    BusinessSourceID = businessSourceID,
                    BusinessSourceData = businessSourceData,
                    BonusTime=BonusTime,
                    BonusClearTime = bonusClearTime,
                    CreatorID = creatorID > 0 ? creatorID.ToString() : "",
                    Creator = creator
                });
            }
            catch (Exception ex)
            {
                //result.Code = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                //result.Message = ex.Message;
                resCode = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                resMessage = ex.Message;
            }

            resCode = result.Code;
            resMessage = result.Message;

            if (result.Code == 1 && result.Data != null)
            {
                resBusCode = result.Data.BusCode;
                //获取返回的积分前会员等级
                if (!string.IsNullOrEmpty(result.Data.CardTypeID))
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.Code == result.Data.CardTypeID && t.Status == Mall.Enum.Status.Normal);
                    if (memecc != null)
                    {
                        cardTypeID = memecc.ID;
                    }
                }
                res.CardTypeID = cardTypeID;
            }
            else if (result.Code == -1)
            {
                res.DStatus = CodeEnum.TimeOut.GetValue();
                res.Message = result.Message;
            }
            else
            {
                res.DStatus = result.Code;
                res.Message = !string.IsNullOrEmpty(result.Message) ? result.Message : "接口异常，Data为null";
            }

            //成功或者11(风控中心待审核)
            if (resCode == 1)
            {
                try
                {
                    if (isAsynchronous)
                    {
                        await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = mallcard.MallID, UserID = mallcard.UID });
                        //mallcard.SyncTime = DateTime.Now;
                        var currentbonus = (double)((decimal)mallcard.Bonus + (decimal)bonus);
                        if (currentbonus < 0)
                        {
                            currentbonus = 0;
                        }
                        mallcard.Bonus = currentbonus;
                        mallcard.TotalBonus += bonus;
                    }
                    else
                    {
                        //查询实时积分
                        //var bonusresult = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(mallid, MallCardHelper.QueryType.CardNo, mallcard.RefID);
                        var bonusresult = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(new MVip.Contract.Param.QueryMemberParam()
                        {
                            MallID = mallid,
                            QueryType = MVip.Code.Enum.QueryType.CardNo,
                            Query = mallcard.RefID,
                            QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo, Mobile = mallcard.Mobile }
                        });
                        if (bonusresult.Code == 1)
                        {
                            var currentbonus = bonusresult.Data;
                            Mc.ClientUser.Entity.MallCard curmallcard = null;
                            UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                            update = MallCardRepo.Update.Set(x => x.Bonus, currentbonus).Inc(x => x.TotalBonus, bonus).Set("UpdateTime", DateTime.Now);

                            var mallobj = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal);
                            if (mallobj == null)
                            {
                                res.DStatus = CodeEnum.MallNotExistOrNormal.GetValue();
                                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                                return res;
                            }

                            //积分池
                            List<long> listMallIDBonus = new List<long>();
                            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                            {
                                listMallIDBonus = userBusinessBonusPool.IDList;
                            }

                            //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });
                            //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                            //更新本地积分
                            if (listMallIDBonus.Count > 1)
                            {
                                await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                                curmallcard = mallcard;
                                curmallcard.Bonus = currentbonus;
                            }
                            else
                            {
                                curmallcard = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update);
                            }
                            if (curmallcard != null)
                            {
                                mallcard.Bonus = curmallcard.Bonus;
                            }
                            mallcard.Bonus = currentbonus;
                            mallcard.TotalBonus += bonus;
                        }
                    }

                    //成功发发布订阅&&模板推送
                    if (resCode == 1 && resBusCode != 11)
                    {
                        #region 消息及事件推送-crm2.0 Local 走crm事件接口
                        #endregion
                    }
                    //风控11判断
                    else if (resBusCode == 11)
                    {
                        res.DStatus = 11;
                        res.Message = resMessage;

                    }
                    else
                    {
                        res.DStatus = resCode;
                        res.Message = resMessage;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            else if (resCode == -1)
            {
                res.DStatus = CodeEnum.TimeOut.GetValue();
                res.Message = resMessage;
            }
            else
            {
                res.DStatus = resCode;
                res.Message = !string.IsNullOrEmpty(resMessage) ? resMessage : "接口异常，Data为null";
            }
            res.MallCard = mallcard;
            return res;
        }

        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public override async Task<Mc.ClientUser.Service.ContractModel.MallCardSettingResponse> GetMallCardSettingAsync(long mallID)
        {
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse res = new MallCardSettingResponse();
            res.Data = new MallCardSettingCModel();

            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.GetMemberPoolConfigAsync(new MVip.Contract.Param.GetMemberPoolConfigParam
                {
                    MallID = mallID
                });

                if (response.Code == 1)
                {
                    var mallcardsetting = response.Data;
                    res.Data = new MallCardSettingCModel();
                    res.Data.ID = mallcardsetting.ID.ToString();
                    res.Data.MallID = mallID;
                    res.Data.IsCardAutoDegrade = mallcardsetting.IsCardAutoDegrade;
                    res.Data.IsCardAutoUpgrade = mallcardsetting.IsCardAutoUpgrade;
                    res.Data.FiscalStartMonth = mallcardsetting.FiscalStartMonth;

                    res.Data.MallCardOptionsList = new List<MallCardOptionsCModel>();
                    res.Data.MustFieldsList = new List<MallCardFieldsSettingCModel>();
                    res.Data.ProfileFieldsList = new List<MallCardFieldsSettingCModel>();
                    res.Data.RequiredFieldsList = new List<MallCardFieldsSettingCModel>();
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        public override async Task<int> CRMType(long mallID)
        {
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallcardsetting != null)
            {
                return mallcardsetting.CRMType;
            }
            else
            {
                return 4;
            }
        }

        public override async Task<ResponseModel> MergeMember(long mallID, string mobile, Mc.Mall.Entity.User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "")
        {
            ResponseModel res = new ResponseModel();
            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));

            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var mall = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            long myUID = 0;
            if (mallCard != null && !string.IsNullOrEmpty(mallCard.RefID))
            {
                if (long.TryParse(mallCard.RefID, out myUID))
                {

                }
            }

            //是否修改状态-状态为冻结时
            bool isChangeStatus = false;
            if (fileDataDict.ContainsKey("Status") && fileDataDict["Status"] != null)
            {
                int statusValue = 0;
                if (int.TryParse(fileDataDict["Status"].ToString().Trim(), out statusValue))
                {
                    //只能冻结
                    if (statusValue == 0)
                    {
                        isChangeStatus = true;
                    }
                }
            }

            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();

            userinfoDic = Get3rdDic(userInfo, userInfoStr);

            var mergeMemberRequest = new MVip.Contract.Param.MergeMemberParam()
            {
                MallID = mallID,
                UserId = myUID,
                Mobile = mobile,
                UserInfo = userinfoDic
            };

            if (isChangeStatus)
            {
                mergeMemberRequest.BizStatus = "0";
            }

            if (fileDataDict.ContainsKey("CardNO") && !string.IsNullOrWhiteSpace(fileDataDict["CardNO"]))
            {
                mergeMemberRequest.CardNo = fileDataDict["CardNO"];
            }

            var result = await Mc.MallCardHelper.MallCardOutSideHelper.MergeMemberAsync(mergeMemberRequest);
            if (result.Code != 1)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }

            if (result.Data == null)
            {
                res.Code = -1;
                res.Message = "接口异常，Data为null";
                return res;
            }

            var resData = result.Data;
            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == resData.MemberCardTypeID.ToString() && t.Status == Status.Normal);
            if (memberCardConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "“CardLevel”匹配不到会员卡配置;";
                return res;
            }

            //是否修改手机号
            bool isChangeMobile = false;
            //传入的手机号与CRM系统返回的手机号不一致
            if (!string.IsNullOrWhiteSpace(resData.Mobile) && !resData.Mobile.Equals(mobile))
            {
                var userByMobile = await userRepo.GetAsync(x => x.Mobile == resData.Mobile && x.ProjectType == projectConfig.ID && x.Status != Status.Deleted);
                if (userByMobile != null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "CRM返回的手机号在线上已注册";
                    return res;
                }

                isChangeMobile = true;
                mobile = resData.Mobile;
            }

            if (user == null)
            {
                //用户处理   
                user = new Mall.Entity.User()
                {
                    ID = await userRepo.CreateIncIDAsync(),
                    MallID = mallID,
                    MobileVerStatus = string.IsNullOrWhiteSpace(mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                    NickName = !string.IsNullOrEmpty(resData.NickName) ? resData.NickName : ("Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5)),
                    ProjectType = projectConfig.ID,
                    Mobile = mobile,
                    Pwd = fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null ? Common.StrToMd5(fileDataDict["Password"]) : "",
                    BusinessSourceID = 203,
                };

                await userRepo.InsertAsync(user);
            }
            else
            {
                if (isChangeMobile)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Mobile, mobile).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Pwd, Common.StrToMd5(fileDataDict["Password"])).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.NickName, fileDataDict["NickName"]).Set(t => t.UpdateTime, DateTime.Now));
                }
            }

            await Business.UserInfoMapBusinese.MergeMemberUserinfoMap(userInfo, resData.UserInfo);

            if (userInfo.ID == 0)
            {
                userInfo.MallID = mallID;
                userInfo.ProjectType = user.ProjectType;
                userInfo.UID = user.ID;
            }

            if (userInfo.ID > 0)
            {
                userInfo.UpdateTime = DateTime.Now;
                await userInfoRepo.UpdateOneAsync(t => t.ID == userInfo.ID, userInfo);
            }
            else
            {
                await userInfoRepo.InsertAsync(userInfo);
            }

            if (fileDataDict.ContainsKey("OpenID") && !string.IsNullOrWhiteSpace(fileDataDict["OpenID"]))
            {
                var openID = fileDataDict["OpenID"];
                var userSnsInfoHas = await userSNSInfoRepo.GetAsync(t => t.UserID == user.ID && t.MallID == mallID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                if (userSnsInfoHas == null)
                {
                    UserSNSInfo userSnsInfo = new UserSNSInfo()
                    {
                        MallID = mallID,
                        OauthID = openID,
                        ProjectType = projectConfig.ID,
                        SNSEnum = SNSType.WeiXin,
                        UserID = user.ID,
                        UserID_Bac = user.ID,
                    };

                    await userSNSInfoRepo.InsertAsync(userSnsInfo);
                }
                else
                {
                    userSnsInfoHas.OauthID = openID;
                    userSnsInfoHas.UpdateTime = DateTime.Now;
                    //await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallID && t.OauthID == openID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
                    var userSNSInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.OauthID == openID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                    if (userSNSInfoList?.Count > 0)
                    {
                        foreach (var userSNSInfoItem in userSNSInfoList)
                        {
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID,
                                UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, userSNSInfoItem.ID)
                                .Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSnsInfoHas.ID, userSnsInfoHas);
                }
            }

            Status status = Status.Normal;

            if (resData.Status == 1)
            {
                status = Status.Normal;
            }
            else if (resData.Status == 0)
            {
                status = Status.Freezed;
            }
            else if (resData.Status == -1)
            {
                status = Status.Deleted;
            }

            if (mallCard == null)
            {
                if (memberCardConfig != null)
                {
                    Entity.MallCard mallcard = new Entity.MallCard()
                    {
                        Address = userInfo.Address,
                        Birthday = userInfo.Birthday,
                        //Bonus = um.Bonus.HasValue ? um.Bonus.Value : 0,
                        //TotalBonus = um.TotalBonus,
                        Gender = userInfo.Gender,
                        IDNum = userInfo.IDNum,
                        ProjectType = projectConfig.ID,
                        Mobile = mobile,
                        RefID = resData.UserID.ToString(),
                        MallID = mallID,
                        UserName = userInfo.UserName,
                        UID = user.ID,
                        CardNo = resData.CardNO,
                        CardTitle = memberCardConfig.Title,
                        CardTypeID = memberCardConfig.ID,
                        IsBindUser = true,
                        IsBindCard = true,
                        CreateTime = DateTime.Now,
                        ApplyTime = resData.ApplyTime.HasValue ? resData.ApplyTime.Value : DateTime.Now,
                        SourceMallID = resData.MpMallID > 0 ? resData.MpMallID : mallID,
                        BusinessSourceID = 203,
                        //BusinessSourceData = ebTask.ID.ToString()
                        //DataSource = smc.DataSource
                    };

                    await mallCardRepo.InsertAsync(mallcard, writeConcern: WriteConcern.Acknowledged);
                }

            }
            else
            {
                List<MallCard> mallCardList = new List<MallCard>();
                mallCard.Address = userInfo.Address;
                mallCard.Birthday = userInfo.Birthday;
                mallCard.UserName = userInfo.UserName;
                mallCard.CardTypeID = memberCardConfig.ID;
                mallCard.CardTitle = memberCardConfig.Title;
                mallCard.CardNo = resData.CardNO;
                mallCard.UpdateTime = DateTime.Now;
                mallCard.Bonus = resData.Bonus;
                mallCard.CacheBonus = resData.Bonus;
                mallCard.ApplyTime = resData.ApplyTime.HasValue ? resData.ApplyTime.Value : mallCard.ApplyTime;
                mallCard.SourceMallID = resData.MpMallID == 0 ? mallCard.MallID : resData.MpMallID;
                mallCard.SyncTime = DateTime.Now;
                mallCard.Status = status;
                var mallCardCardLevel = (memberCardConfig?.CardLevel ?? Mc.ClientUser.Enum.CardLevel.Level0);
                //积分池
                List<long> listMallIDBonus = new List<long>();
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    listMallIDBonus = userBusinessBonusPool.IDList;
                }
                //会员池
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    mallCardList.Add(mallCard);
                }
                else
                {
                    mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UID });
                }

                if (mallCardList == null || mallCardList.Count == 0)
                {
                    return res;
                }

                //同步会员池会员属性
                var listMallID = mallCardList.Select(t => t.MallID);
                var mcclist = await memberCardConfigRepo.GetListAsync(t => listMallID.Contains(t.MallID.Value) && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
                if (mcclist == null || mcclist.Count == 0)
                {
                    return res;
                }

                foreach (var mallCardItem in mallCardList)
                {
                    var mcConfig = mcclist.FirstOrDefault(t => t.MallID == mallCardItem.MallID && t.CardLevel == mallCardCardLevel);
                    if (mcConfig == null)
                    {
                        continue;
                    }

                    long? logicID = null;
                    if (mallCard.Status != Status.Normal)
                    {
                        logicID = mallCardItem.ID;
                    }

                    UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                    update = MallCardRepo.Update.Set(x => x.Address, mallCard.Address)
                        .Set(t => t.Birthday, mallCard.Birthday)
                        .Set(t => t.UserName, mallCard.UserName)
                        .Set(t => t.CardTypeID, mcConfig.ID)
                        .Set(t => t.CardTitle, mcConfig.Title)
                        .Set(t => t.CardNo, mallCard.CardNo)
                        .Set(t => t.UpdateTime, mallCard.UpdateTime)
                        .Set(t => t.ApplyTime, mallCard.ApplyTime)
                        .Set(t => t.Status, mallCard.Status)
                        .Set(t=>t.LogicID,logicID)
                        .Set(t => t.SyncTime, mallCard.SyncTime);

                    if (listMallIDBonus.Count > 0 && listMallIDBonus.Contains(mallCardItem.MallID))
                    {
                        update = update.Set(t => t.Bonus, mallCard.Bonus)
                        .Set(t => t.CacheBonus, mallCard.CacheBonus);
                    }
                    if (isChangeMobile)
                    {
                        update = update.Set(t => t.Mobile, mobile);
                    }

                    await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallCardItem.ID, update);
                    if (isChangeStatus && mallCard.Status == Status.Freezed)
                    {
                        await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                        {
                            Remark = "会员工具冻结",
                            TableKeyID = mallCardItem.ID,
                            MallID = mallCardItem.MallID,
                            CreateTime = DateTime.Now,
                            UpdateStatus = Status.Freezed,
                            UserUpdateStatusType = Mc.Mall.Enum.UserUpdateStatusType.MallCard,
                            Desc = ""
                        });
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 调整等级-会员工具使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="CardCode">会员卡Code</param>
        /// <param name="adjustmentWay">调整方式（0:不限制；1:只升级；2:只降级；）</param>
        /// <returns></returns>
        public override async Task<ResponseModel> UpdateMemberLevel(long mallID, MallCard mallCard, string cardCode, int adjustmentWay, long updatorID, string updator)
        {
            ResponseModel res = new ResponseModel();
            if (mallCard == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));

            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == cardCode && t.Status == Mall.Enum.Status.Normal);
            if (memberCardConfig == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            var curMemberCard = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.ID == mallCard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);
            if (curMemberCard == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            long cardTypeID = 0;
            if (!long.TryParse(cardCode, out cardTypeID))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "CRM会员卡样ID转换失败";
                return res;
            }

            long myUID = 0;
            if (!long.TryParse(mallCard.RefID, out myUID))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "CRM用户ID转换失败";
                return res;
            }

            var response = await Mc.MallCardHelper.MallCardOutSideHelper.UpdateMemberCardLevelAsync(new MVip.Contract.Param.UpdateMemberCardLevelParam() { MallID = mallID, UserId = myUID, PositionMemberCardConfigId = cardTypeID, Type = adjustmentWay,operateId=updatorID,@operator=updator });
            if (response.Code != 1)
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }

            await base.UpdateGroupMallCardLevel(mallCard, memberCardConfig, curMemberCard);
            return res;
        }

        #region 获取升降级规则列表(新版)
        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public override async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(long mallID, long userID)
        {
            NewGradeChangeRuleResponse res = new NewGradeChangeRuleResponse();
            res.Data = new List<NewGradeChangeRuleCModel>();

            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal, t => new { t.ID, t.Title, t.CardLevel, t.Code });
            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.GetGradeChangeRuleV3ListAsync(new MVip.Contract.Param.GetGradeChangeRuleV3ListParam
                {
                    MallID = mallID
                });

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null || response.Data.Count == 0)
                {
                    return res;
                }

                foreach (var item in response.Data)
                {
                    var cardcurr = cardconfiglist.Where(s => s.Code == item.CurrentMemberCardConfigID.ToString()).FirstOrDefault();
                    var cardposi = cardconfiglist.Where(s => s.Code == item.PositionMemberCardConfigID.ToString()).FirstOrDefault();
                    res.Data.Add(new NewGradeChangeRuleCModel()
                    {
                        CurrentMemberCardConfigID = cardcurr != null ? cardcurr.ID : 0,
                        GradeType = (GradeType)item.GradeType,
                        MallID = mallID,
                        PositionMemberCardConfigID = cardposi != null ? cardposi.ID : 0,
                        CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                        PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                        PositionCardLevel = cardposi != null ? cardposi.CardLevel : 0,
                        GradeConditionList = GetNewGradeConditionData(item.GradeConditionList, (GradeType)item.GradeType)
                    });
                }
            }
            catch (Exception)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        private static List<NewGradeCondition> GetNewGradeConditionData(List<GradeConditionV3Model> conditionList, GradeType gradeType)
        {
            List<NewGradeCondition> gradeConditionList = new List<NewGradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                if (gradeType == GradeType.Degrade && t.DeGradeTimeCondition == (int)DeGradeTimeCondition.CurrentTotalYear)
                {
                    var myGradeTimeYearCondition = (GradeYearCondition)t.GradeTimeYearCondition;
                    var myCustomNumber = t.CustomNumber;
                    switch (myGradeTimeYearCondition)
                    {
                        case GradeYearCondition.OneYear:
                        case GradeYearCondition.TwoYear:
                        case GradeYearCondition.ThreeYear:
                        case GradeYearCondition.FourYear:
                        case GradeYearCondition.FiveYear:
                            myCustomNumber = t.GradeTimeYearCondition;
                            myGradeTimeYearCondition = (GradeYearCondition)t.GradeTimeYearCondition;
                            break;
                        case GradeYearCondition.ThreeMonth:
                            myCustomNumber = 3;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                        case GradeYearCondition.SixMonth:
                            myCustomNumber = 6;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                        case GradeYearCondition.NineMonth:
                            myCustomNumber = 9;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                    }

                    gradeConditionList.Add(new NewGradeCondition()
                    {
                        DeGradeTimeCondition = (DeGradeTimeCondition)t.DeGradeTimeCondition,
                        DeGradeCondition = (DeGradeCondition)t.DeGradeCondition,
                        UpGradeTimeCondition = (UpGradeTimeCondition)t.UpGradeTimeCondition,
                        UpGradeCondition = (UpGradeCondition)t.UpGradeCondition,
                        ConditionValue = t.ConditionValue,
                        GradeTimeYearCondition = myGradeTimeYearCondition,
                        CustomNumber = myCustomNumber,
                        ShopList = t.ShopList,
                    });
                }
                else
                {
                    gradeConditionList.Add(new NewGradeCondition()
                    {
                        DeGradeTimeCondition = (DeGradeTimeCondition)t.DeGradeTimeCondition,
                        DeGradeCondition = (DeGradeCondition)t.DeGradeCondition,
                        UpGradeTimeCondition = (UpGradeTimeCondition)t.UpGradeTimeCondition,
                        UpGradeCondition = (UpGradeCondition)t.UpGradeCondition,
                        ConditionValue = t.ConditionValue,
                        GradeTimeYearCondition = (GradeYearCondition)t.GradeTimeYearCondition,
                        ShopList = t.ShopList,
                    });
                }
            });

            return gradeConditionList;
        }
        #endregion

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public override async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();
            res.Data = new MallCardPreDeConditionModel();
            res.Data.MallCardPreDeDetailList = new List<Service.ContractModel.MallCardPreDeDetailModel>();
            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.QueryMemberDemotionConditionV3Async(new MVip.Contract.Param.MemberDemotionConditionParam()
                {
                    MallID = mallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = refID }
                });


                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null || response.Data.UserID == 0)
                {
                    return res;
                }

                res.Data.UserID = userID;
                res.Data.CardNo = response.Data.CardNo;
                res.Data.Mobile = response.Data.Mobile;
                long gradeChangeRuleID = 0;
                if (long.TryParse(response.Data.GradeChangeRuleID, out gradeChangeRuleID))
                {

                }
                res.Data.GradeChangeRuleID = gradeChangeRuleID;
                res.Data.ConditionValue = response.Data.ConditionValue;
                res.Data.MallCardConditionValue = response.Data.MallCardConditionValue;
                res.Data.DeGradeCondition = (DeGradeCondition)response.Data.DeGradeCondition;
                res.Data.StartTime = response.Data.StartTime.HasValue ? response.Data.StartTime.Value : DateTime.MinValue;
                res.Data.EndTime = response.Data.EndTime.HasValue ? response.Data.EndTime.Value : DateTime.MinValue;
                res.Data.RunTime = response.Data.RunTime.HasValue ? response.Data.RunTime.Value : DateTime.MinValue;
                res.Data.IsDe = response.Data.IsDe;
                res.Data.Remark = response.Data.Remark;
                res.Data.GradingPlannedSpeed = response.Data.GradingPlannedSpeed;

                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                MemberCardConfig afterMemberCardConfig = null;
                if (!string.IsNullOrEmpty(response.Data.CardTypeAfterID))
                {
                    afterMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeAfterID);
                }
                MemberCardConfig beforeMemberCardConfig = null;
                if (!string.IsNullOrEmpty(response.Data.CardTypeBeforeID))
                {
                    beforeMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeBeforeID);
                }


                res.Data.CardTypeAfterID = afterMemberCardConfig != null ? afterMemberCardConfig.ID : 0;
                res.Data.TitleAfter = afterMemberCardConfig != null ? afterMemberCardConfig.Title : "";
                res.Data.CardTypeBeforeID = beforeMemberCardConfig != null ? beforeMemberCardConfig.ID : 0;
                res.Data.TitleBefore = beforeMemberCardConfig != null ? beforeMemberCardConfig.Title : "";

                if (response.Data.MallCardPreDeDetailList?.Count > 0)
                {
                    //ModelConverter.ConvertObject<List<MVip.Contract.Model.MallCardPreDeDetailModel>, List<Service.ContractModel.MallCardPreDeDetailModel>>(response.Data.MallCardPreDeDetailList);
                    foreach (var deDetail in response.Data.MallCardPreDeDetailList)
                    {
                        Service.ContractModel.MallCardPreDeDetailModel deDetailModel = new Service.ContractModel.MallCardPreDeDetailModel();
                        deDetailModel.GradeChangeRuleID = deDetail.GradeChangeRuleID;
                        deDetailModel.ConditionValue = deDetail.ConditionValue;
                        deDetailModel.MallCardConditionValue = deDetail.MallCardConditionValue;
                        deDetailModel.DeGradeTimeCondition = (DeGradeTimeCondition)deDetail.DeGradeTimeCondition;
                        deDetailModel.DeGradeCondition = (DeGradeCondition)deDetail.DeGradeCondition;
                        deDetailModel.GradeTimeYearCondition = (GradeYearCondition)deDetail.GradeTimeYearCondition;
                        deDetailModel.StartTime = deDetail.StartTime.HasValue ? deDetail.StartTime.Value : DateTime.MinValue;
                        deDetailModel.EndTime = deDetail.EndTime.HasValue ? deDetail.EndTime.Value : DateTime.MinValue;
                        deDetailModel.RunTime = deDetail.RunTime.HasValue ? deDetail.RunTime.Value : DateTime.MinValue;
                        deDetailModel.IsDe = deDetail.IsDe;
                        deDetailModel.Remark = deDetail.Remark;
                        deDetailModel.GradingPlannedSpeed = deDetail.GradingPlannedSpeed;
                        deDetailModel.CustomNumber = deDetail.CustomNumber;

                        MemberCardConfig afterMemberCardConfig1 = null;
                        if (!string.IsNullOrEmpty(deDetail.CardTypeAfterID))
                        {
                            afterMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeAfterID);
                        }
                        MemberCardConfig beforeMemberCardConfig1 = null;
                        if (!string.IsNullOrEmpty(deDetail.CardTypeBeforeID))
                        {
                            beforeMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeBeforeID);
                        }

                        deDetailModel.CardTypeAfterID = afterMemberCardConfig1 != null ? afterMemberCardConfig1.ID : 0;
                        deDetailModel.TitleAfter = afterMemberCardConfig1 != null ? afterMemberCardConfig1.Title : "";
                        deDetailModel.CardTypeBeforeID = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.ID : 0;
                        deDetailModel.TitleBefore = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.Title : "";

                        res.Data.MallCardPreDeDetailList.Add(deDetailModel);
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 积分回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.IsBindUser == true && t.UID == request.UserID);
            if (mallcard == null)
            {
                res.Code = -1;
                res.Message = "mallcoo会员不存在";
                return res;
            }
            BonusAction? rollbcBonusAction = GetRollBackBonusAction(request.BonusAction);
            if (!rollbcBonusAction.HasValue)
            {
                res.Code = -1;
                res.Message = "当前积分类型不支持回滚";
                return res;
            }
            var bac = (MVip.Code.Enum.BonusAction)ThirdCRMBonusAction(request.BonusAction);
            var rollbackres = await MallCardHelper.MallCardOutSideHelper.MemberBonusRollBackAsync(new MVip.Contract.Param.BonusRollBackParam()
            {
                MallID = request.MallID,
                BonusAction = bac,
                RefID = request.RefID,
                RollBackRefID = request.RollBackRefID,
                //UserID = mallcard.UID,
                CardNo = mallcard.RefID,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
                Bonus = request.Bonus,
                Reason = request.Reason,
                Remark = request.Other
            });
            if (rollbackres.Data != null)
            {
                res.Data = new ModifyVipBonusRevokeModel();
                res.Data.GetBonus = rollbackres.Data.GetBonus;
                res.Data.RollBackBonusAction = rollbcBonusAction;
                res.Data.Bonus = rollbackres.Data.Bonus;
                //res.Data.GetBonus = -request.Bonus;
                res.Data.MallCardID = mallcard.ID;
                res.Data.CardNo = mallcard.CardNo;
                res.Data.Mobile = mallcard.Mobile;
                res.Data.MallCardRefID = mallcard.RefID;
            }

            res.Code = rollbackres.Code;
            res.Message = rollbackres.Message;
            return res;
        }

        public override async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(long mallID, long userID)
        {
            GradeChangeRuleV2CModelResponse res = new GradeChangeRuleV2CModelResponse();
            res.Data = new List<GradeChangeRuleV2CModel>();

            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal, t => new { t.ID, t.Title, t.CardLevel, t.Code });

            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.GetGradeChangeRuleV2ListAsync(new MVip.Contract.Param.GetGradeChangeRuleV2ListParam
                {
                    MallID = mallID
                });
                if (response.Code == 1)
                {
                    var list = response.Data;
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            var cardcurr = cardconfiglist.Where(s => s.Code == item.CurrentMemberCardConfigID.ToString()).FirstOrDefault();
                            var cardposi = cardconfiglist.Where(s => s.Code == item.PositionMemberCardConfigID.ToString()).FirstOrDefault();
                            res.Data.Add(new GradeChangeRuleV2CModel()
                            {
                                CurrentMemberCardConfigID = cardcurr != null ? cardcurr.ID : 0,
                                GradeType = (GradeType)item.GradeType,
                                MallID = item.ProjectId,
                                PositionMemberCardConfigID = cardposi != null ? cardposi.ID : 0,
                                CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                                PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                                PositionCardLevel = cardposi != null ? cardposi.CardLevel : 0,
                                GradeConditionList = GetGradeConditionData(item.GradeConditionList)
                            });
                        }
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }
            return res;
        }
    }
}
