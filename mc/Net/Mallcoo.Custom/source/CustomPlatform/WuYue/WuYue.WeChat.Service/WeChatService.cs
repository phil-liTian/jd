using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository;


namespace WuYue.WeChat.Service
{
    public class WeChatService
    {
        #region Repository
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterDailyCountRepo;
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterWeeklyCountRepo;
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterMonthlyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatArticleCount> weChatArticleDailyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatArticleCount> weChatArticleWeeklyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatArticleCount> weChatArticleMonthlyCountRepo;
    
        #endregion
        private static Repository.Custom.MallInfoRepo mallInfoRepo => RepositoryContainer.Resolve<Repository.Custom.MallInfoRepo>();
        public WeChatService()
        {
            appUserRegisterDailyCountRepo = RepositoryContainer.Resolve<AppUserRegisterDailyCountRepo>();
            appUserRegisterWeeklyCountRepo = RepositoryContainer.Resolve<AppUserRegisterWeeklyCountRepo>();
            appUserRegisterMonthlyCountRepo = RepositoryContainer.Resolve<AppUserRegisterMonthlyCountRepo>();
            weChatArticleDailyCountRepo = RepositoryContainer.Resolve<WeChatArticleDailyCountRepo>();
            weChatArticleWeeklyCountRepo = RepositoryContainer.Resolve<WeChatArticleWeeklyCountRepo>();
            weChatArticleMonthlyCountRepo = RepositoryContainer.Resolve<WeChatArticleMonthlyCountRepo>();
        }

        private static WeChatArticleDetailCountRepo weChatArticleDetailCountRepo => RepositoryContainer.Resolve<WeChatArticleDetailCountRepo>();
        /// <summary>
        /// 公众号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, AppListItemModel>> GetAllAppDic(WeChatRequest request)
        {
            switch (request.DateType)
            {
                case "day":
                    //读取对应的Daily表
                    return await GetAllAppDaylyDic(request, appUserRegisterDailyCountRepo, weChatArticleDailyCountRepo);
                case "week":
                    //读取对应的Weekly表
                    return await GetAllAppWeeklyDic(request, appUserRegisterWeeklyCountRepo, weChatArticleWeeklyCountRepo);
                case "month":
                    return await GetAllAppMonthlyDic(request, appUserRegisterWeeklyCountRepo, weChatArticleWeeklyCountRepo);
                    //读取对应的Monthly表
                   
            }
            return new Dictionary<string, AppListItemModel>();
        }
        /// <summary>
        /// 公众号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AppListResponse> GetAllAppList(WeChatRequest request)
        {
            return new AppListResponse() { Data = (await GetAllAppDic(request)).Values };
        }


      
        public async Task<Dictionary<string, AppListItemModel>> GetAllAppDaylyDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegister, IStatisticsBaseRepository_Mongo<WeChatArticleCount> wechatArticleCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, AppListItemModel>();

            var appUserList = await appUserRegisterDailyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();


            foreach (var item in appUserList)
            {
                var key = $"{item.Date}_{item.MallID}";
                AppListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new AppListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.Date = item.Date;
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.FollowCount = item.FollowCount;
                _item.CancelCount = item.CancelCount;
                _item.WxCount = item.WXCount;
                _item.NetFollowCount = item.NetFollowCount;
                _item.CardOpenCount = item.CardOpenCount;

            }

            var appArticleList = await weChatArticleDailyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatArticleCount>();
         

            foreach (var item in appArticleList)
            {
                var key = $"{item.Date}_{item.MallID}";
                var totalDisPathCount = await weChatArticleDetailCountRepo.CountAsync(x => x.MallID == item.MallID && x.Date <= item.Date);
                var headLineCountList = await weChatArticleDetailCountRepo.GetListAsync(x => x.MallID == item.MallID && x.Date == item.Date  && x.ID.EndsWith("1"));
                var headLineCount = headLineCountList.Sum(x => x.ReadCount);
                var totalReadCountList = await weChatArticleDetailCountRepo.GetListAsync(x => x.MallID == item.MallID && x.Date == item.Date);
                var totalReadCount = totalReadCountList.Sum(x => x.ReadCount) + totalReadCountList.Sum(x => x.OriCount);
                var disPathCount = await weChatArticleDetailCountRepo.CountAsync(x => x.MallID == item.MallID && x.Date==item.Date);
                AppListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new AppListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.Date = item.Date;
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.ReadCount = totalReadCount;
                _item.DisPathCount = disPathCount;
                _item.TotalDisPathCount = totalDisPathCount;
                _item.HeadLineCount = headLineCount;
                if (disPathCount == 0)
                {
                    _item.AvgCount = 0;
                }
                else
                {
                    _item.AvgCount = totalReadCount / disPathCount;
                }
                

            }
            if (resultDic.Count() == 0)
            {
                //foreach (var item in request.MallIDs)
                //{
                //    AppListItemModel _item = new AppListItemModel();
                //    _item.CancelCount = 0;
                //    _item.CardOpenCount = 0;
                //    _item.FollowCount = 0;
                //    _item.NetFollowCount = 0;
                //    _item.ReadCount = 0;
                //    _item.WxCount = 0;
                //    _item.MallID = item;
                //    var res = await mallInfoRepo.GetAsync(o => o.MallID == item);
                //    _item.MallName = res.MallName;
                //    resultDic.Add(item, _item);
                //}
            }

            return resultDic;
        }

        public async Task<Dictionary<string, AppListItemModel>> GetAllAppWeeklyDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegister, IStatisticsBaseRepository_Mongo<WeChatArticleCount> wechatArticleCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var day = Convert.ToInt32(startDate.DayOfWeek.ToString("d"));
            if (day==0)
            {
                day = 7;
            }
            startDate = startDate.AddDays(1 - day);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, AppListItemModel>();

