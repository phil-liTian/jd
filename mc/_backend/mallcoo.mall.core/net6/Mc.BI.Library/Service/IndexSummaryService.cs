using Mc.BI.Library.Model;
using Mc.BI.Library.Repository;
using Mc.CacheEntity;
using Mc.Mall.Cache;
using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Service
{
    /// <summary>
    /// MP-首页汇总统计
    /// </summary>
    public class IndexSummaryService
    {
        #region 实例化
        /// <summary>
        /// MallRepository
        /// </summary>
        private MallRepository mallRepository => RepositoryContainer.Resolve<MallRepository>();

        /// <summary>
        /// AppUserRegisterDailyCountRepository
        /// </summary>
        private AppUserRegisterDailyCountRepository appUserRegisterDailyCountRepository => RepositoryContainer.Resolve<AppUserRegisterDailyCountRepository>();

        /// <summary>
        /// CardMemberDailyCountRepository
        /// </summary>
        private CardMemberDailyCountRepository cardMemberDailyCountRepository => RepositoryContainer.Resolve<CardMemberDailyCountRepository>();

        /// <summary>
        /// TotalStatsRepository
        /// </summary>
        private TotalStatsRepository totalStatsRepository => RepositoryContainer.Resolve<TotalStatsRepository>();

        /// <summary>
        /// MemberBonusChangeDailyRepository
        /// </summary>
        private MemberBonusChangeDailyRepository memberBonusChangeDailyRepository => RepositoryContainer.Resolve<MemberBonusChangeDailyRepository>();

        /// <summary>
        /// CardVoucherTypeCountRepository
        /// </summary>
        private CardVoucherTypeCountRepository cardVoucherTypeCountRepository => RepositoryContainer.Resolve<CardVoucherTypeCountRepository>();


        /// <summary>
        /// GrouponDailyCountV2Repository
        /// </summary>
        private GrouponDailyCountV2Repository grouponDailyCountV2Repository => RepositoryContainer.Resolve<GrouponDailyCountV2Repository>();

        /// <summary>
        /// ParkingDailyCountRepository
        /// </summary>
        private ParkingDailyCountRepository parkingDailyCountRepository => RepositoryContainer.Resolve<ParkingDailyCountRepository>();

        /// <summary>
        /// MemberBonusUseDailyRepository
        /// </summary>
        private MemberBonusUseDailyRepository memberBonusUseDailyRepository => RepositoryContainer.Resolve<MemberBonusUseDailyRepository>();

        #endregion


        /// <summary>
        /// 获取汇总数据
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetIndexSummaryData(long mallID)
        {
            var finalSummaryData = new IndexSummaryModel();
            try
            {
                //先从缓存中取数据
                var finalSummaryDataCache = await IndexSummaryCache.Instance.GetAsync(mallID);
                if (finalSummaryDataCache != null)
                {
                    finalSummaryData = Mc.Util.ModelConverter.ConvertObject<IndexSummary_CE, IndexSummaryModel>(finalSummaryDataCache);
                }
                else
                {
                    int? TillNow_WXCount = null;
                    int ThisYear_FollowCount = 0;
                    long TillNow_MemberCount = 0;
                    long ThisYear_MemberCount = 0;
                    long ThisYear_AddBonus = 0;
                    long ThisYear_UseBonus = 0;
                    int ThisYear_RecieveCount = 0;
                    int ThisYear_VerificateCount = 0;
                    decimal ThisYear_VerificateRate = 0;
                    int ThisYear_SaleCount = 0;
                    double ThisYear_SaleAmount = 0;
                    int ThisYear_AmontTimes = 0;
                    double ThisYear_OrderPrice = 0;
                    long ThisYear_GiftBonus = 0;
                    long ThisYear_GiftNumber = 0;
                    try
                    {
                        var appUserData = await GetAppUserData(mallID);//用户
                        TillNow_WXCount = appUserData.TillNow_WXCount;
                        ThisYear_FollowCount = appUserData.ThisYear_FollowCount;
                    }
                    catch (Exception  e) {
                    }
                    try
                    {
                        var cardMemberData = await GetCardMemberDataV2(mallID);//会员
                        TillNow_MemberCount = cardMemberData.TillNow_MemberCount;
                        ThisYear_MemberCount = cardMemberData.ThisYear_MemberCount;
                    }
                    catch (Exception  e) {
                    }
                    try
                    {
                        var memberBonusData = await GetMemberBonusData(mallID);//会员积分
                        ThisYear_AddBonus = memberBonusData.ThisYear_AddBonus;
                        ThisYear_UseBonus = memberBonusData.ThisYear_UseBonus;
                    }
                    catch (Exception ) {
                    }
                    try
                    {
                        var cardVoucherData = await GetCardVoucherDataV2(mallID);//券
                        ThisYear_RecieveCount = cardVoucherData.ThisYear_RecieveCount;
                        ThisYear_VerificateCount = cardVoucherData.ThisYear_VerificateCount;
                        ThisYear_VerificateRate = cardVoucherData.ThisYear_VerificateRate;
                    }
                    catch (Exception ) {
                    }
                    try
                    {
                        var grouponData = await GetGrouponData(mallID);//团购
                        ThisYear_SaleCount = grouponData.ThisYear_SaleCount;
                        ThisYear_SaleAmount = grouponData.ThisYear_SaleAmount;
                    }
                    catch (Exception) {
                    }
                    try
                    {
                        var parkingData = await GetParkingData(mallID);//车场
                        ThisYear_AmontTimes = parkingData.ThisYear_AmontTimes;
                        ThisYear_OrderPrice = parkingData.ThisYear_OrderPrice;
                    }
                    catch (Exception) {
                    }
                    try
                    {
                        var memberGiftUseData = await GetMemberGiftUseData(mallID);//积分换礼
                        ThisYear_GiftBonus = memberGiftUseData.ThisYear_GiftBonus;
                        ThisYear_GiftNumber = memberGiftUseData.ThisYear_GiftNumber;
                    }
                    catch (Exception) {
                    }

                    finalSummaryData = new IndexSummaryModel()
                    {
                        //MallID
                        MallID = mallID,

                        //
                        TillNow_WXCount = TillNow_WXCount,
                        ThisYear_FollowCount = ThisYear_FollowCount,
                        //
                        TillNow_MemberCount = TillNow_MemberCount,
                        ThisYear_MemberCount = ThisYear_MemberCount,
                        //
                        ThisYear_AddBonus = ThisYear_AddBonus,
                        ThisYear_UseBonus = ThisYear_UseBonus,
                        //
                        ThisYear_RecieveCount = ThisYear_RecieveCount,
                        ThisYear_VerificateCount = ThisYear_VerificateCount,
                        ThisYear_VerificateRate = ThisYear_VerificateRate,
                        //
                        ThisYear_SaleCount = ThisYear_SaleCount,
                        ThisYear_SaleAmount = ThisYear_SaleAmount,
                        //
                        ThisYear_AmontTimes = ThisYear_AmontTimes,
                        ThisYear_OrderPrice = ThisYear_OrderPrice,
                        //
                        ThisYear_GiftBonus = ThisYear_GiftBonus,
                        ThisYear_GiftNumber = ThisYear_GiftNumber,
                    };

                    //写入缓存
                    finalSummaryDataCache = Mc.Util.ModelConverter.ConvertObject<IndexSummaryModel, IndexSummary_CE>(finalSummaryData);
                    await IndexSummaryCache.Instance.SetAsync(finalSummaryDataCache);
                }
            }
            catch(Exception e) {

            }

            return finalSummaryData;
        }

        /// <summary>
        /// 获取汇总数据-用户
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetAppUserData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;
            var lastDate = Convert.ToDateTime(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));

            var listTillNow = await appUserRegisterDailyCountRepository.GetByDate(mallID, lastDate);
            var listThisYear = await appUserRegisterDailyCountRepository.GetListByDate(mallID, startDate: newYear, endDate: now);

            return new IndexSummaryModel()
            {
                TillNow_WXCount = listTillNow == null? 0: listTillNow.WXCount,
                ThisYear_FollowCount = listThisYear.Sum(x => x.FollowCount).Value
            };
        }

        /// <summary>
        /// 获取汇总数据-会员
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetCardMemberData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;

            var listTillNow = await cardMemberDailyCountRepository.GetListByDate(mallID, endDate: now);
            var listThisYear = await cardMemberDailyCountRepository.GetListByDate(mallID, startDate: newYear, endDate: now);

            return new IndexSummaryModel()
            {
                TillNow_MemberCount = listTillNow.Sum(x => x.Count),
                ThisYear_MemberCount = listThisYear.Sum(x => x.Count)
            };
        }

        /// <summary>
        /// 获取汇总数据-会员
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetCardMemberDataV2(long mallID)
        {
            var totalStats = await totalStatsRepository.GetByMallID(mallID);

            return new IndexSummaryModel()
            {
                TillNow_MemberCount = totalStats==null?0:totalStats.MemberCount,
                ThisYear_MemberCount = totalStats == null ? 0 : totalStats.MemberCountCurrentYear
            };
        }

        /// <summary>
        /// 获取汇总数据-会员积分
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetMemberBonusData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;

            var listThisYear = await memberBonusChangeDailyRepository.GetListByDate(mallID, startDate: newYear, endDate: now);

            return new IndexSummaryModel()
            {
                ThisYear_AddBonus = listThisYear.Sum(x => x.AddBonus).Value,
                ThisYear_UseBonus = listThisYear.Sum(x => x.UseBonus).Value
            };
        }

        /// <summary>
        /// 获取汇总数据-券
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetCardVoucherData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;

            var listThisYear = await cardVoucherTypeCountRepository.GetListByDate(mallID, startDate: newYear, endDate: now);

            int thisYear_RecieveCount = listThisYear.Sum(x => x.RecieveCount).Value;
            int thisYear_VerificateCount = listThisYear.Sum(x => x.VerificateCount).Value;
            decimal thisYear_VerificateRate = 0;

            if (thisYear_RecieveCount > 0 && thisYear_VerificateCount > 0)
            {
                thisYear_VerificateRate = decimal.Round((decimal)thisYear_VerificateCount / (decimal)thisYear_RecieveCount * (decimal)100, 2) ;
            }

            return new IndexSummaryModel()
            {
                ThisYear_RecieveCount = thisYear_RecieveCount,
                ThisYear_VerificateCount = thisYear_VerificateCount,
                ThisYear_VerificateRate= thisYear_VerificateRate
            };
        }


        /// <summary>
        /// 获取汇总数据-券V2
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetCardVoucherDataV2(long mallID)
        {
            var totalStats = await totalStatsRepository.GetByMallID(mallID);
            int thisYear_RecieveCount = totalStats!=null ?(int)totalStats.CardVoucherRecieveCountCurrentYear:0;
            int thisYear_VerificateCount = totalStats != null ? (int)totalStats.CardVoucherVerificateCountCurrentYear:0;
            decimal thisYear_VerificateRate = 0;

            if (thisYear_RecieveCount > 0 && thisYear_VerificateCount > 0)
            {
                thisYear_VerificateRate = decimal.Round((decimal)thisYear_VerificateCount / (decimal)thisYear_RecieveCount * (decimal)100, 2);
            }

            return new IndexSummaryModel()
            {
                ThisYear_RecieveCount = thisYear_RecieveCount,
                ThisYear_VerificateCount = thisYear_VerificateCount,
                ThisYear_VerificateRate = thisYear_VerificateRate
            };
        }

        /// <summary>
        /// 获取汇总数据-团购
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetGrouponData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;

            var listThisYear = await grouponDailyCountV2Repository.GetListByDate(mallID, startDate: newYear, endDate: now);

            return new IndexSummaryModel()
            {
                ThisYear_SaleCount = listThisYear.Sum(x => x.SaleCount).Value,
                ThisYear_SaleAmount = listThisYear.Sum(x => x.SaleAmount).Value
            };
        }

        /// <summary>
        /// 获取汇总数据-车场
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetParkingData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;

            var listThisYear = await parkingDailyCountRepository.GetListByDate(mallID, startDate: newYear, endDate: now);

            return new IndexSummaryModel()
            {
                ThisYear_AmontTimes = listThisYear.Sum(x => x.AmontTimes).Value,
                ThisYear_OrderPrice = listThisYear.Sum(x => x.OrderPrice).Value
            };
        }

        /// <summary>
        /// 获取汇总数据-积分换礼
        /// </summary>
        /// <returns></returns>
        public async Task<IndexSummaryModel> GetMemberGiftUseData(long mallID)
        {
            var newYear = new DateTime(DateTime.Now.Year, 1, 1);
            var now = DateTime.Now;

            var listThisYear = await memberBonusUseDailyRepository.GetListByDate(mallID, startDate: newYear, endDate: now);

            return new IndexSummaryModel()
            {
                ThisYear_GiftBonus = listThisYear.Sum(x => x.GiftBonus).Value,
                ThisYear_GiftNumber = listThisYear.Sum(x => x.GiftNumber).Value
            };
        }


    }

}
