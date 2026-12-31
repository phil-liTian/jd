using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.ContractModel.WeChat;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository;

namespace WuYue.WeChat.Service
{
   public  class WeChatArticleDailyService
    {
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterDailyCountRepo;
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterWeeklyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatArticleCount> weChatArticleDailyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatArticleCount> weChatArticleWeeklyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatArticleCount> weChatArticleMonthlyCountRepo;
       
        

        public WeChatArticleDailyService()
        {
            weChatArticleDailyCountRepo = RepositoryContainer.Resolve<WeChatArticleDailyCountRepo>();
            weChatArticleWeeklyCountRepo = RepositoryContainer.Resolve<WeChatArticleWeeklyCountRepo>();
            weChatArticleMonthlyCountRepo = RepositoryContainer.Resolve<WeChatArticleMonthlyCountRepo>();
            
        }
        private static Repository.Custom.MallInfoRepo mallInfoRepo => RepositoryContainer.Resolve<Repository.Custom.MallInfoRepo>();
        private static WeChatArticleDetailCountRepo weChatArticleDetailCountRepo => RepositoryContainer.Resolve<WeChatArticleDetailCountRepo>();
        /// <summary>
        /// 订阅号
        /// </summary>
        private static Repository.Custom.WeChatArticleDailyCountRepo weChatArticleDailyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.WeChatArticleDailyCountRepo>();
        private static Repository.Custom.WeChatArticleWeeklyCountRepo weChatArticleWeeklyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.WeChatArticleWeeklyCountRepo>();
        private static Repository.Custom.WeChatArticleMonthlyCountRepo weChatArticleMonthlyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.WeChatArticleMonthlyCountRepo>();
        #region 
        public async Task<Dictionary<string, ArticleListItemModel>> GetAllArticleDic(WeChatRequest request)
        {
            switch (request.DateType)
            {
                case "day":
                    //读取对应的Daily表
                    return await GetAllArticleDayDic(request, weChatArticleDailyCountRepo);
                case "week":
                    //读取对应的Weekly表
                    return await GetAllArticleWeekDic(request, weChatArticleWeeklyCountRepo);
                case "month":
                    //读取对应的Monthly表
                    return await GetAllArticleMonthDic(request,weChatArticleMonthlyCountRepo);
                  
            }
            return new Dictionary<string, ArticleListItemModel>();
        }

        public async Task<ArticleListResponse> GetAllArticleList(WeChatRequest request)
        {
            return new ArticleListResponse() { Data = (await GetAllArticleDic(request)).Values };
        }


        public async Task<Dictionary<string, ArticleListItemModel>> GetAllArticleDayDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<WeChatArticleCount> wechatArticleCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, ArticleListItemModel>();

            var appArticleList = await weChatArticleDailyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatArticleCount>();
            foreach (var item in appArticleList.OrderByDescending(x=>x.Date))
            {
                var key = $"{item.Date}_{item.MallID}";
                ArticleListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new ArticleListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.ReadUser = item.ReadUser + _item.ReadUser;
                _item.ReadCount = item.ReadCount + _item.ReadCount;
                _item.OriUser = item.OriUser + _item.OriUser;
                _item.OriCount = item.OriCount + _item.OriCount;
                _item.ShareUser = item.ShareUser + _item.ShareUser;
                _item.ShareCount = item.ShareCount + _item.ShareCount;
                _item.CollectUser = item.CollectUser + _item.CollectUser;
                _item.CollectCount = item.CollectCount + _item.CollectCount;
                _item.Date = item.Date;
            }

            return resultDic;
        }


        public async Task<Dictionary<string, ArticleListItemModel>> GetAllArticleWeekDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<WeChatArticleCount> wechatArticleCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var day = Convert.ToInt32(startDate.DayOfWeek.ToString("d"));
            if (day == 0)
            {
                day = 7;
            }
            startDate = startDate.AddDays(1 - day);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, ArticleListItemModel>();
            var appArticleList = await weChatArticleWeeklyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatArticleCount>();
            foreach (var item in appArticleList.OrderByDescending(x=>x.Date))
            {
                var key = $"{item.Date}_{item.MallID}";
                ArticleListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new ArticleListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.ReadUser = item.ReadUser + _item.ReadUser;
                _item.ReadCount = item.ReadCount + _item.ReadCount;
                _item.OriUser = item.OriUser + _item.OriUser;
                _item.OriCount = item.OriCount + _item.OriCount;
                _item.ShareUser = item.ShareUser + _item.ShareUser;
                _item.ShareCount = item.ShareCount + _item.ShareCount;
                _item.CollectUser = item.CollectUser + _item.CollectUser;
                _item.CollectCount = item.CollectCount + _item.CollectCount;
                _item.Date = item.Date;
            }