            var appUserList = await appUserRegisterWeeklyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();


            foreach (var item in appUserList)
            {
                var key = $"{item.Date}_{item.MallID}";
                AppListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new AppListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.FollowCount = item.FollowCount;
                _item.CancelCount = item.CancelCount;
                _item.WxCount = item.WXCount;
                _item.NetFollowCount = item.NetFollowCount;
                _item.CardOpenCount = item.CardOpenCount;
                _item.Date = item.Date;


            }

            var appArticleList = await weChatArticleWeeklyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatArticleCount>();

            foreach (var item in appArticleList)
            {
                var totalDisPathCount = await weChatArticleDetailCountRepo.CountAsync(x => x.MallID == item.MallID && x.Date < item.Date);
            
                var totalReadCountList = await weChatArticleDetailCountRepo.GetListAsync(x => x.MallID == item.MallID && x.Date <=item.Date&&x.Date>item.Date.AddDays(-7));
                var totalReadCount = totalReadCountList.Sum(x => x.ReadCount) + totalReadCountList.Sum(x => x.OriCount);
                var headLineCountList = await weChatArticleDetailCountRepo.GetListAsync(x => x.MallID == item.MallID && x.Date < item.Date && x.Date > item.Date.AddDays(-7) && x.ID.EndsWith("1"));
                var headLineCount = headLineCountList.Sum(x => x.ReadCount);
                var disPathCount = await weChatArticleDetailCountRepo.CountAsync(x => x.MallID == item.MallID && x.Date < DateTime.Now && x.Date > DateTime.Now.AddDays(-7));
                var key = $"{item.Date}_{item.MallID}";
                AppListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new AppListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.ReadCount = totalReadCount;
                _item.Date = item.Date;
                _item.DisPathCount = disPathCount;
                _item.TotalDisPathCount = totalDisPathCount;
                _item.HeadLineCount = headLineCount;
                if (disPathCount == 0)
                {
                    _item.AvgCount = 0;
                }
                else
                {
                    _item.AvgCount = totalReadCount / disPathCount;
                }
              
            }
            if (resultDic.Count() == 0)
            {
                foreach (var item in request.MallIDs)
                {
                    //AppListItemModel _item = new AppListItemModel();
                    //_item.CancelCount = 0;
                    //_item.CardOpenCount = 0;
                    //_item.FollowCount = 0;
                    //_item.NetFollowCount = 0;
                    //_item.ReadCount = 0;
                    //_item.WxCount = 0;
                    //_item.MallID = item;
                    //var res = await mallInfoRepo.GetAsync(o => o.MallID == item);
                    //_item.MallName = res.MallName;
                    //resultDic.Add(item, _item);
                }
            }

            return resultDic;
        }

        public async Task<Dictionary<string, AppListItemModel>> GetAllAppMonthlyDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegister, IStatisticsBaseRepository_Mongo<WeChatArticleCount> wechatArticleCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, AppListItemModel>();

            var appUserList = await appUserRegisterMonthlyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();


            foreach (var item in appUserList)
            {
                var key = $"{item.Date}_{item.MallID}";
                AppListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new AppListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.FollowCount = item.FollowCount;
                _item.CancelCount = item.CancelCount;
                _item.WxCount = item.WXCount;
                _item.NetFollowCount = item.NetFollowCount;
                _item.CardOpenCount = item.CardOpenCount;
                _item.Date = item.Date;


            }

            var appArticleList = await weChatArticleMonthlyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatArticleCount>();

            foreach (var item in appArticleList)
            {
                var totalDisPathCount = await weChatArticleDetailCountRepo.CountAsync(x => x.MallID == item.MallID && x.Date < item.Date);

                var totalReadCountList = await weChatArticleDetailCountRepo.GetListAsync(x => x.MallID == item.MallID && x.Date <= item.Date && x.Date > item.Date.AddDays(-30));
                var totalReadCount = totalReadCountList.Sum(x => x.ReadCount) + totalReadCountList.Sum(x => x.OriCount);
                var headLineCountList = await weChatArticleDetailCountRepo.GetListAsync(x => x.MallID == item.MallID && x.Date < item.Date && x.Date > item.Date.AddDays(-30) && x.ID.EndsWith("1"));
                var headLineCount = headLineCountList.Sum(x => x.ReadCount);
                var disPathCount = await weChatArticleDetailCountRepo.CountAsync(x => x.MallID == item.MallID && x.Date < DateTime.Now && x.Date > DateTime.Now.AddDays(-30));
                var key = $"{item.Date}_{item.MallID}";
                AppListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new AppListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.ReadCount = totalReadCount;
                _item.Date = item.Date;
                _item.DisPathCount = disPathCount;
                _item.TotalDisPathCount = totalDisPathCount;
                _item.HeadLineCount = headLineCount;
                if (disPathCount == 0)
                {
                    _item.AvgCount = 0;
                }
                else
                {
                    _item.AvgCount = totalReadCount / disPathCount;
                }
            }
            if (resultDic.Count() == 0)
            {
                //foreach (var item in request.MallIDs)
                //{
                //    AppListItemModel _item = new AppListItemModel();
                //    _item.CancelCount = 0;
                //    _item.CardOpenCount = 0;
                //    _item.FollowCount = 0;
                //    _item.NetFollowCount = 0;
                //    _item.ReadCount = 0;
                //    _item.WxCount = 0;
                //    _item.MallID = item;
                //    var res = await mallInfoRepo.GetAsync(o => o.MallID == item);
                //    _item.MallName = res.MallName;
                //    resultDic.Add(item, _item);
                //}
            }

            return resultDic;
        }
    }
}
