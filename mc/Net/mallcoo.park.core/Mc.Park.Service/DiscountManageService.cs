using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class DiscountManageService : BasicParkService
    {
        /// <summary>
        /// 根据商场ID和用户信息发放立减权益     
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<GrantReductionResponse> GrantReduction(long mallID, long uid, string UUID)
        {
            GrantReductionResponse result = new GrantReductionResponse();
            result.Data = new GrantReductionModel() { };
            try
            {
                var reduction = await randomReductionRepo.GetAsync(x => x.MallID == mallID);
                if (reduction == null)
                {
                    result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                    result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                    return result;
                }



            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        #region 辅助

        /// <summary>
        /// 获取随机金额，并产生对应的记录
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Tuple<string, int>> GetAmount(ParkRandomReduction config, long UID, string UUID)
        {
            int Amount = 0;
            string ID = string.Empty;
            bool flag = false;
            List<int> hasRandomItem = new List<int>();
            
            //获取随机立减规则
            var randomItemList = await randomItemRepo.GetRandomItemList(config.MallID);
            if (randomItemList?.Count > 0)
            {
                var count = randomItemList.Count;
                do
                {
                    var randomItem = GetRandomItem(count);
                    if (!hasRandomItem.Contains(randomItem))
                    {
                        var item = randomItemList[randomItem];
                        hasRandomItem.Add(randomItem);
                        var tempResult = await GetItem(item, UID, UUID, config);
                        if (tempResult.Item1)
                        {
                            ID = tempResult.Item2.Item1;
                            Amount = tempResult.Item2.Item2;
                        }
                        flag = tempResult.Item1 || (hasRandomItem.Count == count);
                    }
                } while (!flag);
            }

            return new Tuple<string, int>(ID, Amount);
        }

        private async Task<Tuple<bool, Tuple<string, int>>> GetItem(RandomItem item, long UID, string UUID, ParkRandomReduction config)
        {
            var leftAmount = item.LeftBudget;
            if (leftAmount < item.BugdegMin)
            {
                return new Tuple<bool, Tuple<string, int>>(false, new Tuple<string, int>("", 0));
            }
            leftAmount = leftAmount > item.BugdegMax ? item.BugdegMax : leftAmount;
            Random random = new Random(Guid.NewGuid().GetHashCode());
            var rAmount = random.Next(item.BugdegMin, leftAmount);
            // 预算需要进行直接扣减,更新一下预算值,此处考虑用一下分布式锁
            var rTemp = await randomItemRepo.OperateRandomItem(item.ID, rAmount);
            if (rTemp)
            {
                // 记录表
                var itemLog = await randomReductionUseInfoRepo.AddModel(new RandomReductionUseInfo()
                {
                    RandomItemID = item.ID,
                    Amount = rAmount,
                    MallID = item.MallID,
                    Status = Park.Enum.Status.Normal,
                    CreateTime = DateTime.Now,
                    UID = UID,
                    UUID = UUID,
                    isByOther = true,
                    DateValidityType = config.DateValidityType,
                    ConvertTimeType = config.ConvertTimeType,
                    OtherStartTime = config.StartTime,
                    OtherEndTime = config.EndTime,
                    Days = config.Days,
                });
                return new Tuple<bool, Tuple<string, int>>(true, new Tuple<string, int>(itemLog.ID, rAmount));
            }

            return new Tuple<bool, Tuple<string, int>>(false, new Tuple<string, int>("", 0));
        }

        private int GetRandomItem(int max)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            var rI = random.Next(0, max);
            return rI;
        }

        #endregion

        #region

        /// <summary>
        /// 处理过期停车减免
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GrantReductionResponse> HandleShopReduction()
        {
            GrantReductionResponse res = new GrantReductionResponse();
            int hours = ConfigUtil.EnvironmentType == 2 ? -1440 : -10;
            var list = await shopReductionFactoryRepo.GetOverDateList(hours, 1, 1000);
            if (list?.Count > 0)
            {
                foreach(var item in list)
                {
                    // 修改状态，归还预算，生成一笔退回记录, 天统计去除
                    await shopReductionFactoryRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x =>
                    x.Set(m => m.Status, RightsStatus.Returned).Set(m => m.UpdateTime, DateTime.Now));
                    await shopReductionBudgetRepo.OperateItem(item.MallID, item.ShopID, item.Amount, false);
                    await shopReductionDayStatisticRepo.OperateItem(item.MallID, item.ShopID, item.Amount, item.CreateTime);
                    await shopReductionFactoryRepo.InsertAsync(new ShopReduction()
                    {
                        OperateID = 0,
                        Operator = "系统操作",
                        OperateTime = DateTime.Now,
                        OrderTradeNo = item.OrderTradeNo,
                        OperateType = OperateType.Overdue,
                        Amount = item.Amount,
                        PlateNo = item.PlateNo,
                        MallID = item.MallID,
                        MallName = item.MallName,
                        ShopID = item.ShopID,
                        ShopName = item.ShopName,
                        OperationIdentity = item.OperationIdentity
                    });
                }
            }

            return res;
        }

        #endregion
    }
}
