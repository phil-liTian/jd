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
using WuYue.WeChat.Repository.Custom;

namespace WuYue.WeChat.Service
{
   public  class WeChatSourceChannelCountService
    {
        protected IStatisticsBaseRepository_Mongo<WeChatSourceChannelCount> weChatSourceChannelCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatSourceChannelCount> weChatSourceChannelWeeklyCountRepo;
        protected IStatisticsBaseRepository_Mongo<WeChatSourceChannelCount> weChatSourceChannelMonthlyCountRepo;
        public WeChatSourceChannelCountService()
        {
            weChatSourceChannelCountRepo = RepositoryContainer.Resolve<Repository.WeChatSourceChannelCountRepo>();
            weChatSourceChannelWeeklyCountRepo = RepositoryContainer.Resolve<Repository.WeChatSourceChannelWeeklyCountRepo>();
            weChatSourceChannelMonthlyCountRepo = RepositoryContainer.Resolve<Repository.WeChatSourceChannelMonthlyCountRepo>();
        }
        private static Repository.Custom.MallInfoRepo mallInfoRepo => RepositoryContainer.Resolve<Repository.Custom.MallInfoRepo>(); 
        #region 订阅号
        private static Repository.Custom.WeChatSourceChannelCountRepo wechatSourceChannelDailyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.WeChatSourceChannelCountRepo>();
        private static Repository.Custom.WeChatSourceChannelWeeklyCountRepo weChatSourceChannelWeeklyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.WeChatSourceChannelWeeklyCountRepo>();
        private static Repository.Custom.WeChatSourceChannelMonthlyCountRepo weChatSourceChannelMonthlyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.WeChatSourceChannelMonthlyCountRepo>();
        #endregion
        public async Task<Dictionary<string, WeChatSourceChannelListItemModel>> GetAllSourceChannelDic(WeChatRequest request)
        {
            switch (request.DateType)
            {
                case "day":
                    //读取对应的Daily表
                    return await GetWeChatSourceChannelDayDic(request, weChatSourceChannelCountRepo);
                case "week":
                    //读取对应的Weekly表
                    return await GetWeChatSourceChannelWeekDic(request, weChatSourceChannelWeeklyCountRepo);
                case "month":
                    //读取对应的Monthly表
                    return await GetWeChatSourceChannelMonthDic(request, weChatSourceChannelMonthlyCountRepo);
                    
                   
            }
            return new Dictionary<string, WeChatSourceChannelListItemModel>();
        }

        public async Task<Dictionary<string, WeChatSourceChannelListItemModel>> GetWeChatSourceChannelDayDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<WeChatSourceChannelCount> weChatSourceChannelCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, WeChatSourceChannelListItemModel>();

            var sourceChannelList = await weChatSourceChannelCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatSourceChannelCount>();
            foreach (var item in sourceChannelList)
            {
                var key = $"{item.Date}_{item.MallID}";
                WeChatSourceChannelListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new WeChatSourceChannelListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
     
                _item.MallID = item.MallID;
              var  res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.Count = item.Count;
                _item.Date = item.Date;
                if (item.Type==Entity.SourceType.AccumulatePoints)
                {
                    _item.AccumulatePoints = item.Count;
                }
                if (item.Type == Entity.SourceType.DirectAttention)
                {
                    _item.DirectAttention = item.Count;
                }
                if (item.Type == Entity.SourceType.QRCode)
                {
                    _item.QRCode = item.Count;
                }
                if (item.Type == Entity.SourceType.AroundShake)
                {
                    _item.AroundShake = item.Count;
                }
                if (item.Type == Entity.SourceType.OneClickInternet)
                {
                    _item.OneClickInternet = item.Count;
                }
                if (item.Type == Entity.SourceType.CashBonus)
                {
                    _item.CashBonus = item.Count;
                }
            }

            return resultDic;
        }

        public async Task<Dictionary<string, WeChatSourceChannelListItemModel>> GetWeChatSourceChannelWeekDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<WeChatSourceChannelCount> weChatSourceChannelCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var day = Convert.ToInt32(startDate.DayOfWeek.ToString("d"));
            if (day == 0)
            {
                day = 7;
            }
            startDate = startDate.AddDays(1 - day);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, WeChatSourceChannelListItemModel>();

            var sourceChannelList = await weChatSourceChannelCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatSourceChannelCount>();
            sourceChannelList = sourceChannelList.Where(x => x.DateType == 2).ToList();
            foreach (var item in sourceChannelList)
            {
                var key = $"{item.Date}_{item.MallID}";
                WeChatSourceChannelListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new WeChatSourceChannelListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.Count = item.Count;
                _item.Date = item.Date;
                if (item.Type == Entity.SourceType.AccumulatePoints)
                {
                    _item.AccumulatePoints = item.Count;
                }
                if (item.Type == Entity.SourceType.DirectAttention)
                {
                    _item.DirectAttention = item.Count;
                }
                if (item.Type == Entity.SourceType.QRCode)
                {
                    _item.QRCode = item.Count;
                }
                if (item.Type == Entity.SourceType.AroundShake)
                {
                    _item.AroundShake = item.Count;
                }
                if (item.Type == Entity.SourceType.OneClickInternet)
                {
                    _item.OneClickInternet = item.Count;
                }
                if (item.Type == Entity.SourceType.CashBonus)
                {
                    _item.CashBonus = item.Count;
                }
            }

