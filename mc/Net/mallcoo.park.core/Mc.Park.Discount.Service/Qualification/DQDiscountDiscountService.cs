using Mc.Mall.Code;
using Mc.Park.Discount.Service.Qualification;
using Mc.Park.DiscountService.CacheUtil;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 优惠资格
    /// </summary>
    public class DQDiscountDiscountService : QualificationServiceBase, IDiscountService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        public DQDiscountDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 1.基础条件判断
        /// 2.高级条件判断
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse res = new GetStandardRightsResponse();
            res.Data = new RightsRuleModel();
            #region 基础判断
            // 获取基础配置信息
            //var baseInfo = await baseConfigInfoRepo.GetModel(request.BusiID, (BusiType)request.BusiType, request.MallID);
            var baseInfo = await LocalCache<BaseConfigInfo>.Instance().GetCache($"{request.MallID}_{((BusiType)request.BusiType).GetValue()}_{request.BusiID}_baseset", async () =>
            {
                return await GetBaseConfigInfo(request.BusiID, (BusiType)request.BusiType, request.MallID);
            });
            if (baseInfo == null || !baseInfo.Enabled)
            {
                res.Data.DiscountType = 2;
                // 用于标识是否开启了配置,true为未开启
                res.Data.IsIntellegent = true;
                res.Data.IsShow = false;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                res.Data.RightsList.Add(rm);
                res.Data.ListTips = "";
                res.Code = 1;
                // 可用次数
                res.Data.Status = false;
                res.Data.SelectedMaxCount = 0;
                return res;
            }

            string UUID = string.Empty;
            SceneType sceneType = SceneType.NULL;
            try
            {
                //扩展字段中获取参数
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                UUID = (string)extend["UUID"];
                sceneType = (SceneType)((int)extend["SceneType"]);
            }
            catch (Exception ex) { }

            //检查是否已有分配记录
            var discoutLog = await GetZGInfoLog(request.MallID, request.BusiID, UUID, request.UID, (BusiType)request.BusiType, sceneType);
            if (discoutLog.Code == 1)
            {
                res.Data.DiscountType = 2;
                res.Data.IsShow = true;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = discoutLog.Data.ID;
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                res.Data.RightsList.Add(rm);
                res.Data.ListTips = "";
                res.Code = 1;
                // 可用次数
                var tempTime = await GetLimitCount(baseInfo, request.BusiID, UUID, request.UID, request.CardTypeID, request.MallID);
                if (tempTime.Data != null)
                {
                    res.Data.Status = tempTime.Data.Item2.Item1;
                    res.Data.SelectedMaxCount = (int)tempTime.Data.Item2.Item2.Item1;
                    res.Data.ZgCanUseCount = tempTime.Data.Item2.Item2.Item2.CanUseCount;
                    res.Data.ZgHasUsedCount = tempTime.Data.Item2.Item2.Item2.HasUsedCount;
                }
                // 有发放记录，确保为可用，至少一次机会
                res.Data.Status = true;
                res.Data.SelectedMaxCount = res.Data.SelectedMaxCount == 0 ? 1 : res.Data.SelectedMaxCount;

                return res;
            }

            //可参与用户类型
            var userTypeLimit = await CheckUserIdentity(baseInfo, UUID, request.UID, request.CardTypeID, request.MallID);
            if (userTypeLimit.Code != 1 && userTypeLimit.Code != 2)
            {
                res.Code = Code.CodeEnum.RightNotExsit.GetValue();
                res.Message = userTypeLimit.Message;
                return res;
            }
            else if (userTypeLimit.Code == 1 && userTypeLimit.Data != null && userTypeLimit.Data.CardTypeID.HasValue)
            {
                request.CardTypeID = userTypeLimit.Data.CardTypeID.Value;
            }
            // 游客类
            if (userTypeLimit.Code == 2)
            {
                res.Data.DiscountType = 2;
                res.Data.IsShow = true;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = discoutLog.Data.ID;
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                res.Data.RightsList.Add(rm);
                res.Data.ListTips = "";
                res.Code = 1;
                // 可用次数
                res.Data.Status = false; // 次数是否可用
                res.Data.SelectedMaxCount = 0;
                return res;
            }

            var countRes = await GetLimitCount(baseInfo, request.BusiID, UUID, request.UID, request.CardTypeID, request.MallID);
            if (countRes.Code != 1 || (countRes.Code == 1 && countRes.Data != null && !countRes.Data.Item1))
            {
                res.Data.DiscountType = 2;
                res.Data.IsShow = countRes.Data.Item2.Item1; // 次数是否可用
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = discoutLog.Data.ID;
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                res.Data.RightsList.Add(rm);
                res.Data.ListTips = "";
                res.Code = 1;
                // 可用次数
                res.Data.Status = countRes.Data.Item2.Item1; // 次数是否可用
                res.Data.SelectedMaxCount = (int)countRes.Data.Item2.Item2.Item1;
                res.Data.ZgCanUseCount = countRes.Data.Item2.Item2.Item2.CanUseCount;
                res.Data.ZgHasUsedCount = countRes.Data.Item2.Item2.Item2.HasUsedCount;
                return res;
            }

            #endregion

            #region 高级条件

            if (baseInfo.AdvancedEnabled)
            {
                var enabledList = baseInfo.AdvancedTerms.Where(x => x.Enabled).ToList();
                if (enabledList?.Count > 0)
                {
                    var canUse = await CanUseByHigh(request, enabledList, baseInfo.AdvancedType, baseInfo.AdvancedCount);
                    if (canUse)
                    {
                        res = await CheckAndAdd(baseInfo, request, UUID, sceneType);
                        return res;
                    }
                    else
                    {
                        res.Data.IsShow = false;
                        res.Data.Status = false;
                        res.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        res.Message = "不符合高级限制条件";
                        return res;
                    }
                }
                else
                {
                    res = await CheckAndAdd(baseInfo, request, UUID, sceneType);
                    return res;
                }
            }
            else
            {
                res = await CheckAndAdd(baseInfo, request, UUID, sceneType);
                return res;
            }

            #endregion

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            try
            {
                string UUID = string.Empty;
                BusiType busiType = BusiType.Park;
                SceneType sceneType = SceneType.NULL;
                string SerialNo = string.Empty;
                try
                {
                    //扩展字段中获取参数
                    var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                    UUID = (string)extend["UUID"];
                    sceneType = (SceneType)((int)extend["SceneType"]);
                    busiType = (BusiType)((int)extend["BusiType"]);
                    SerialNo = (string)extend["SerialNo"];
                }
                catch { }

                // 获取基础配置信息
                //var baseInfo = await baseConfigInfoRepo.GetModel(request.BusinessID, busiType, request.MallID);
                var baseInfo = await LocalCache<BaseConfigInfo>.Instance().GetCache($"{request.MallID}_{busiType.GetValue()}_{request.BusiID}_baseset", async () =>
                {
                    return await GetBaseConfigInfo(request.BusiID, busiType, request.MallID);
                });
                if (baseInfo != null && !baseInfo.Enabled)
                {
                    result.Data = new DeductRightsModel();
                    result.Data.IsSuc = true;
                    result.Data.RightsID = "";
                    return result;
                }

                if (!string.IsNullOrWhiteSpace(SerialNo))
                {
                    var oldDeduct = await zgDiscountUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.BusiType == busiType && x.SceneID == sceneType
               && x.BusinessID == request.BusinessID && x.SerialNo == SerialNo && !x.IsDel && x.Status == Park.Enum.Status.Freezed
               , readPreference: ReadPreference.PrimaryPreferred);
                    if (oldDeduct != null)
                    {
                        result.Data = new DeductRightsModel();
                        result.Data.IsSuc = true;
                        result.Data.RightsID = oldDeduct.ID;
                        return result;
                    }
                }
                // 获取优惠项
                ZGDiscountUseInfo logItem = await CheckAndDeduct(request, busiType, UUID, sceneType);
                if (logItem == null)
                {
                    result.Code = (int)CodeEnum.Fail;
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                await zgDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID
               , x => x.Set(m => m.Status, Park.Enum.Status.Freezed).Set(m => m.SerialNo, SerialNo)
               .Set(m => m.UpdateTime, DateTime.Now));
                result.Data = new DeductRightsModel();
                result.Data.IsSuc = true;
                result.Data.RightsID = logItem.ID;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            result.Code = 0;
            try
            {
                if (!string.IsNullOrWhiteSpace(request.RightsID))
                {
                    // 获取优惠项
                    await zgDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.ID == request.RightsID,
                        x => x.Set(m => m.Status, Park.Enum.Status.Normal));
                    result.Code = 1;
                }
                else if (!string.IsNullOrWhiteSpace(request.OrderRecord))
                {
                    string UUID = string.Empty;
                    BusiType busiType = BusiType.Park;
                    SceneType sceneType = SceneType.NULL;
                    string SerialNo = string.Empty;
                    try
                    {
                        //扩展字段中获取参数
                        var extend = request.OrderRecord.Split('_');
                        sceneType = (SceneType)(int.Parse(extend[1]));
                        busiType = (BusiType)(int.Parse(extend[0]));
                        SerialNo = extend[2];
                        UUID = extend[3];

                        // 获取基础配置信息
                        //var baseInfo = await baseConfigInfoRepo.GetModel(request.BusinessID, busiType, request.MallID);
                        var baseInfo = await LocalCache<BaseConfigInfo>.Instance().GetCache($"{request.MallID}_{busiType.GetValue()}_{request.BusinessID}_baseset", async () =>
                        {
                            return await GetBaseConfigInfo(request.BusinessID, busiType, request.MallID);
                        });
                        if (baseInfo != null && !baseInfo.Enabled)
                        {
                            result.Code = 1;
                            return result;
                        }

                        if (request.UID > 0)
                        {
                            var modelT = await zgDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.UID == request.UID
                            && x.BusinessID == request.BusinessID && x.BusiType == busiType && x.SceneID == sceneType
                            && x.SerialNo == SerialNo,
                      x => x.Set(m => m.Status, Park.Enum.Status.Normal));
                            result.Code = 1;
                        }
                        else if (!string.IsNullOrWhiteSpace(UUID))
                        {
                            var modelT = await zgDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.UUID == UUID
                           && x.BusinessID == request.BusinessID && x.BusiType == busiType && x.SceneID == sceneType && x.SerialNo == SerialNo,
                     x => x.Set(m => m.Status, Park.Enum.Status.Normal));
                            result.Code = 1;
                        }
                    }
                    catch { }
                }

            }
            catch { }

            return result;
        }


    }
}
