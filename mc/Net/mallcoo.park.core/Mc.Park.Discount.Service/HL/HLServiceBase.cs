using MallCoo.Framework.MongoDB;
using Mc.Mall.Code;
using Mc.OPService.ContractModel.WxCard;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.Repository;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class HLServiceBase : BaseDiscountService
    {
        HengLongLimitRightRepo hengLongLimitRightRepo = RepositoryContainer.Resolve<HengLongLimitRightRepo>();
        HengLongMallSetRepo hengLongMallSetRepo = RepositoryContainer.Resolve<HengLongMallSetRepo>();

        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <returns></returns>
        protected async Task<HengLongLimitRight> GetRightSet()
        {
            var rightsSet = await hengLongLimitRightRepo.GetListAsync(limit: 1, sortExp: x => x.CreatTime, sortType: SortType.Descending);
            return rightsSet.FirstOrDefault();
        }



        protected async Task<HengLongMallSet> GetModel()
        {
            var list = await hengLongMallSetRepo.GetListAsync();
            var model = list.FirstOrDefault();
            return model;
        }

        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountUsedInfo(long mallID, long parkID, HengLongLimitRight config, string plateNo, long uid, string cardCode, string prefixT = "",
           string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            List<long> mallIDList = new List<long>();
            // 获取限制mallid集合
            var model = await GetModel();
            if (model == null)
            {
                mallIDList.Add(mallID);
            }
            else
            {
                mallIDList = model.MallIDList;
            }
            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "HenglongCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (LockTakeWait(prefix, value, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                {
                    try
                    {
                        // 会员
                        var checkUserOnePlateRes = await CheckByUser(mallIDList, parkID, uid, plateNo, cardCode, config, (order != null ? order.OrderTradeNo : ""));
                        if (checkUserOnePlateRes.Code != 1)
                        {
                            result.Data.IsShow = true;
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(checkUserOnePlateRes.Message) ? checkUserOnePlateRes.Message : "您已经享受过优惠了";
                            result.Data.RightsList.Add(new RightsModel());
                            result.Code = checkUserOnePlateRes.Code;
                            result.Message = checkUserOnePlateRes.Message;
                            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                        }

                        // 车牌
                        var checkByPlate = await CheckByPlate(mallIDList, parkID, uid, plateNo, config, (order != null ? order.OrderTradeNo : ""));
                        if (checkByPlate.Code != 1)
                        {
                            result.Data.IsShow = true;
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(checkByPlate.Message) ? checkByPlate.Message : "该车牌今日已使用会员权益优惠";
                            result.Data.RightsList.Add(new RightsModel());
                            result.Code = checkByPlate.Code;
                            result.Message = checkByPlate.Message;
                            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                        }
                        if (order != null && func != null && insertModel != null)
                        {
                            IDResult = (await func(order, insertModel)).ID;
                        }
                    }
                    catch (Exception ex) { }
                    finally
                    {
                        Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                        Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                    }
                }
                else
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"该会员({plateNo})使用权益系统未分配";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({uid})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
        }

        /// <summary>
        /// 限制单人 单月
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="useLimit"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(List<long> mallID, long parkID, long uid, string plateNo, string cardCode, HengLongLimitRight config, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按会员卡等级配置，限制
            long useLimitByCard = 0;
            if (config.CardLimitSettingConfigs?.Count > 0)
            {
                #region 按会员卡等级配置，限制
                var cardIDItem = config.CardLimitSettingConfigs.FirstOrDefault(x => x.CardCode == cardCode);
                if (cardIDItem != null)
                {
                    if (cardIDItem.LimitType == 1)
                    {
                        useLimitByCard = cardIDItem.LimitValue;
                        DateTime now = DateTime.Now;
                        DateTime startOfMonth = new DateTime(now.Year, now.Month, 1);
                        DateTime endOfMonth = startOfMonth.AddMonths(1).AddSeconds(-1);
                        var useRecord = await jmRightUseInfoRepo.GetRecordListByMallList(mallID, 0, uid, "", startOfMonth, endOfMonth, orderTradeNo: orderTradeNo);
                        if (useRecord?.Count > 0)
                        {
                            List<string> plateNoList = new List<string>();
                            var useRecordModel = useRecord.Where(x => x.PlateNo == plateNo).FirstOrDefault();
                            if (useRecordModel != null)//同车牌不判权益
                            {
                            }
                            else
                            {
                                var userInfoList = useRecord.GroupBy(n => n.OrderTradeNo).ToList();
                                foreach (var item in userInfoList)
                                {
                                    foreach (var person in item)
                                    {
                                        if (!plateNoList.Contains(person.PlateNo))
                                        {
                                            plateNoList.Add(person.PlateNo);
                                        }
                                    }
                                }
                                if (plateNoList.Count >= cardIDItem.LimitValue)
                                {
                                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                                    result.Message = $"账户车牌限额满,如需帮助请联系保安/客服";
                                }
                            }
                        }
                    }
                    
                }
                #endregion
                
            }

            return result;
        }

        /// <summary>
        /// 限制车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(List<long> mallID, long parkID, long uid, string plateNo, HengLongLimitRight config, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 单车权益使用限制
            if (config.UserLimitType == 1)
            {
                // 每天车牌 / 每天会员
                //查询该车牌当天的优惠使用记录
                var useInfoList = await jmRightUseInfoRepo.GetRecordListByMallList(mallID, 0, 0, plateNo, orderTradeNo: orderTradeNo);
                if (useInfoList?.Count > 0)
                {
                    List<long> userList = new List<long>();
                    var useRecordModel = useInfoList.Where(x => x.UID == uid).FirstOrDefault();
                    if (useRecordModel != null)//同用户不判权益
                    {
                    }
                    else
                    {
                        var plateNoInfoList = useInfoList.GroupBy(n => n.OrderTradeNo).ToList();
                        foreach (var item in plateNoInfoList)
                        {
                            foreach (var person in item)
                            {
                                if (!userList.Contains(person.UID))
                                {
                                    userList.Add(person.UID);
                                }
                            }
                        }
                        if (userList.Count >= config.UserLimitValue)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = $"该车牌已达当日可使用优惠会员账户上限";
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 插入记录,注意订单号排重
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task<JMRightUseInfo> InsertDiscountUseInfo(ParkFeeOrder order, InsertXtdDiscountUseInfoModel useModel)
        {
            JMRightUseInfo useInfo = new JMRightUseInfo();
            useInfo.MallID = order.MallID;
            useInfo.ParkID = order.ParkID;
            useInfo.PlateNo = order.PlateNo;
            useInfo.UID = order.UID;
            useInfo.OrderTradeNo = order.OrderTradeNo;
            useInfo.RightID = useModel.rightIds;
            useInfo.DiscountType = 1;
            useInfo.Status = Park.Enum.Status.Freezed;
            var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo, useInfo, true);
            return model;
        }

        protected class InsertXtdDiscountUseInfoModel
        {
            public string rightID { get; set; }
            public int minutes { get; set; }
            public int amount { get; set; }
            public string rightIds { get; set; }
            public string orderRecord { get; set; }
            public string identify { get; set; }
            public int type { get; set; }
        }

        private bool LockTakeWait(string prefix, string value, int lockExpirySeconds = 1, double waitLockSeconds = 1.1)
        {
            //间隔等待50毫秒
            int waitIntervalMs = 50;

            DateTime begin = DateTime.Now;

            while (true)
            {
                //循环获取取锁
                if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, lockExpirySeconds))
                {
                    return true;
                }

                //不等待锁则返回
                if (waitLockSeconds == 0) break;

                //超过等待时间，则不再等待
                if ((DateTime.Now - begin).TotalSeconds >= waitLockSeconds) break;

                System.Threading.Thread.Sleep(waitIntervalMs);
            }
            return false;

        }


        public bool canTest(string mobile)
        {
            return mobile == "15201934781" || mobile == "152019347810";
        }

    }
}