            return resultDic;
        }

        public async Task<Dictionary<string, WeChatSourceChannelListItemModel>> GetWeChatSourceChannelMonthDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<WeChatSourceChannelCount> weChatSourceChannelCount)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, WeChatSourceChannelListItemModel>();

            var sourceChannelList = await weChatSourceChannelCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<WeChatSourceChannelCount>();
            sourceChannelList = sourceChannelList.Where(x => x.DateType == 3).ToList();
            foreach (var item in sourceChannelList)
            {
                var key = $"{item.Date}_{item.MallID}";
                WeChatSourceChannelListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new WeChatSourceChannelListItemModel();
                    resultDic.Add(key, _item);
                }
                else
                {
                    _item = resultDic[key];
                }
                _item.MallID = item.MallID;
                var res = await mallInfoRepo.GetAsync(o => o.MallID == item.MallID);
                _item.MallName = res.MallName;
                _item.Count = item.Count;
                _item.Date = item.Date;
                if (item.Type == Entity.SourceType.AccumulatePoints)
                {
                    _item.AccumulatePoints = item.Count;
                }
                if (item.Type == Entity.SourceType.DirectAttention)
                {
                    _item.DirectAttention = item.Count;
                }
                if (item.Type == Entity.SourceType.QRCode)
                {
                    _item.QRCode = item.Count;
                }
                if (item.Type == Entity.SourceType.AroundShake)
                {
                    _item.AroundShake = item.Count;
                }
                if (item.Type == Entity.SourceType.OneClickInternet)
                {
                    _item.OneClickInternet = item.Count;
                }
                if (item.Type == Entity.SourceType.CashBonus)
                {
                    _item.CashBonus = item.Count;
                }
            }

            return resultDic;
        }
        public async Task<WeChatSourceChanneListResponse> GetAllSourceChanneList(WeChatRequest request)
        {
            return new WeChatSourceChanneListResponse() { Data = (await GetAllSourceChannelDic(request)).Values };
        }

       

        #region 
        public static async Task<int> GetAndSaveSubData(ContractModel.WeChat.BaseWeChatRequest request)
        {

            var res = await WXService.WXAPI<ContractModel.WeChat.GetUserSummaryResponse, ContractModel.WeChat.GetUserSummaryRequest>(new ContractModel.WeChat.GetUserSummaryRequest(request: request));
            var res2 = await WXService.WXAPI<ContractModel.WeChat.GetUserCumulateResponse, ContractModel.WeChat.GetUserCumulateRequest>(new ContractModel.WeChat.GetUserCumulateRequest(request: request));
            if (res.errcode == 0 && res.list.Count > 0)
            {
                res.list = res.list.GroupBy(x => x.ref_date).Select(x => new GetUserSummaryModel { ref_date = x.Key, new_user = x.Sum(y => y.new_user), cancel_user = x.Sum(y => y.cancel_user) }).ToList();
                foreach (var item in res.list)
                {
                    var count = res2.list.FirstOrDefault(o => o.ref_date == item.ref_date);

                    await wechatSourceChannelDailyCountSubRepo.SaveSub(new Entity.WeChatSourceChannelCount()
                    {
                        ID = $"{item.ref_date}_{request.MallID}_{item.user_source}_{1}",
                        MallID = request.MallID,
                        WeChatType = 1,//订阅号
                        Date = item.Date,
                        Type = (Entity.SourceType)item.user_source,
                        Count = item.new_user,
                        DateType = 1
                    });

                    //为周日时，插入周记录
                    if (item.Date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        //获取一周的数据
                        var weekStartDate = item.Date.AddDays(-6);
                        var list = await wechatSourceChannelDailyCountSubRepo.GetListAsync(request.MallID, weekStartDate, item.Date);
                        await weChatSourceChannelWeeklyCountSubRepo.SaveByDailys(list);
                    }
                    //为晦日时，插入月记录
                    if (item.Date.AddDays(1).Month != item.Date.Month)
                    {
                        var monthStartDate = new DateTime(item.Date.Year, item.Date.Month, 1);
                        var list = await wechatSourceChannelDailyCountSubRepo.GetListAsync(request.MallID, monthStartDate, item.Date);
                        await weChatSourceChannelMonthlyCountSubRepo.SaveByDailys(list);
                    }
                }
                return res.list.Count;
            }
            return 0;
        }
        #endregion

    }
}
