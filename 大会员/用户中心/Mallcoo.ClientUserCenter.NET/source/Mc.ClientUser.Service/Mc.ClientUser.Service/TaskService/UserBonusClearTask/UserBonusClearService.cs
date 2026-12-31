using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.ClientUser.Entity;
using Mc.Mall.Code;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Service.TaskService.UserBonusClearTask
{
    public class UserBonusClearService
    {
        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static BonusClearRuleRepo bonusClearRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearRuleRepo>();
            }
        }

        private static UserBonusClearHistoryRepo userBonusClearHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusClearHistoryRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        #endregion

        public static async Task UserBonusClearJob()
        {
            DateTime currentTime = DateTime.Now;
            //if (currentTime < currentTime.Date.AddHours(2))
            //    return;

            //积分清零集合
            var clearRuleList = await bonusClearRuleRepo.GetList();
            if (clearRuleList == null || clearRuleList.Count == 0)
                return;

            foreach (var item in clearRuleList)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == item.MallID && t.CRMType == 1 && t.IsThirdCRM == false);
                //if (mallCardSetting == null || mallCardSetting.IsThirdCRM == true || mallCardSetting.CRMType==3|| mallCardSetting.CRMType==4 || mallCardSetting.CRMType==2)
                if (mallCardSetting == null)
                {
                    continue;
                }

                if ((item.ClearTime.Month == currentTime.Month && item.ClearTime.Day == currentTime.Day) || (item.ClearTime.Month == 2 && item.ClearTime.Month == currentTime.Month && item.ClearTime.Day == 29 && currentTime.Day == 28))
                {
                    var days = item.ClearEndTime.Day;
                    if (item.ClearEndTime.Month == 2 && item.ClearEndTime.Day == 29)
                    {
                        if ((currentTime.Year % 4 == 0 && currentTime.Year % 100 != 0) || currentTime.Year % 400 == 0)
                        {

                        }
                        else
                        {
                            days = 28;
                        }
                    }
                    DateTime date = new DateTime(currentTime.Year, item.ClearEndTime.Month, days);
                    DateTime clearEndTime = date.Date.AddYears(-(int)item.ClearYear);

                    long mcid = 0;
                    do
                    {
                        var mallcardlist = await mallCardRepo.GetListAsync(filterExp: t => t.MallID == item.MallID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal && t.ID > mcid, sortExp: t => t.ID, sortType: SortType.Ascending, limit: 5000);
                        if (mallcardlist == null || mallcardlist.Count == 0)
                            break;

                        mcid = mallcardlist.OrderBy(t => t.ID).LastOrDefault().ID;
                        Parallel.ForEach(mallcardlist, new ParallelOptions { MaxDegreeOfParallelism = 5 }, (mc) =>
                            {
                                //foreach (var mc in mallcardlist)
                                {
                                    Mc.ClientUser.Service.ContractModel.BonusClearRequest request = new Mc.ClientUser.Service.ContractModel.BonusClearRequest()
                                    {
                                        MallID = mc.MallID,
                                        UserID = mc.UID,
                                        BonusClearRuleID = item.ID,
                                        ClearEndTime = clearEndTime,
                                        Bonus = mc.Bonus,
                                        IsClear = true
                                    };

                                    BonusService.BonusClear(request).Wait();
                                    ////获取用户积分清零历史记录
                                    //var clearHistory = await userBonusClearHistoryRepo.GetAsync(t => t.MallID == mc.MallID && t.UserID == mc.UID, sortExp: x => x.ClearTime, sortType: MongoDB.Repository.SortType.Descending);

                                    //if (clearHistory == null || (clearHistory != null && clearHistory.ClearTime.HasValue && clearHistory.ClearTime.Value < clearEndTime))
                                    //{
                                    //    //获取会员清零截止日期之后的获得积分变更历史
                                    //    var clearRearBonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == mc.UID && t.MallID == mc.MallID && t.CalculateTime >= clearEndTime && t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });

                                    //    double lastTotalBonus = (clearRearBonusHistoryList != null && clearRearBonusHistoryList.Count > 0 ? clearRearBonusHistoryList.Sum(t => t.RealBonus) : 0);

                                    //    //用户可用积分大于截止日期之后的获得积分
                                    //    if (mc.Bonus > lastTotalBonus)
                                    //    {
                                    //        double clearBonus = mc.Bonus - lastTotalBonus;
                                    //        //if (lastTotalBonus <= 0)
                                    //        //    clearBonus = mc.Bonus;

                                    //        var createID = await userRepo.CreateIncIDAsync();
                                    //        Mc.ClientUser.Service.ContractModel.BonusPostRequest request = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                                    //        {
                                    //            MallID = mc.MallID,
                                    //            UserID = mc.UID,
                                    //            RefID = createID.ToString(),
                                    //            Bonus = -clearBonus,
                                    //            BonusAction = BonusAction.BonusClear_Redu
                                    //        };

                                    //        //积分（增减）变更操作
                                    //        var result = await Mc.ClientUser.Service.BonusService.ModifyVipBonus(request);
                                    //        if (result.Code == CodeEnum.Success.GetValue())
                                    //        {
                                    //            UserBonusClearHistory entity = new UserBonusClearHistory()
                                    //            {
                                    //                ID = createID,
                                    //                MallID = mc.MallID,
                                    //                UserID = mc.UID,
                                    //                BCID = item.ID,
                                    //                ClearBonus = -clearBonus,
                                    //                BeforeBonus = mc.Bonus,
                                    //                AfterBonus = result.Data != null ? result.Data.Bonus : 0,
                                    //                ClearTime = clearEndTime,
                                    //            };
                                    //            //生成用户积分清零历史记录
                                    //            await userBonusClearHistoryRepo.InsertAsync(entity);
                                    //        }
                                    //    }
                                    //}
                                }
                            });
                    } while (true);

                }
            }
        }
    }
}