            return resultDic;
        }
        public async Task<Dictionary<string, ArticleListItemModel>> GetAllArticleMonthDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<WeChatArticleCount> wechatArticleCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            startDate = Convert.ToDateTime(startDate.ToString("yyyy-MM-01"));
            var endDate = DateTime.Parse(request.EndDate).AddDays(10);
            var resultDic = new Dictionary<string, ArticleListItemModel>();
            var appArticleList = await weChatArticleMonthlyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatArticleCount>();
            foreach (var item in appArticleList.OrderByDescending(x=>x.Date))
            {
                var key = $"{item.Date}_{item.MallID}";
                ArticleListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new ArticleListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.ReadUser = item.ReadUser + _item.ReadUser;
                _item.ReadCount = item.ReadCount + _item.ReadCount;
                _item.OriUser = item.OriUser + _item.OriUser;
                _item.OriCount = item.OriCount + _item.OriCount;
                _item.ShareUser = item.ShareUser + _item.ShareUser;
                _item.ShareCount = item.ShareCount + _item.ShareCount;
                _item.CollectUser = item.CollectUser + _item.CollectUser;
                _item.CollectCount = item.CollectCount + _item.CollectCount;
                _item.Date = item.Date;
            }

            return resultDic;
        }

        public static async Task<int> GetAndSaveSubData(ContractModel.WeChat.BaseWeChatRequest request)
        {
            var res = await WXService.WXAPI<ContractModel.WeChat.GetArticleSummaryResponse, ContractModel.WeChat.GetArticleSummaryRequest>(new ContractModel.WeChat.GetArticleSummaryRequest(request: request));
            if (res.errcode == 0 && res.list.Count > 0)
            {
             

                var disPathCount = res.list.Count();

                var totalDisPathCount = weChatArticleDailyCountSubRepo.GetListAsync(x=>x.MallID==request.MallID && x.Date<DateTime.Now).Result.Count();
                var headLineCount = weChatArticleDailyCountSubRepo.GetListAsync(x => x.MallID == request.MallID && x.Date < DateTime.Now && x.Date > DateTime.Now.AddDays(-1) && x.ID.EndsWith("1")).Result.Count();

                res.list = res.list.GroupBy(x => x.ref_date).Select(x => new GetArticleSummaryModel { ref_date = x.Key, int_page_read_user = x.Sum(y => y.int_page_read_user), int_page_read_count = x.Sum(y => y.int_page_read_count),ori_page_read_user = x.Sum(y=>y.ori_page_read_user),ori_page_read_count = x.Sum(y=>y.ori_page_read_count), add_to_fav_user = x.Sum(y=>y.add_to_fav_user)}).ToList();
                foreach (var item in res.list)
                {
                    await weChatArticleDailyCountSubRepo.Save(new Entity.WeChatArticleCount()
                    {
                        ID = $"{item.ref_date.Replace("-", "")}_{request.MallID}_",
                        MallID = request.MallID,
                        WeChatType = 1,//订阅号
                        Date = item.Date,
                        ReadUser = item.int_page_read_user,
                        ReadCount = item.int_page_read_count,
                        OriUser = item.ori_page_read_user,
                        OriCount = item.ori_page_read_count,
                        ShareUser = item.share_user,
                        ShareCount = item.share_count,
                        CollectUser = item.add_to_fav_user,
                        CollectCount = item.add_to_fav_count,
                        DisPathCount = disPathCount,
                        TotalDisPathCount = totalDisPathCount+ disPathCount,
                        HeadLineCount = headLineCount
                       
                    });

                    //为周日时，插入周记录
                    if (item.Date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        //获取一周的数据
                        var weekStartDate = item.Date.AddDays(-6);
                        var list = await weChatArticleDailyCountSubRepo.GetListAsync(request.MallID, weekStartDate, item.Date);
                        await weChatArticleWeeklyCountSubRepo.SaveByDailys(list);
                    }
                    //为晦日时，插入月记录
                    if (item.Date.AddDays(1).Month != item.Date.Month)
                    {
                        var monthStartDate = new DateTime(item.Date.Year, item.Date.Month, 1);
                        var list = await weChatArticleDailyCountSubRepo.GetListAsync(request.MallID, monthStartDate, item.Date);
                        await weChatArticleMonthlyCountSubRepo.SaveByDailys(list);
                    }
                }
                return res.list.Count;
            }
            return 0;
        }
        #endregion
    }
}
