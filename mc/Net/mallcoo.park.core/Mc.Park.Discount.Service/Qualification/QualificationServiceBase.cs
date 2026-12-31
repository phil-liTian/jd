using Mc.ClientUser.Service.ContractModel;
using Mc.DiscountCore.Repository.Qualification;
using Mc.Park.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service.Qualification
{
    /// <summary>
    /// 
    /// </summary>
    public class QualificationServiceBase : BaseZGDiscountService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseInfo"></param>
        /// <param name="request"></param>
        /// <param name="UUID"></param>
        /// <param name="sceneType"></param>
        /// <returns></returns>
        protected async Task<GetStandardRightsResponse> CheckAndAdd(BaseConfigInfo baseInfo, GetStandardRightsRequest request, string UUID, SceneType sceneType)
        {
            GetStandardRightsResponse res = new GetStandardRightsResponse();
            res.Data = new RightsRuleModel();
            res.Data.DiscountType = 2;

            string value = request.UID > 0 ? request.UID.ToString() : (!string.IsNullOrEmpty(UUID) ? UUID : "");
            string prefix = "CheckAndAdd";
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                try
                {
                    string RightsID = string.Empty;
                    // 插入一条优惠数据，插入之前再次检查数量
                    var countResT = await GetLimitCount(baseInfo, request.BusiID, UUID, request.UID, request.CardTypeID, request.MallID);
                    if (countResT.Code == 1 && countResT.Data.Item1 && (!countResT.Data.Item2.Item1 || (countResT.Data.Item2.Item1 && countResT.Data.Item2.Item2.Item1 > 0)))
                    {
                        var tempModel = await AddModel(request.MallID, request.UID, UUID, request.BusiType, sceneType, request.BusiID);
                        RightsID = tempModel.ID;
                    }
                    res.Data.IsShow = true;
                    RightsModel rm = new RightsModel();
                    rm.OrderRecord = request.OrderRecord;
                    rm.RightsID = RightsID;
                    rm.Amount = 0;
                    rm.Minutes = 0;
                    rm.RightsType = 0;
                    res.Data.RightsList.Add(rm);
                    res.Code = 1;
                    res.Data.Status = countResT.Data.Item2.Item1;
                    // 可用次数
                    res.Data.SelectedMaxCount = (int)countResT.Data.Item2.Item2.Item1;
                    res.Data.ZgCanUseCount = countResT.Data.Item2.Item2.Item2.CanUseCount;
                    res.Data.ZgHasUsedCount = countResT.Data.Item2.Item2.Item2.HasUsedCount;
                    return res;
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            else
            {
                res.Data.IsShow = false;
                res.Data.Status = false;
                res.Data.SelectedMaxCount = 0;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                res.Data.RightsList.Add(rm);
                res.Code = -2;
            }
            return res;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <param name="busiType"></param>
        /// <param name="UUID"></param>
        /// <param name="sceneType"></param>
        /// <returns></returns>
        protected async Task<ZGDiscountUseInfo> CheckAndDeduct(DeductStandardRightsRequest request, BusiType busiType, string UUID, SceneType sceneType)
        {
            ZGDiscountUseInfo logItem = null;

            string value = request.UID > 0 ? request.UID.ToString() : (!string.IsNullOrEmpty(UUID) ? UUID : "");
            string prefix = "CheckAndDeduct";
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                try
                {
                    if (request.UID > 0)
                    {
                        logItem = await zgDiscountUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.BusiType == busiType && x.SceneID == sceneType
                    && x.BusinessID == request.BusinessID && x.Status == Park.Enum.Status.Normal && x.UID == request.UID && !x.IsDel
                    , readPreference: ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        logItem = await zgDiscountUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.BusiType == busiType && x.SceneID == sceneType
                    && x.BusinessID == request.BusinessID && x.Status == Park.Enum.Status.Normal && x.UUID == UUID && !x.IsDel
                    , readPreference: ReadPreference.PrimaryPreferred);
                    }
                    else if (request.UID == 0 && string.IsNullOrWhiteSpace(UUID))
                    {
                        // 游客未进入UUID，查询时可用，也要能核销成功
                        logItem = new ZGDiscountUseInfo();
                    }
                    if (logItem != null && !(request.UID == 0 && string.IsNullOrWhiteSpace(UUID)))
                    {
                        logItem = await zgDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID
               , x => x.Set(m => m.Status, Park.Enum.Status.Freezed).Set(m => m.UpdateTime, DateTime.Now));
                    }
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            return logItem;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uID"></param>
        /// <param name="uUID"></param>
        /// <param name="busiType"></param>
        /// <param name="sceneType"></param>
        /// <param name="businessID"></param>
        /// <returns></returns>
        protected async Task<ZGDiscountUseInfo> AddModel(long mallID, long uID, string uUID, int busiType
            , SceneType sceneType, string businessID)
        {
            ZGDiscountUseInfo zgDiscountUseInfo = new ZGDiscountUseInfo();
            zgDiscountUseInfo.MallID = mallID;
            zgDiscountUseInfo.UID = uID;
            zgDiscountUseInfo.UUID = uUID;
            zgDiscountUseInfo.BusiType = (BusiType)busiType;
            zgDiscountUseInfo.SceneID = sceneType;
            zgDiscountUseInfo.BusinessID = businessID;
            zgDiscountUseInfo.Status = Status.Normal;
            zgDiscountUseInfo.CreateTime = DateTime.Now;
            zgDiscountUseInfo.IsDel = false;
            await zgDiscountUseInfoRepo.InsertAsync(zgDiscountUseInfo);
            return zgDiscountUseInfo;
        }

        /// <summary>
        /// 是否可用，是否有限制，限制数量
        /// </summary>
        /// <param name="baseConfigInfo"></param>
        /// <param name="BusinessID"></param>
        /// <param name="UUID"></param>
        /// <param name="UID"></param>
        /// <param name="CardTypeID"></param>
        /// <param name="MallID"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel<Tuple<bool, Tuple<bool, Tuple<long, CountModel>>>>> GetLimitCount(BaseConfigInfo baseConfigInfo
            , string BusinessID, string UUID, long UID, long CardTypeID, long MallID)
        {
            DiscountService.ContractModel.ResponseModel<Tuple<bool, Tuple<bool, Tuple<long, CountModel>>>> result = new DiscountService.ContractModel.ResponseModel<Tuple<bool, Tuple<bool, Tuple<long, CountModel>>>>()
            {
                Code = -1
            };
            var countModel = new CountModel()
            {
                HasUsedCount = null,
                CanUseCount = null
            };
            // 无限制，可用true，可用次数false无限制
            if (baseConfigInfo.LimitType == LimitType.NULL)
            {
                result.Code = 1;
                result.Data = new Tuple<bool, Tuple<bool, Tuple<long, CountModel>>>(true, new Tuple<bool, Tuple<long, CountModel>>(false, new Tuple<long, CountModel>(0, countModel)));
                return result;
            }
            long limitCount = baseConfigInfo.Count;
            DateTime? start = null;
            DateTime end = DateTime.Now;
            var times = GetTimes(baseConfigInfo.LimitType, baseConfigInfo.LimitFrequency, baseConfigInfo.LimitItem);
            if (!times.Item1)
            {
                // 有限制，不可使用，次数无效
                result.Code = 1;
                result.Data = new Tuple<bool, Tuple<bool, Tuple<long, CountModel>>>(false, new Tuple<bool, Tuple<long, CountModel>>(false, new Tuple<long, CountModel>(0, countModel)));
                return result;
            }
            start = times.Item2.Item1;
            end = times.Item2.Item2.Value;
            //List<Status> statuses = new List<Status>()
            //{
            //    Status.Normal,
            //    Status.Freezed
            //};
            List<Status> statuses = new List<Status>()
            {
                Status.Freezed
            };
            var usedCount = await zgDiscountUseInfoRepo.GetUsedCount(MallID, baseConfigInfo.BusiType, baseConfigInfo.SceneID, BusinessID, UUID, UID, statuses, start, end);

            bool canUse = baseConfigInfo.Count >= usedCount;
            result.Code = 1;
            countModel.CanUseCount = (canUse ? Math.Max((baseConfigInfo.Count - usedCount), 0) : 0);
            countModel.HasUsedCount = Math.Min(baseConfigInfo.Count, usedCount);
            result.Data = new Tuple<bool, Tuple<bool, Tuple<long, CountModel>>>(canUse, new Tuple<bool, Tuple<long, CountModel>>(true, new Tuple<long, CountModel>((canUse ? Math.Max((baseConfigInfo.Count - usedCount), 0) : 0), countModel)));
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="UUID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel<ZGDiscountUseInfo>> GetZGInfoLog(long MallID, string BusinessID, string UUID, long UID
            , BusiType BusiType, SceneType sceneType)
        {
            DiscountService.ContractModel.ResponseModel<ZGDiscountUseInfo> result = new DiscountService.ContractModel.ResponseModel<ZGDiscountUseInfo>()
            {
                Data = new ZGDiscountUseInfo(),
                Code = -1
            };
            ZGDiscountUseInfo discountUseInfo = null;
            if (string.IsNullOrWhiteSpace(UUID))
            {
                discountUseInfo = await zgDiscountUseInfoRepo.GetAsync(x => x.MallID == MallID && x.BusiType == BusiType && x.SceneID == sceneType && x.BusinessID == BusinessID && x.UID == UID && !x.IsDel && x.Status == Park.Enum.Status.Normal, readPreference:ReadPreference.Primary);
            }
            else
            {
                discountUseInfo = await zgDiscountUseInfoRepo.GetAsync(x => x.MallID == MallID && x.BusiType == BusiType && x.SceneID == sceneType && x.BusinessID == BusinessID && x.UUID == UUID && !x.IsDel && x.Status == Park.Enum.Status.Normal, readPreference: ReadPreference.Primary);
            }
            if (discountUseInfo != null)
            {
                result.Code = 1;
                result.Data = discountUseInfo;
            }
            return result;
        }

        /// <summary>
        /// 检查用户参与类型
        /// </summary>
        /// <param name="baseConfigInfo"></param>
        /// <param name="UUID"></param>
        /// <param name="UID"></param>
        /// <param name="CardTypeID"></param>
        /// <param name="MallID"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel<MallCardCModel>> CheckUserIdentity(BaseConfigInfo baseConfigInfo
            , string UUID, long UID, long CardTypeID, long MallID)
        {
            DiscountService.ContractModel.ResponseModel<MallCardCModel> result = new DiscountService.ContractModel.ResponseModel<MallCardCModel>()
            {
                Code = -1,
                Message = "不在可参与用户类型中"
            };

            if ((baseConfigInfo.UserLimitType.Contains(UserLimitType.Tourist) && !string.IsNullOrWhiteSpace(UUID))
                || (baseConfigInfo.UserLimitType.Contains(UserLimitType.User) && UID > 0)
                || (baseConfigInfo.UserLimitType.Contains(UserLimitType.Member) && CardTypeID > 0))
            {
                result.Code = 1;
                result.Message = "";
                return result;
            }
            // 只支持会员时，传入只有用户UID，CardTypeID = -1时，需要重新获取会员信息进行验证
            if (baseConfigInfo.UserLimitType.Contains(UserLimitType.Member) && UID > 0 && CardTypeID == -1)
            {
                try
                {
                    var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = MallID, UserID = UID, ISRealBonus = false });
                    if (mallCardRes.Code == 1 && mallCardRes.Data != null && mallCardRes.Data.CardTypeID.HasValue)
                    {
                        result.Data = mallCardRes.Data;
                        result.Code = 1;
                        result.Message = "";
                        return result;
                    }
                }
                catch { }
            }
            // 如果业务没有接入uuid，游客身份发起查询时，则查询时业务会没有提供任何用户信息，此时如果勾选了游客时返回可用，但没有次数，如果未勾选游客，则返回不可用
            if (baseConfigInfo.UserLimitType.Contains(UserLimitType.Tourist) && string.IsNullOrWhiteSpace(UUID) && UID == 0 && (CardTypeID == 0 || CardTypeID == -1))
            {
                result.Code = 2;
                result.Message = "";
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="AdvancedTerms"></param>
        /// <param name="AdvancedType"></param>
        /// <param name="AdvancedCount"></param>
        /// <returns></returns>
        protected async Task<bool> CanUseByHigh(GetStandardRightsRequest request, List<AdvancedTerm> AdvancedTerms
            , int AdvancedType, int AdvancedCount)
        {
            bool canUse = false;
            List<bool> resultX = new List<bool>();
            Task<bool>[] tasks = new Task<bool>[AdvancedTerms.Count];
            for (int i = 0; i < AdvancedTerms.Count; i++)
            {
                int j = i;
                AdvancedTerm advancedTermTemp = new AdvancedTerm();
                advancedTermTemp.Type = AdvancedTerms[j].Type;
                advancedTermTemp.TermList = AdvancedTerms[j].TermList;
                advancedTermTemp.TermNameList = AdvancedTerms[j].TermNameList;
                advancedTermTemp.MedalCheckType = AdvancedTerms[j].MedalCheckType;
                advancedTermTemp.MedalCheckNum = AdvancedTerms[j].MedalCheckNum;
                advancedTermTemp.ConsumAmount = AdvancedTerms[j].ConsumAmount;
                advancedTermTemp.Name = AdvancedTerms[j].Name;
                advancedTermTemp.Enabled = AdvancedTerms[j].Enabled;
                tasks[j] = Task.Run(() => GetItem(request, advancedTermTemp));
            }
            Task.WaitAll(tasks);
            tasks.ToList().ForEach(x => resultX.Add(x.Result));
            canUse = ((AdvancedType == 0 && resultX.Where(x => x).ToList().Count == AdvancedTerms.Count) ||
                (AdvancedType == 1 && resultX.Where(x => x).ToList().Count >= AdvancedCount));
            return canUse;
        }

        private async Task<bool> GetItem(GetStandardRightsRequest request, AdvancedTerm advancedTerm)
        {
            bool canUse = false;
            try
            {
                var iHandle = await QualificationUnitFactory.CreateConditionHandle(advancedTerm.Type);
                if (iHandle != null)
                {
                    canUse = await iHandle.ConditionHandle(request, advancedTerm);
                }
            }
            catch { }
            return canUse;
        }

        #region 辅助

        private Tuple<bool, Tuple<DateTime?, DateTime?>> GetTimes(LimitType limitType, LimitFrequency type, List<int> days)
        {
            bool canUse = true;
            DateTime? start = null;
            DateTime? end = null;
            DateTime now = DateTime.Now;
            switch (limitType)
            {
                case LimitType.All:
                    start = now.AddYears(-1);
                    end = now;
                    break;
                case LimitType.Frequency:
                    var temp = GetTimeByType(type, now);
                    start = temp.Item2.Item1;
                    end = temp.Item2.Item2;
                    break;
                case LimitType.Times:
                    var temp1 = GetTimeByType(type, now, true, days);
                    canUse = temp1.Item1;
                    start = temp1.Item2.Item1;
                    end = temp1.Item2.Item2;
                    break;
                default:
                    start = now.AddYears(-1);
                    end = now;
                    break;
            }
            return new Tuple<bool, Tuple<DateTime?, DateTime?>>(canUse, new Tuple<DateTime?, DateTime?>(start, end));
        }

        private Tuple<bool, Tuple<DateTime?, DateTime?>> GetTimeByType(LimitFrequency type, DateTime now, bool isCheck = false, List<int> days = null)
        {
            bool canUse = true;
            DateTime? start = null;
            DateTime? end = null;
            switch (type)
            {
                case LimitFrequency.Day:
                    start = now.Date;
                    end = now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case LimitFrequency.Week:
                    if (isCheck)
                    {
                        if (days != null && days.Contains((int)now.DayOfWeek))
                        {
                            start = now.Date;
                            end = now.Date.AddDays(1).AddSeconds(-1);
                        }
                        else
                        {
                            canUse = false;
                        }
                    }
                    else
                    {
                        int week = (int)DateTime.Today.DayOfWeek;
                        if (week == 0) week = 7; //周日
                        start = now.Date.AddDays(-(week - 1));
                        end = start.Value.AddDays(7).AddSeconds(-1);
                    }
                    break;
                case LimitFrequency.Month:
                    if (isCheck)
                    {
                        if (days != null && days.Contains(now.Day))
                        {
                            start = now.Date;
                            end = now.Date.AddDays(1).AddSeconds(-1);
                        }
                        else
                        {
                            canUse = false;
                        }
                    }
                    else
                    {
                        start = new DateTime(now.Year, now.Month, 1);
                        end = new DateTime(now.Date.Year, now.Date.Month, DateTime.DaysInMonth(now.Date.Year, now.Date.Month)).AddDays(1).AddSeconds(-1);
                    }
                    break;
                case LimitFrequency.Year:
                    start = new DateTime(now.Date.Year, 1, 1);
                    end = new DateTime(now.Date.Year, 12, DateTime.DaysInMonth(now.Date.Year, now.Date.Month)).AddDays(1).AddSeconds(-1);
                    break;
                default:
                    start = now.Date;
                    end = now.Date.AddDays(1).AddSeconds(-1);
                    break;
            }
            return new Tuple<bool, Tuple<DateTime?, DateTime?>>(canUse, new Tuple<DateTime?, DateTime?>(start, end));
        }

        /// <summary>
        /// 
        /// </summary>
        protected class CountModel
        {
            public long? HasUsedCount { get; set; }

            public long? CanUseCount { get; set; }
        }

        #endregion

        protected async Task<BaseConfigInfo> GetBaseConfigInfo(string busiID, BusiType busiType, long mallID)
        {
           return await baseConfigInfoRepo.GetModel(busiID, busiType, mallID);
        }
    }
}
