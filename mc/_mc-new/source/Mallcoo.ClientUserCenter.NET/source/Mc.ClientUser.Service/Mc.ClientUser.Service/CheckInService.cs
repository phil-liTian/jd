using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;

using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Mc.Mall.Entity;
using MongoDB.Repository;
using Mc.ClientUser.Business.BonusTacticCenter.Tactics;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Lottery.Enum;
using MongoDB.Driver;
using Status = Mc.Mall.Enum.Status;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Business.MQPublish;
using Mc.CouponCenter.Enum;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 签到服务
    /// </summary>
    public static class CheckinService
    {
        #region 仓储
        private static CheckinRepo checkinRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRepo>();
            }
        }

        private static CheckinActivityStatisticsRepo checkinActivityStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityStatisticsRepo>();
            }
        }

        private static CheckinActivityRepo checkinActivityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityRepo>();
            }
        }

        private static CheckinStatisticsRepo checkinStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinStatisticsRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        private static CheckinRewardRepo checkinRewardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRewardRepo>();
            }
        }

        private static UserCouponRepo userCouponRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserCouponRepo>();
            }
        }

        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static CheckinUniqueIndexRepo checkinUniqueIndexRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinUniqueIndexRepo>();
            }
        }
        private static CheckinRecordRepo checkinRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRecordRepo>();
            }
        }
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static GroupCheckinRepo groupCheckinRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupCheckinRepo>();
            }
        }
        private static GroupCheckinUniqueIndexRepo groupCheckinUniqueIndexRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupCheckinUniqueIndexRepo>();
            }
        }
        private static CheckInWecomRecordRepo checkInWecomRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckInWecomRecordRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 签到规则基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetCheckinRuleBasicInfoResponse> GetCheckinRuleBasicInfo(GetCheckinRuleBasicInfoRequest request)
        {
            var result = new GetCheckinRuleBasicInfoResponse
            {
                Data = new GetCheckinRuleBasicInfo()
            };
            if (request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var now = DateTime.Now;
            var checkinActivity = await checkinActivityRepo.GetAsync(t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal);
            if (checkinActivity == null)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = CodeEnum.DataIsNull.GetDesc();
                return result;
            }

            result.Code = CodeEnum.Success.GetValue();
            result.Message = string.Empty;
            result.Data.CheckinRewardRuleType = checkinActivity.CheckinRewardRuleType;
            result.Data.IsOpenCheckinForPosition = checkinActivity.IsOpenCheckinForPosition;
            result.Data.PositionAreaLimit = checkinActivity.PositionAreaLimit;
            result.Data.IsOpenCheckinForWecom = checkinActivity.IsOpenCheckinForWecom;
            result.Data.WecomConfigInfo = ModelConverter.ConvertObject<WecomConfigInfo, CheckInWecomConfigInfoVM > (checkinActivity.WecomConfigInfo);

            return result;
        }

        /// <summary>
        /// 签到前验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckInBeforeResponse> CheckInBefore(CheckInBeforeRequest request)
        {
            var res = new CheckInBeforeResponse();
            res.Data = new CheckInBefore();
            if (request.IsParamsError())
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            #region { 当前的签到匹配到的活动规则验证 }
            var now = DateTime.Now;
            var checkact = await checkinActivityRepo.GetAsync(
                filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal,
                sortExp: t => t.EffectTime,
                readPreference: ReadPreference.PrimaryPreferred);

            if (checkact == null)
            {
                res.Code = CodeEnum.InvalidCheckInRule.GetValue();
                res.Message = CodeEnum.InvalidCheckInRule.GetDesc();
                return res;
            }
            #endregion

            #region { 验证用户信息 }
            var user = await userRepo.GetAsync(t => t.ID == request.UID);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            #endregion

            res.Data.IsOpenCheckin = checkact.IsOpenCheckin;
            res.Data.IsOpenCheckinForGroup = checkact.IsOpenCheckinForGroup;
            res.Data.IsOpenMemberCard = checkact.IsOpenMemberCard;
            res.Data.GroupTips = checkact.GroupTips;
            res.Data.IsOpenCheckinForPosition = checkact.IsOpenCheckinForPosition;
            res.Data.PositionAreaLimit = checkact.PositionAreaLimit;

            res.Data.IsOpenCheckinForWecom = checkact.IsOpenCheckinForWecom;
            res.Data.WecomConfigInfo = ModelConverter.ConvertObject<WecomConfigInfo, CheckInWecomConfigInfoVM>(checkact.WecomConfigInfo);


            #region {验证会员卡}
            //验证会员卡&&开启会员卡验证
            if (request.IsCheckMemberCard && checkact.IsOpenMemberCard)
            {
                List<string> memberCardListStr = new List<string>();
                //猫酷标准会员检查是否通过
                bool isMCMemberPass = true;
                //付费会员检查是否通过
                bool isMemberProPass = true;
                if (checkact.MemberCardList?.Count > 0)
                {
                    memberCardListStr.AddRange(checkact.MemberCardList.Select(t => t.Name));
                    res.Data.MemberCardList = ModelConverter.ConvertObject<List<MemberCardTypeObj>, List<MemberCardTypeObjModel>>(checkact.MemberCardList);
                }

                if (checkact.MemberProCardLevelList?.Count > 0)
                {
                    memberCardListStr.AddRange(checkact.MemberProCardLevelList.Select(t => t.Name));
                    res.Data.MemberProCardLevelList = ModelConverter.ConvertObject<List<MemberCardTypeObj>, List<MemberCardTypeObjModel>>(checkact.MemberProCardLevelList);
                }

                if (memberCardListStr?.Count > 0)
                {
                    res.Data.MemberCardListStr = string.Join("，", memberCardListStr.ToArray());
                }

                //会员验证
                if (checkact.MemberCardList?.Count > 0 && mallcard.CardTypeID.HasValue)
                {
                    if (!checkact.MemberCardList.Exists(t => t.ID == mallcard.CardTypeID.Value))
                    {
                        isMCMemberPass = false;
                    }
                }
                else
                {
                    isMCMemberPass = false;
                }
                //付费会员验证
                if (checkact.MemberProCardLevelList?.Count > 0)
                {
                    var proRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = user.ID
                    });

                    if (proRes.Code != 1)
                    {
                        res.Code = proRes.Code;
                        res.Message = proRes.Message;
                        return res;
                    }
                    if (proRes.Data == null || (proRes.Data != null && (proRes.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect || !checkact.MemberProCardLevelList.Exists(t => t.ID == proRes.Data.CardLevelID))))
                    {
                        isMemberProPass = false;
                    }
                }
                else
                {
                    isMemberProPass = false;
                }

                ///当前用户会员卡不存在可参与签到的会员卡中(猫酷标准会员&&付费会员)
                if (!isMCMemberPass && !isMemberProPass)
                {
                    res.Code = CheckInCodeEnum.CurMemberCardNoCheckin.GetValue();
                    res.Message = CheckInCodeEnum.CurMemberCardNoCheckin.GetDesc();
                    return res;
                }
            }
            #endregion
            #region { 是否已签到验证 }
            if (checkact.IsOpenCheckin)
            {
                var mall = await mallRepo.GetAsync(x => x.ID == request.MallID);
                if (mall != null)
                {
                    res.Data.GroupID = mall.GroupID ?? 0;
                    res.Data.GroupName = mall.GroupName;
                    res.Data.MallID = mall.ID;
                    res.Data.MallName = mall.Name;

                    #region { 判断当前商场是否已签到 }
                    //签到
                    var checkin = ModelConverter.ConvertObject<CheckInBeforeRequest, Checkin>(request);
                    //判断当天是否已经签到
                    var unID = $"{checkin.MallID.ToString()}{checkin.UID.ToString()}{checkin.MillisecondsTime.ToString()}";
                    var ckui = await checkinUniqueIndexRepo.GetAsync(t => t.ID == unID, readPreference: ReadPreference.PrimaryPreferred);
                    if (ckui != null)
                    {
                        res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                        res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                        res.Data.IsCheckIn = true;
                        res.Data.IsCheckInForGroup = checkact.IsOpenCheckinForGroup;
                        return res;
                    }
                    var checkinhistory = await checkinRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.MillisecondsTime >= checkin.MillisecondsTime);
                    if (checkinhistory != null)
                    {
                        res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                        res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                        res.Data.IsCheckIn = true;
                        res.Data.IsCheckInForGroup = checkact.IsOpenCheckinForGroup;
                        return res;
                    }
                    #endregion

                    #region { 判断当前集团其他商场是否有签到 }
                    if (checkact.IsOpenCheckinForGroup && mall.GroupID.HasValue)
                    {
                        //签到
                        var groupCheckin = ModelConverter.ConvertObject<CheckInBeforeRequest, GroupCheckin>(request);

                        groupCheckin.GroupID = mall.GroupID.Value;
                        groupCheckin.UniqueIndex = $"{mall.GroupID.ToString()}{groupCheckin.UID.ToString()}{groupCheckin.MillisecondsTime.ToString()}";

                        #region { 集团签到判断 }
                        //var groupChecinUniqueIndex = await groupCheckinUniqueIndexRepo.GetAsync(t => t.ID == groupCheckin.UniqueIndex, readPreference: ReadPreference.PrimaryPreferred);
                        //if (groupChecinUniqueIndex != null)
                        //{
                        //    res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                        //    res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                        //    res.Data.IsCheckInForGroup = true;
                        //    return res;
                        //}
                        var groupCheckinhistory = await groupCheckinRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UID == request.UID && t.MillisecondsTime >= checkin.MillisecondsTime);
                        if (groupCheckinhistory != null)
                        {
                            var checkinMall = await mallRepo.GetAsync(x => x.ID == groupCheckinhistory.MallID);
                            if (checkinMall != null)
                            {
                                res.Data.MallID = checkinMall.ID;
                                res.Data.MallName = checkinMall.Name;
                            }
                            res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                            res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                            res.Data.IsCheckInForGroup = true;
                            return res;
                        }
                        #endregion
                    }
                    #endregion
                }
            }
            #endregion

            #region { 验证是否已关注企微二维码 }
            if (checkact.IsOpenCheckinForWecom)
            {
                res.Data.IsFollowedUserForWecom = await IsFollowedUserForWecomAsync(request, checkact.WecomConfigInfo);
            }
            #endregion

            return res;
        }

        /// <summary>
        /// 查询用户是否已关注企微二维码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="wecomConfigInfo"></param>
        /// <returns></returns>
        private static async Task<bool> IsFollowedUserForWecomAsync(CheckInBeforeRequest request, WecomConfigInfo wecomConfigInfo)
        {
            if (wecomConfigInfo.SupportMulti)
            {
                // 查询用户是否已关注【最新】企微二维码
                return await checkInWecomRecordRepo.IsFollowedAsync(request.UID, request.MallID, wecomConfigInfo.ConfigID);
            }

            // 查询用户是否已关注企微二维码
            return await checkInWecomRecordRepo.IsFollowedAsync(request.UID, request.MallID);
        }

        /// <summary>
        /// 计算两个地理坐标点之间的距离（单位：公里）
        /// 使用Haversine公式计算球面距离
        /// </summary>
        /// <param name="lat1">第一个点的纬度</param>
        /// <param name="lng1">第一个点的经度</param>
        /// <param name="lat2">第二个点的纬度</param>
        /// <param name="lng2">第二个点的经度</param>
        /// <returns>距离（公里）</returns>
        public static double GetDistance(double lat1, double lng1, double lat2, double lng2)
        {
            var radLat1 = (lat1 * Math.PI) / 180.0;
            var radLat2 = (lat2 * Math.PI) / 180.0;
            var a = radLat1 - radLat2;
            var b = (lng1 * Math.PI) / 180.0 - (lng2 * Math.PI) / 180.0;
            var s = 2 * Math.Asin(Math.Sqrt(Math.Pow(Math.Sin(a / 2), 2) + Math.Cos(radLat1) * Math.Cos(radLat2) * Math.Pow(Math.Sin(b / 2), 2)));
            s = s * 6378.137; // EARTH_RADIUS;
            s = Math.Round(s * 10000) / 10000;
            return s;
        }

        /// <summary>
        /// 签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckInResponse> CheckIn(CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();
            if (request.UID == 0 || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //签到
            var checkin = ModelConverter.ConvertObject<CheckInRequest, Checkin>(request);
            //获取当前的签到匹配到的活动规则
            var now = checkin.CheckinTime;
            var checkact = await checkinActivityRepo.GetAsync(filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: t => t.EffectTime, readPreference: ReadPreference.PrimaryPreferred);
            if (checkact == null)
            {
                res.Code = CodeEnum.InvalidCheckInRule.GetValue();
                res.Message = CodeEnum.InvalidCheckInRule.GetDesc();
                return res;
            }
            var user = await userRepo.GetAsync(t => t.ID == request.UID);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            string title = string.Format("你今日已签到1次");
            string msg = "";
            string notice = "注：每日签到时间计算周期为 0:00:00-23:59:59";

            #region { 验证会员卡 }
            //验证会员卡&&开启会员卡验证
            if (checkact.IsOpenMemberCard)
            {
                var memberCardListStr = new List<string>();
                //猫酷标准会员检查是否通过
                bool isMCMemberPass = true;
                //付费会员检查是否通过
                bool isMemberProPass = true;
                if (checkact.MemberCardList?.Count > 0)
                {
                    memberCardListStr.AddRange(checkact.MemberCardList.Select(t => t.Name));
                }

                if (checkact.MemberProCardLevelList?.Count > 0)
                {
                    memberCardListStr.AddRange(checkact.MemberProCardLevelList.Select(t => t.Name));
                }

                //会员验证
                if (checkact.MemberCardList?.Count > 0 && mallcard.CardTypeID.HasValue)
                {
                    if (!checkact.MemberCardList.Exists(t => t.ID == mallcard.CardTypeID.Value))
                    {
                        isMCMemberPass = false;
                    }
                }
                else
                {
                    isMCMemberPass = false;
                }
                //付费会员验证
                if (checkact.MemberProCardLevelList?.Count > 0)
                {
                    var proRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = user.ID
                    });

                    if (proRes.Code != 1)
                    {
                        res.Code = proRes.Code;
                        res.Message = proRes.Message;
                        return res;
                    }
                    if (proRes.Data == null || (proRes.Data != null && (proRes.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect || !checkact.MemberProCardLevelList.Exists(t => t.ID == proRes.Data.CardLevelID))))
                    {
                        isMemberProPass = false;
                    }
                }
                else
                {
                    isMemberProPass = false;
                }

                ///当前用户会员卡不存在可参与签到的会员卡中(猫酷标准会员&&付费会员)
                if (!isMCMemberPass && !isMemberProPass)
                {
                    res.Code = CheckInCodeEnum.CurMemberCardNoCheckin.GetValue();
                    res.Message = CheckInCodeEnum.CurMemberCardNoCheckin.GetDesc();
                    return res;
                }
            }
            #endregion

            #region { 验证签到范围 }
            if (checkact.IsOpenCheckinForPosition && request.InMall == 2)
            {
                var mall = await mallRepo.GetAsync(x => x.ID == request.MallID);
                if (mall != null && mall.Location != null)
                {
                    var distance = GetDistance(request.Latitude, request.Longitude, mall.Location.latitude, mall.Location.longitude);
                    if (distance > checkact.PositionAreaLimit)
                    {
                        res.Code = CheckInCodeEnum.CheckinPositionAreaDisabled.GetValue();
                        res.Message = "抱歉，您当前不在签到定位范围内，详情请咨询商场客服。";
                        return res;
                    }
                }
            }
            if (request.InMall == 2)
            {
                request.InMall = 0; // 新增标识的值，仅供后端处理地理位置计算，判断后即还原为原默认值0（后续的发布事件会使用到该字段）
            }
            #endregion

            //判断当天是否已经签到
            string unID = checkin.MallID + checkin.UID.ToString() + checkin.MillisecondsTime.ToString();


            var ckui = await checkinUniqueIndexRepo.GetAsync(t => t.ID == unID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (ckui != null)
            {
                res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                res.Data.IsCheckIn = false;
                res.Data.Msg = "你今日已签到过了，明天再来吧";
                res.Data.Notice = notice;
                res.Data.Title = "签到";
                res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
                res.Data.NickName = user.NickName;
                res.Data.Mobile = user.Mobile;
                return res;
            }
            var checkinhistory = await checkinRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.MillisecondsTime >= checkin.MillisecondsTime);
            if (checkinhistory != null)
            {
                res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                res.Data.IsCheckIn = false;
                res.Data.Msg = "你今日已签到过了，明天再来吧";
                res.Data.Notice = notice;
                res.Data.Title = "签到";
                res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
                res.Data.NickName = user.NickName;
                res.Data.Mobile = user.Mobile;
                return res;
            }

            #region { 集团签到 }
            if (checkact.IsOpenCheckinForGroup)
            {
                //签到
                var groupCheckin = ModelConverter.ConvertObject<CheckInRequest, GroupCheckin>(request);
                var mall = await mallRepo.GetAsync(x => x.ID == request.MallID);
                if (mall != null && mall.GroupID.HasValue)
                {
                    groupCheckin.GroupID = mall.GroupID.Value;
                    groupCheckin.UniqueIndex = $"{mall.GroupID.ToString()}{groupCheckin.UID.ToString()}{groupCheckin.MillisecondsTime.ToString()}";

                    #region { 集团签到判断 }
                    var groupChecinUniqueIndex = await groupCheckinUniqueIndexRepo.GetAsync(t => t.ID == groupCheckin.UniqueIndex, readPreference: ReadPreference.PrimaryPreferred);
                    if (groupChecinUniqueIndex != null)
                    {
                        res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                        res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                        res.Data.IsCheckIn = false;
                        res.Data.Msg = $"抱歉，该集团商场不支持多次签到，已签到商场：{mall.Name}";
                        res.Data.Notice = notice;
                        res.Data.Title = "签到";
                        res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
                        res.Data.NickName = user.NickName;
                        res.Data.Mobile = user.Mobile;
                        return res;
                    }
                    var groupCheckinhistory = await groupCheckinRepo.GetAsync(t => t.GroupID == request.MallID && t.UID == request.UID && t.MillisecondsTime >= checkin.MillisecondsTime);
                    if (groupCheckinhistory != null)
                    {
                        res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                        res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                        res.Data.IsCheckIn = false;
                        res.Data.Msg = $"抱歉，该集团商场不支持多次签到，已签到商场：{mall.Name}";
                        res.Data.Notice = notice;
                        res.Data.Title = "签到";
                        res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
                        res.Data.NickName = user.NickName;
                        res.Data.Mobile = user.Mobile;
                        return res;
                    }
                    #endregion

                    #region { 集团签到写入 }
                    try
                    {
                        await groupCheckinUniqueIndexRepo.InsertAsync(new Entity.CheckIn.GroupCheckinUniqueIndex()
                        {
                            ID = groupCheckin.UniqueIndex
                        }, writeConcern: WriteConcern.Acknowledged);
                    }
                    catch
                    {
                        res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                        res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                        res.Data.IsCheckIn = false;
                        res.Data.Msg = $"抱歉，该集团商场不支持多次签到，已签到商场：{mall.Name}";
                        res.Data.Notice = notice;
                        res.Data.Title = "签到";
                        res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
                        res.Data.NickName = user.NickName;
                        res.Data.Mobile = user.Mobile;
                        return res;
                    }
                    await groupCheckinRepo.InsertAsync(groupCheckin);
                    #endregion
                }
            }
            #endregion

            try
            {
                await checkinUniqueIndexRepo.InsertAsync(new Entity.CheckIn.CheckinUniqueIndex() { ID = unID }, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
            catch
            {
                res.Code = CheckInCodeEnum.HasCheckinToday.GetValue();
                res.Message = CheckInCodeEnum.HasCheckinToday.GetDesc();
                res.Data.IsCheckIn = false;
                res.Data.Msg = "你今日已签到过了，明天再来吧";
                res.Data.Notice = notice;
                res.Data.Title = "签到";
                res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
                res.Data.NickName = user.NickName;
                res.Data.Mobile = user.Mobile;
                return res;
            }
            checkin.UniqueIndex = unID;
            await checkinRepo.InsertAsync(checkin);

            #region 签到成功发布订阅
            ClientUser.MQ.Model.MQCheckin mqCheckin = new MQ.Model.MQCheckin()
            {
                UID = user.ID,
                MallID = request.MallID,
                CardNo = mallcard.CardNo,
                Mobile = user.Mobile,
                CheckinTime = checkin.CheckinTime,
                InMall = request.InMall,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                X = request.X,
                Y = request.Y
            };

            try
            {
                CheckInPub.Pub(mqCheckin);
                //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqCheckin), "usertopic.checkin." + mqCheckin.MallID, "usertopic");
            }
            catch { }
            #endregion
            //签到统计
            await checkinStatisticsRepo.UpdateStatistics(checkin);

            //签到奖励

            var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(request.MallID, BonusAction.SignIn);
            BonusTacticContext context = new BonusTacticContext(super);
            var result = await context.BonusTactic(request.MallID, 0, request.UID, BonusAction.SignIn, checkin.ID.ToString(), 0, 0, "", null, "");

            if (result.Code == 1)
            {//积分成功
                msg = string.Format("签到成功，奖励{0}积分", result.Data.GetBonus);
                res.Data.IsGiveSucess = true;
            }
            else
            { //积分失败
                msg = string.Format("签到成功，{0},无法获取积分", result.Message);
                res.Data.IsGiveSucess = false;
            }

            ////获取当前的签到匹配到的活动规则
            //var now = DateTime.Now;
            //var checkact = await checkinActivityRepo.GetAsync(filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: t => t.EffectTime);
            var checkInDay = 0;
            if (checkact != null)
            {
                //用户签到数据统计
                var checkinacstat = await checkinActivityStatisticsRepo.GetAsync(t => t.UID == checkin.UID && t.MallID == checkin.MallID);
                if (checkinacstat == null)
                {
                    checkinacstat = new CheckinActivityStatistics()
                    {
                        UID = request.UID,
                        MallID = request.MallID,
                        CheckinDays = 1,
                        //CheckinBonusSum = result.Data.GetBonus

                    };
                    if (result.Code == 1)
                    {
                        checkinacstat.CheckinBonusSum += result.Data.GetBonus;
                    }
                    await checkinActivityStatisticsRepo.InsertAsync(checkinacstat, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    // 重新计算奖励天数
                    checkinacstat.CheckinDays = CheckInTac.RecalculateCheckinDays(now, checkact, checkinacstat);
                    if (result.Code == 1)
                    {
                        checkinacstat.CheckinBonusSum += result.Data.GetBonus;
                    }
                    checkinacstat.LastUpdateTime = now;
                    await checkinActivityStatisticsRepo.UpdateOneAsync(t => t.ID == checkinacstat.ID, checkinacstat, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }

                checkInDay = checkinacstat.CheckinDays;
                //签到记录
                CheckInRecord checkinrecord = new CheckInRecord()
                {
                    CheckInID = checkin.ID,
                    CardNo = mallcard.CardNo,
                    CardVoucherID = result.Data.CouponRuleID,
                    CouponRewardTitle = result.Data.CouponRewardTitle,
                    CouponCount = "1",
                    CheckinTime = checkin.CheckinTime,
                    ContinuousDayCount = checkinacstat.CheckinDays,
                    GetStatus = 3,
                    LotteryCount = result.Data.LotteryCount,
                    LotteryID = result.Data.LotteryID,
                    LotteryName = result.Data.LotteryRewardTitle,
                    MallID = request.MallID,
                    Mobile = user.Mobile,
                    NickName = user.NickName,
                    Points = result.Data.GetBonus,
                    RewardType = result.Data.RewardType,
                    UID = user.ID,
                    GiveFailMsg = result.Message

                };
                if (result.Data.RewardType == RewardType.Bonus)
                {
                    if (result.Code == 1)
                    {
                        checkinrecord.GetStatus = 1;
                        checkinrecord.GiveStatus = 1;
                    }
                    else if (result.Code != CheckInCodeEnum.CheckTimeError.GetValue() && result.Code != Code.CheckInCodeEnum.CheckinRewardPlanIsNull.GetValue() && result.Code != BonusCodeEnum.BonusValueError.GetValue())
                    {
                        checkinrecord.GetStatus = 2;
                        checkinrecord.GiveStatus = 2;
                    }
                    else
                    {
                        checkinrecord.GetStatus = 3;
                        checkinrecord.GiveStatus = 3;
                    }
                }
                else if (result.Data.RewardType == RewardType.CardVoucher)
                {
                    checkinrecord.GetStatus = 2;
                    checkinrecord.GiveStatus = 1;
                }
                else if (result.Data.RewardType == RewardType.Lottery)
                {
                    if (result.Code == 1)
                    {
                        checkinrecord.GetStatus = 1;
                        checkinrecord.GiveStatus = 1;
                    }
                    else
                    {
                        checkinrecord.GetStatus = 2;
                        checkinrecord.GiveStatus = 2;
                    }

                }
                await checkinRecordRepo.InsertAsync(checkinrecord);
            }

            res.Data.TranID = result.Data.TranID;
            res.Data.PutInID = result.Data.PutInID;
            res.Data.IsCheckIn = true;
            res.Data.Msg = msg;
            res.Data.Notice = notice;
            res.Data.Title = title;
            res.Data.Photo = Mc.ClientUser.Business.BusinessCommon.CommonBLL.GetPhotoUrl(user.Avatar);
            res.Data.NickName = user.NickName;
            res.Data.Mobile = user.Mobile;
            res.Data.RewardType = (int)result.Data.RewardType;
            res.Data.Desc = result.Data.Desc;
            if (result.Data.RewardType == RewardType.Bonus)
            {
                res.Data.Content = result.Data.GetBonus.ToString();
            }
            else if (result.Data.RewardType == RewardType.CardVoucher)
            {
                res.Data.Content = result.Data.CouponRewardTitle;
                res.Data.CouponRuleID = result.Data.CouponRuleID;
            }
            else if (result.Data.RewardType == RewardType.Lottery)
            {
                res.Data.Content = result.Data.LotteryRewardTitle;
                res.Data.LotteryCount = result.Data.LotteryCount;
                res.Data.LotteryID = result.Data.LotteryID;
                res.Data.LotteryUrl = result.Data.LotteryUrl;
                res.Data.LotteryVersion = result.Data.LotteryVersion;
            }

            // 签到成功推送消息2.0
            await CheckInForSuccessByMsgV2Async(user, checkInDay, now);

            return res;
        }

        #region { 签到成功推送消息2.0 }

        /// <summary>
        /// 签到成功推送消息2.0
        /// </summary>
        /// <param name="user"></param>
        /// <param name="checkInDay">连续签到天数</param>
        /// <param name="checkInTime">签到时间</param>
        private static async Task CheckInForSuccessByMsgV2Async(User user, int checkInDay, DateTime checkInTime)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "userName", user.NickName },
                    { "checkInDays", checkInDay.ToString() },
                    { "checkInTime", checkInTime.ToString("yyyy-MM-dd HH:mm:ss") }
                };
                var request = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "Checkin",
                    Event = "CheckinSuccess",
                    MallId = user.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = user.ID }
                };
                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(request);
            }
            catch (Exception ex)
            {
                // ignored
            }
        }

        #endregion
        
        /// <summary>
        /// 签到奖励重试
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ReCheckInReward(ReCheckInRewardRequest request)
        {
            ResponseModel res = new ResponseModel();
            var checkinrecord = await checkinRecordRepo.GetAsync(t => t.MallID == request.MallID && t.ID == request.CheckInRecordID);
            var checkinreward = await checkinRewardRepo.GetAsync(t => t.MallID == request.MallID && t.CheckInID == checkinrecord.CheckInID);
            if (checkinrecord != null && checkinrecord.GiveStatus == 2 && checkinreward != null)
            {
                if (checkinrecord.RewardType == RewardType.Lottery)
                {
                    //获取当前的签到匹配到的活动规则
                    var now = DateTime.Now;
                    var checkinActivities = await checkinActivityRepo.GetListAsync
                    (
                        filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal,
                        sortExp: t => t.EffectTime,
                        sortType: SortType.Descending
                    );

                    var checkinActivity = checkinActivities?.FirstOrDefault();
                    var reward = checkinActivity?.RewardPlanList?.FirstOrDefault(x => x.LotteryID == checkinreward.LotteryID && x.RewardType == RewardType.Lottery);

                    var isSuccess = false;
                    var message = string.Empty;
                    if (reward?.LotteryVersion == 2)
                    {
                        // 增加新版抽奖机会发放
                        var param = CheckInTac.BuildUserAddChanceParam(checkinrecord.MallID, checkinrecord.UID, checkinActivity?.ID.ToString(), checkinActivity?.Name, reward);
                        var result = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(param);
                        isSuccess = result.Code == CodeEnum.Success.GetValue();
                        message = result.Message + "(" + result.Code + ")";
                    }
                    else
                    {
                        // 旧版抽奖机会
                        var param = new Lottery.ContractModel.DTO.AddUserChanceParam()
                        {
                            MallID = checkinrecord.MallID,
                            UserID = checkinrecord.UID,
                            BiID = checkinrecord.LotteryID,
                            Count = checkinrecord.LotteryCount,
                            ChanceType = Lottery.Enum.ChanceType.SignIn
                        };
                        var result = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(param);
                        isSuccess = result.Code == Lottery.Enum.Code.Success;
                        message = result.Message + "(" + result.Code + ")";
                    }
                    if (!isSuccess)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = message;
                        //return res;
                        checkinrecord.GiveStatus = 2;
                        checkinrecord.GiveFailMsg = res.Message;
                        checkinrecord.GetStatus = 1;
                    }
                    else
                    {
                        checkinrecord.GetStatus = 1;
                        checkinrecord.GiveStatus = 1;
                        checkinrecord.GiveFailMsg = "";
                    }
                    await checkinRecordRepo.UpdateOneAsync(t => t.ID == checkinrecord.ID, checkinrecord);
                    if (checkinreward != null)
                    {
                        if (!isSuccess)
                        {
                            checkinreward.GiveStatus = 2;
                            checkinreward.GiveFailMsg = message;
                        }
                        else
                        {
                            checkinreward.GiveStatus = 1;
                            checkinreward.GiveFailMsg = "";
                            checkinreward.LotteryUrl = reward.LotteryUrl;
                            checkinreward.LotteryVersion = reward.LotteryVersion;
                        }
                        await checkinRewardRepo.UpdateOneAsync(t => t.ID == checkinreward.ID, checkinreward);
                    }
                }
                else if (checkinrecord.RewardType == RewardType.Bonus)
                {
                    //判断积分上限
                    var historylimit = await BasicTac.BonusHistoryLimitCheck(checkinrecord.MallID, checkinrecord.UID, BonusAction.SignIn, checkinrecord.Points.Value, checkinrecord.CheckinTime, 0);
                    if (!historylimit)
                    {
                        res.Code = BonusCodeEnum.AboveLimit.GetValue();
                        res.Message = BonusCodeEnum.AboveLimit.GetDesc();
                        return res;
                    }
                    //更改积分
                    var userhelper = await ThirdPartContext.GetUserHelper(checkinrecord.MallID);
                    var result = await userhelper.UpdateBonus(checkinrecord.MallID, checkinrecord.UID, checkinrecord.Points.Value, "", BonusAction.SignIn, BonusAction.SignIn.GetDesc(), checkinreward.CheckInID.ToString(), other: "");
                    //用户签到数据统计
                    var checkinacstat = await checkinActivityStatisticsRepo.GetAsync(t => t.UID == checkinrecord.UID && t.MallID == checkinrecord.MallID);
                    if (checkinacstat != null)
                    {
                        if (result.DStatus == 1)
                        {
                            checkinacstat.CheckinBonusSum += checkinrecord.Points.Value;
                        }
                        checkinacstat.LastUpdateTime = DateTime.Now;
                        await checkinActivityStatisticsRepo.UpdateOneAsync(t => t.ID == checkinacstat.ID, checkinacstat, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    }
                    if (result.DStatus == 1)
                    {
                        //会员积分历史
                        var model = new BonusHistoryUser();
                        model.MallID = checkinrecord.MallID;

                        model.UserID = checkinrecord.UID;
                        model.RefID = checkinreward.CheckInID.ToString();
                        model.BonusAction = BonusAction.SignIn;
                        model.ActionName = BonusAction.SignIn.GetDesc();
                        model.Bonus = checkinrecord.Points.Value;
                        model.UsableBonus = result.MallCard.Bonus;
                        model.RealBonus = checkinrecord.Points.Value;
                        //model.Desc = checkact.Desc;
                        model.MallCardID = result.MallCard.ID;
                        model.CardNo = result.MallCard.CardNo;
                        model.OpenCardNo = result.MallCard.RefID;
                        model.Mobile = result.MallCard.Mobile;
                        model.BonusTime = checkinrecord.CheckinTime;
                        model.UpdateTime = DateTime.Now;
                        // model.CreatorID = creatorID;
                        //model.Creator = Creator;
                        model.CalculateTime = checkinrecord.CheckinTime;
                        //model.AppchannelID = appchannelID;
                        //model.AppchannelName = appchannelName;

                        //model.Remark1 = remark1;
                        //model.Remark2 = remark2;
                        //model.Remark3 = remark3;
                        //model.Remark4 = remark4;

                        await bonushistoryuserrep.InsertAsync(model);
                        //积分上限历史
                        await BasicTac.UpdateBonusHistoryLimit(checkinrecord.MallID, checkinrecord.UID, BonusAction.SignIn, checkinrecord.Points.Value, checkinrecord.CheckinTime, 0);

                        checkinreward.GiveStatus = 1;
                        checkinreward.GiveFailMsg = "";
                        checkinrecord.GiveStatus = 1;
                        checkinrecord.GiveFailMsg = "";
                        checkinrecord.GetStatus = 1;
                    }
                    else
                    {
                        checkinreward.GiveStatus = 2;
                        checkinreward.GiveFailMsg = result.Message;
                        checkinrecord.GiveStatus = 2;
                        checkinrecord.GiveFailMsg = result.Message;
                        res.Code = result.DStatus;
                        res.Message = result.Message;
                    }
                    await checkinRecordRepo.UpdateOneAsync(t => t.ID == checkinrecord.ID, checkinrecord);
                    await checkinRewardRepo.UpdateOneAsync(t => t.ID == checkinreward.ID, checkinreward);
                }
            }
            return res;
        }
        /// <summary>
        /// 用户签到详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserCheckinDetailResponse> UserCheckinDetail(UserCheckinDetailRequest request)
        {
            UserCheckinDetailResponse res = new UserCheckinDetailResponse();

            if (request.UserID == 0 || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //用户签到数据统计
            var checkinacstat = await checkinActivityStatisticsRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID);


            if (checkinacstat != null)
            {
                res.Data = new ContractModel.UserCheckinDetail();
                res.Data.CheckinBonusSum = checkinacstat.CheckinBonusSum;
                res.Data.ContinueDay = checkinacstat.CheckinDays;
                res.Data.EndTime = checkinacstat.LastUpdateTime;
                res.Data.StartTime = checkinacstat.LastUpdateTime.AddDays(-checkinacstat.CheckinDays);
            }

            return res;
        }
        /// <summary>
        /// 用户签到奖励券奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserCouponCModelResponse> GetUserCouponList(UserCouponCModelRequest request)
        {
            UserCouponCModelResponse res = new UserCouponCModelResponse();
            res.Data = new List<UserCouponCModel>();
            var couponlist = await userCouponRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.BusinessType == 1, null, t => t.CreateTime, SortType.Descending, request.PageSize, request.PageSize * (request.PageIndex - 1));
            if (couponlist != null && couponlist.Count > 0)
            {
                couponlist.ForEach(t =>
                {
                    res.Data.Add(new UserCouponCModel()
                    {
                        BusinessType = t.BusinessType,
                        CouponID = t.CouponID,
                        CouponIsGet = t.CouponIsGet,
                        CouponRuleID = t.CouponRuleID,
                        LaunchID = t.LaunchID,
                        MallID = t.MallID,
                        CreateTime = t.CreateTime,
                        TranID = t.TranID,
                        UserID = t.UserID,
                    });
                });
            }
            return res;
        }
        /// <summary>
        /// 用户签到奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserRewardCModelResponse> GetCheckinRewardList(UserRewardCModelRequest request)
        {
            UserRewardCModelResponse res = new UserRewardCModelResponse();
            res.Data = new List<UserRewardCModel>();
            List<CheckinReward> checkinrewardlist;
            if (request.RewardType.HasValue)
            {
                checkinrewardlist = await checkinRewardRepo.GetListAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.GiveStatus != 2 && t.RewardType == request.RewardType.Value, null, t => t.CreateTime, SortType.Descending, request.PageSize, request.PageSize * (request.PageIndex - 1));
            }
            else
            {
                checkinrewardlist = await checkinRewardRepo.GetListAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.GiveStatus != 2, null, t => t.CreateTime, SortType.Descending, request.PageSize, request.PageSize * (request.PageIndex - 1));
            }

            var checkinrewardlist_bonus = checkinrewardlist.Where(t => t.RewardType == RewardType.Bonus).ToList();
            var checkinrewardlist_cardvoucher = checkinrewardlist.Where(t => t.RewardType == RewardType.CardVoucher).ToList();
            var checkinrewardlist_lottery = checkinrewardlist.Where(t => t.RewardType == RewardType.Lottery).ToList();

            if (checkinrewardlist_bonus != null && checkinrewardlist_bonus.Count > 0)
            {
                foreach (var reward in checkinrewardlist_bonus)
                {
                    res.Data.Add(new UserRewardCModel()
                    {
                        RewardType = RewardType.Bonus,
                        Points = reward.Points,
                        CreateTime = reward.CreateTime
                    });
                }
            }
            if (checkinrewardlist_cardvoucher != null && checkinrewardlist_cardvoucher.Count > 0)
            {
                foreach (var reward in checkinrewardlist_cardvoucher)
                {
                    var idlist = checkinrewardlist_cardvoucher.Select(t => t.ID.ToString()).ToList();

                    var couponlist = await userCouponRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.BusinessType == 1 && idlist.Contains(t.RefID));

                    var coupon = couponlist.FirstOrDefault(t => t.MallID == request.MallID && t.UserID == request.UserID && t.BusinessType == 1 && t.RefID == reward.ID.ToString());
                    if (coupon != null)
                    {
                        res.Data.Add(new UserRewardCModel()
                        {
                            RewardType = RewardType.CardVoucher,
                            CouponID = coupon.CouponID,
                            CouponIsGet = coupon.CouponIsGet,
                            CouponRuleID = coupon.CouponRuleID,
                            LaunchID = coupon.LaunchID,
                            MallID = coupon.MallID,
                            CreateTime = coupon.CreateTime,
                            TranID = coupon.TranID,
                            UserID = coupon.UserID
                        });
                    }
                }
            }
            if (checkinrewardlist_lottery != null && checkinrewardlist_lottery.Count > 0)
            {
                foreach (var reward in checkinrewardlist_lottery)
                {
                    res.Data.Add(new UserRewardCModel()
                    {
                        RewardType = RewardType.Lottery,
                        LotteryID = reward.LotteryID,
                        LotteryCount = reward.LotteryCount,
                        LotteryName = reward.LotteryName,
                        LotteryTimeBegin = reward.LotteryTimeBegin,
                        LotteryTimeEnd = reward.LotteryTimeEnd,
                        CreateTime = reward.CreateTime,
                        LotteryUrl = reward.LotteryUrl,
                        LotteryVersion = reward.LotteryVersion,
                    });
                }
            }
            return res;
        }



        /// <summary>
        /// 签到领券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetCouponResponse> GetCoupon(GetCouponRequest request)
        {
            GetCouponResponse res = new GetCouponResponse();
            if (request.MallID == 0 || string.IsNullOrEmpty(request.TranID))
            {

                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var usercoupon = await userCouponRepo.GetAsync(t => t.MallID == request.MallID && t.TranID == request.TranID);
            if (usercoupon == null)
            {
                res.Code = CheckInCodeEnum.CheckinRewardPlanIsNull.GetValue();
                res.Message = CheckInCodeEnum.CheckinRewardPlanIsNull.GetDesc();
                return res;
            }
            if (request.UserID != usercoupon.UserID)
            {
                res.Code = CheckInCodeEnum.NoAccessGetReward.GetValue();
                res.Message = CheckInCodeEnum.NoAccessGetReward.GetDesc();
                return res;
            }

            #region 调用领券接口取得vcode

            //CardVoucher.Enum.OPType platType = (CardVoucher.Enum.OPType)request.OpType;
            //long couponID = 0;

            var user = await userRepo.GetAsync(t => t.ID == request.UserID);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            else if (user.Status != Status.Normal)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            //CardVoucher.ContractModel.GetCouponParam requestCou = new CardVoucher.ContractModel.GetCouponParam()
            //{
            //    mallID = request.MallID,
            //    picmID = usercoupon.LaunchID,
            //    userID = usercoupon.UserID,
            //    getType = platType,
            //    receiveState = CardVoucher.Enum.ReceiveState.Receive,
            //    traceID = request.TranID,
            //    nickName = user.NickName,
            //    mobile = user.Mobile
            //};
            Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam requestCou = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
            {
                MallID = request.MallID,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.CheckIn,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                IsAllSuccess = false,
                ReceiveState = CouponCenter.Enum.ReceiveState.Receive,


                UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>() {
                     new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo () {
                         PICMID=usercoupon.LaunchID,
                         UserID=usercoupon.UserID,
                         TraceID=request.TranID,
                          Mobile=user.Mobile,
                          NickName=user.NickName,
                     }
                 }
            };
            var resCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(requestCou);

            //var resCoupon = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCoupon_Lapp(requestCou);//(request.MallID, usercoupon.LaunchID, usercoupon.UserID, "", "", "", "", platType, CardVoucher.Enum.ReceiveState.Receive, request.TranID);
            if (resCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success && resCoupon.Data != null && resCoupon.Data.Count > 0)
            {
                var coupon = resCoupon.Data.FirstOrDefault();
                if (coupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    res.Data = new GetCouponModel()
                    {
                        WxCardID = "",
                        VCode = coupon.VCode
                    };
                    if (coupon.CVIID == 0)
                    {
                        res.Code = 0;
                        res.Message = "返回券ID为0";
                        return res;
                    }
                    //if (!string.IsNullOrEmpty(resCoupon.Data.WXCardID) && resCoupon.Data.WXCheckState == CheckState.Success)
                    //{
                    //    res.Data.IsRunWXAddCard = true;
                    //}


                    usercoupon.CouponID = coupon.CVIID;
                    usercoupon.UpdateTime = DateTime.Now;
                    usercoupon.CouponIsGet = true;
                    await userCouponRepo.UpdateOneAsync(t => t.ID == usercoupon.ID, usercoupon);
                    long refid = 0;
                    if (long.TryParse(usercoupon.RefID, out refid))
                    {
                        var checkinreward = await checkinRewardRepo.GetAsync(t => t.ID == refid, readPreference: ReadPreference.PrimaryPreferred);
                        if (checkinreward != null)
                        {
                            await checkinRecordRepo.UpdateOneAsync(t => t.CheckInID == checkinreward.CheckInID, CheckinRecordRepo.Update.Set("GetStatus", 1));
                        }
                    }
                }
                else if (coupon.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                {//已领过重新通知
                    res.Data = new GetCouponModel();
                }
                else
                {
                    res.Code = 0;
                    if (coupon.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
                    {
                        res.Message = "哎呦，您来晚了，券被领光咯！";
                    }
                    else
                    {
                        res.Message = resCoupon.Message;
                    }
                    return res;
                }
            }
            else
            {
                res.Code = resCoupon.Code.GetValue();
                res.Message = resCoupon.Message;
            }

            #endregion
            return res;
        }

        /// <summary>
        ///查询当前匹配的签到类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetCheckinTypeResponse> GetCheckinType(GetCheckinTypeRequest request)
        {
            GetCheckinTypeResponse res = new GetCheckinTypeResponse();
            res.Data = new GetCheckinTypeCModel();

            DateTime now = DateTime.Now;

            var checkactivity = await checkinActivityRepo.GetAsync(t => t.MallID == request.MallID && t.EffectTime <= now && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: s => s.CreateTime, sortType: SortType.Descending);
            //res.Data.CheckinType = checkactivity != null && checkactivity.CheckinType == CheckinType.Continuous ? CheckinType.Accumulative : CheckinType.Continuous;
            res.Data.CheckinActivityID = checkactivity != null ? checkactivity.ID : -1;
            return res;
        }
        /// <summary>
        /// 获取签到奖励规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckinRewardRuleResponse> GetCheckinRewardRuleList(CheckinRewardRuleRequest request)
        {
            CheckinRewardRuleResponse res = new CheckinRewardRuleResponse();
            res.Data = new CheckinRewardRuleCModel();
            res.Data.CheckinRewardRuleList = new List<CheckinRewardRule>();
            //获取当前的签到匹配到的活动规则
            var now = DateTime.Now;
            var checkactlist = await checkinActivityRepo.GetListAsync(filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime > now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: t => t.EffectTime, sortType: SortType.Descending);
            if (checkactlist == null || checkactlist.Count() == 0)
            {
                //res.Code = CheckInCodeEnum.CheckTimeError.GetValue();
                //res.Message = CheckInCodeEnum.CheckTimeError.GetDesc();
                return res;
            }
            var checkact = checkactlist.FirstOrDefault();

            if (checkact != null)
            {
                res.Data.CheckinRewardRuleType = checkact.CheckinRewardRuleType;
                res.Data.CheckinRuleDescribe = checkact.CheckinRuleDescribe;
                if (checkact.RewardPlanList != null && checkact.RewardPlanList.Count > 0)
                {
                    var rewardPlanList = checkact.RewardPlanList.OrderBy(t => t.StartDay).ThenBy(x => x.EndDay).ToList();
                    rewardPlanList.ForEach((t) =>
                    {
                        var rr = new CheckinRewardRule();

                        rr.IsPerDay = false;

                        if (checkact.CheckinRewardRuleType == CheckinRewardRuleType.Cumulative)
                        {
                            rr.IsPerDay = true;
                            rr.RewardTitle = $"{t.EndDay}天";
                        }
                        else if (t.StartDay == t.EndDay)
                        {
                            rr.RewardTitle = string.Format("{0}天", t.StartDay);
                        }
                        else
                        {
                            rr.IsPerDay = true;
                            rr.RewardTitle = string.Format("{0}-{1}天", t.StartDay, t.EndDay);
                        }

                        if (t.RewardType == RewardType.Bonus)
                        {
                            rr.RewardContent = (t.Points.HasValue ? t.Points.Value.ToString() : 0.ToString()) + "积分";
                            rr.Num = "";
                        }
                        else if (t.RewardType == RewardType.CardVoucher)
                        {
                            rr.RewardContent = t.CouponRewardTitle;
                            rr.Num = "（1张）";
                        }
                        else if (t.RewardType == RewardType.Lottery)
                        {
                            rr.RewardContent = t.LotteryName;
                            rr.Num = "（" + t.LotteryCount + "次）";
                        }
                        res.Data.CheckinRewardRuleList.Add(rr);

                    });
                }
            }
            return res;
        }

        /// <summary>
        /// 获取签到奖励规则概要
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckinRewardRuleSummaryResponse> GetCheckinRewardRuleSummary(CheckinRewardRuleRequest request)
        {
            CheckinRewardRuleSummaryResponse res = new CheckinRewardRuleSummaryResponse
            {
                Data = new CheckinRewardRuleSummaryCModel
                {
                    RuleList = new List<CheckinRewardRuleSummary>()
                }
            };
            //获取当前的签到匹配到的活动规则
            var now = DateTime.Now;
            var checkactlist = await checkinActivityRepo.GetListAsync(filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime > now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: t => t.EffectTime, sortType: SortType.Descending);
            if (checkactlist == null || !checkactlist.Any())
            {
                return res;
            }
            var checkact = checkactlist.FirstOrDefault();

            if (checkact != null)
            {
                res.Data.CheckinRewardRuleType = checkact.CheckinRewardRuleType;
                res.Data.CheckinRuleDescribe = checkact.CheckinRuleDescribe;
                res.Data.IsOpenCheckinForPosition = checkact.IsOpenCheckinForPosition;
                res.Data.Name = checkact.Name;
                res.Data.EffectTime = checkact.EffectTime;
                res.Data.EffectEndTime = checkact.EffectEndTime;
                if (checkact.RewardPlanList != null && checkact.RewardPlanList.Count > 0)
                {
                    var rewardPlanList = checkact.RewardPlanList.OrderBy(t => t.StartDay).ThenBy(x => x.EndDay).ToList();
                    rewardPlanList.ForEach((t) =>
                    {
                        var ruleItem = new CheckinRewardRuleSummary();
                        ruleItem.IsPerDay = false;
                        ruleItem.StartDay = t.StartDay;
                        ruleItem.EndDay = t.EndDay;
                        ruleItem.RewardType = t.RewardType;
                        ruleItem.LotteryID = t.LotteryID;
                        ruleItem.RefID = t.RefID;
                        ruleItem.CardVoucherID = t.CardVoucherID;
                        ruleItem.CardVoucherTypeID = t.CardVoucherTypeID;

                        if (checkact.CheckinRewardRuleType == CheckinRewardRuleType.Cumulative)
                        {
                            ruleItem.IsPerDay = true;
                            ruleItem.RewardTitle = $"{t.EndDay}天";
                        }
                        else if (t.StartDay == t.EndDay)
                        {
                            ruleItem.RewardTitle = $"{t.StartDay}天";
                        }
                        else
                        {
                            ruleItem.IsPerDay = true;
                            ruleItem.RewardTitle = $"{t.StartDay}-{t.EndDay}天";
                        }


                        if (t.RewardType == RewardType.Bonus)
                        {
                            ruleItem.RewardSummary = "积分";
                            ruleItem.RewardContent = $"{(t.Points.HasValue ? t.Points.Value.ToString() : 0.ToString())}积分";
                            ruleItem.Num = string.Empty;
                        }
                        else if (t.RewardType == RewardType.CardVoucher)
                        {
                            try
                            {
                                ruleItem.RewardSummary = ((CardVoucherType)t.CardVoucherTypeID).GetDesc();
                            }
                            catch
                            {
                                ruleItem.RewardSummary = t.CardVoucherTypeID.ToString();
                            }
                            ruleItem.RewardContent = t.CouponRewardTitle;
                            ruleItem.Num = "1张";
                        }
                        else if (t.RewardType == RewardType.Lottery)
                        {
                            ruleItem.RewardSummary = GetCardVoucherTypeNameFallbackLegacy(t.LotteryVersion, t.CardVoucherTypeID, t.CardVoucherTypeName);

                            ruleItem.LotteryVersion = t.LotteryVersion;
                            ruleItem.LotteryUrl = t.LotteryUrl;
                            ruleItem.RewardContent = t.LotteryName;
                            ruleItem.Num = $"{t.LotteryCount.ToString()}次";
                        }
                        res.Data.RuleList.Add(ruleItem);

                    });
                }
            }
            return res;
        }

        /// <summary>
        /// 获取抽奖机会类型显示名称（旧版）
        /// </summary>
        /// <param name="lotteryVersion">抽奖组件版本</param>
        /// <param name="cardVoucherTypeId">旧版抽奖机会类型ID</param>
        /// <param name="cardVoucherTypeName">抽奖机会名称</param>
        /// <returns></returns>
        private static string GetCardVoucherTypeNameFallbackLegacy(int lotteryVersion, long cardVoucherTypeId, string cardVoucherTypeName)
        {
            if (lotteryVersion == 2 && !string.IsNullOrWhiteSpace(cardVoucherTypeName))
            {
                return cardVoucherTypeName;
            }
            switch (cardVoucherTypeId)
            {
                case 4: return "大转盘";
                case 5: return "刮刮乐";
                case 6: return "老虎机";
                case 9: return "摇一摇";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// 验证签到开关是否开启
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<IsOpenCheckInResponse> GetIsOpenCheckIn(IsOpenCheckInRequest request)
        {
            IsOpenCheckInResponse res = new IsOpenCheckInResponse();
            res.Data = new IsOpenCheckInCModel();

            bool isOpenCheckin = false;

            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
            if (mall != null)
            {
                //获取当前的签到匹配到的活动规则
                var now = DateTime.Now;
                var checkInActivity = await checkinActivityRepo.GetAsync(t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin && t.CheckInActivityStatus == CheckInActivityStatus.Normal);
                if (checkInActivity != null)
                {
                    isOpenCheckin = checkInActivity.IsOpenCheckin;
                }

            }
            res.Data.IsOpenCheckIn = isOpenCheckin;
            return res;
        }
        /// <summary>
        /// 获取用户签到信息集合
        /// </summary>
        /// <returns></returns>
        public static async Task<UserCheckInListResponse> GetUserCheckInList(UserCheckInListRequest request)
        {
            UserCheckInListResponse res = new UserCheckInListResponse();
            res.Data = new List<UserCheckInCModel>();
            if (request.UserID == 0 || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            DateTime currentTime = DateTime.Now;
            //月初（1号）
            DateTime checkinStartTime = currentTime.Date.AddDays(1 - currentTime.Day);
            DateTime checkinEndTime = currentTime;
            var checkInList = await checkinRepo.GetList(request.MallID, request.UserID, checkinStartTime, checkinEndTime);
            if (checkInList != null && checkInList.Count > 0)
            {
                foreach (var item in checkInList)
                {
                    res.Data.Add(new UserCheckInCModel()
                    {
                        CheckInTime = item.CheckinTime
                    });
                }
            }

            return res;
        }

        #region { 关注企微 }
        /// <summary>
        /// 关注企微
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckInWecomFollowedResponse> FollowWecomAsync(CheckInWecomFollowedRequest request)
        {
            var result = new CheckInWecomFollowedResponse();
            // 参数校验
            if (request == null || request.IsInvalid())
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 获取签到配置
            var now = DateTime.Now;
            var checkinActivities = await checkinActivityRepo.GetListAsync(filterExp: t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime > now && t.IsOpenCheckin && t.IsOpenCheckinForWecom && t.CheckInActivityStatus == CheckInActivityStatus.Normal, sortExp: t => t.EffectTime, sortType: SortType.Descending);
            if (checkinActivities == null || !checkinActivities.Any())
            {
                return result;
            }
            var checkinActivity = checkinActivities.FirstOrDefault();
            if (checkinActivity == null)
            {
                return result;
            }

            // 创建企微关注记录
            var wecomConfig = checkinActivity.WecomConfigInfo;
            if (wecomConfig == null || string.IsNullOrWhiteSpace(wecomConfig.ConfigID))
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "配置异常";
                return result;
            }
            await checkInWecomRecordRepo.CreateAsync(request.UserID, request.MallID, wecomConfig.ConfigID, wecomConfig.QrCodeID);

            result.Code = CodeEnum.Success.GetValue();
            return result;
        }
        #endregion
    }
}
