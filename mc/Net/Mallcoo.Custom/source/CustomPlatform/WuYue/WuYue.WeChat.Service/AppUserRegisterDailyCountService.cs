using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WuYue.WeChat.Repository;
using MongoDB.Repository;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Entity;
using WuYue.WeChat.ContractModel.WeChat;

namespace WuYue.WeChat.Service
{
    public class AppUserRegisterDailyCountService
    {
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterDailyCountRepo;
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterWeeklyCountRepo;
        protected IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegisterMonthlyCountRepo;
        protected IStatisticsBaseRepository_Mongo<RegisterUserDailyCountV2> registerUserDailyCountV2Repo;
        protected IStatisticsBaseRepository_Mongo<RegisterUserDailyCountV2> registerUserWeeklyCountV2Repo;

        public AppUserRegisterDailyCountService()
        {
            appUserRegisterDailyCountRepo = RepositoryContainer.Resolve<AppUserRegisterDailyCountRepo>();
            appUserRegisterWeeklyCountRepo = RepositoryContainer.Resolve<AppUserRegisterWeeklyCountRepo>();
            appUserRegisterMonthlyCountRepo = RepositoryContainer.Resolve<AppUserRegisterMonthlyCountRepo>();
            registerUserDailyCountV2Repo = RepositoryContainer.Resolve<RegisterUserDailyCountV2Repo>();
            registerUserWeeklyCountV2Repo = RepositoryContainer.Resolve<RegisterUserWeeklyCountRepo>();
        }

        private static Repository.Custom.MallInfoRepo mallInfoRepo => RepositoryContainer.Resolve<Repository.Custom.MallInfoRepo>();


        #region 订阅号
        private static Repository.Custom.AppUserRegisterDailyCountRepo appUserRegisterDailyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.AppUserRegisterDailyCountRepo>();
        private static Repository.Custom.AppUserRegisterWeeklyCountRepo appUserRegisterWeeklyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.AppUserRegisterWeeklyCountRepo>();
        private static Repository.Custom.AppUserRegisterMonthlyCountRepo appUserRegisterMonthlyCountSubRepo => RepositoryContainer.Resolve<Repository.Custom.AppUserRegisterMonthlyCountRepo>();
        #endregion
        /// <summary>
        /// 用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async  Task<Dictionary<string, UserListItemModel>> GetAllUserDic(WeChatRequest request)
        {   
            switch (request.DateType)
            {
                case "day":
                    //读取对应的Daily表
                    return await GetAllUserDayDic(request, appUserRegisterDailyCountRepo);
                case "week":
                    //读取对应的Weekly表
                    return await GetAllUserWeekDic(request, appUserRegisterWeeklyCountRepo);
                case "month":
                    //读取对应的Monthly表
                    return await GetAllUserMonthDic(request, appUserRegisterMonthlyCountRepo);
            }
            return new Dictionary<string, UserListItemModel>();
        }

        public async Task<UserListResponse> GetAllUserList(WeChatRequest request)
        {
            return new UserListResponse() { Data = (await GetAllUserDic(request)).Values };
        }

     
        public async Task<Dictionary<string, UserListItemModel>> GetAllUserDayDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegister)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, UserListItemModel>();
          
            var appUserList = await appUserRegisterDailyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();
            foreach (var item in appUserList)
            {
                var key = $"{item.Date}_{item.MallID}";
                UserListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new UserListItemModel();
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
                _item.InstallCount = item.InstallCount;
                _item.RegisterCount = item.RegisterCount;
                _item.RegRate = item.RegRate.GetValueOrDefault();
                _item.Date = item.Date;
                _item.CardCount = item.CardCount;
                _item.CardOpenCount = item.CardOpenCount;
                _item.CardBindCount = item.CardBindCount;
                _item.NetFollowCount = item.NetFollowCount;
                _item.CardRate = item.CardRate.GetValueOrDefault();
                _item.WXCount = item.WXCount;

            }
            return resultDic;
        }
        public async Task<Dictionary<string, UserListItemModel>> GetAllUserWeekDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegister)
        {
            var startDate = DateTime.Parse(request.StartDate);
            var day = Convert.ToInt32(startDate.DayOfWeek.ToString("d"));
            if (day == 0)
            {
                day = 7;
            }
            startDate = startDate.AddDays(1 - day);
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, UserListItemModel>();

            var appUserList = await appUserRegisterWeeklyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();
            foreach (var item in appUserList)
            {
                var key = $"{item.Date}_{item.MallID}";
                UserListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new UserListItemModel();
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
                _item.InstallCount = item.InstallCount;
                _item.RegRate = item.RegRate.GetValueOrDefault();
                _item.Date = item.Date;
                _item.CardOpenCount = item.CardOpenCount;
                _item.CardBindCount = item.CardBindCount;
                _item.NetFollowCount = item.NetFollowCount;
                _item.CardRate = item.CardRate.GetValueOrDefault();
                _item.WXCount = item.WXCount;

            }
            return resultDic;
        }
        public async Task<Dictionary<string, UserListItemModel>> GetAllUserMonthDic(WeChatRequest request, IStatisticsBaseRepository_Mongo<AppUserRegisterCount> appUserRegister)
        {
            var startDate = DateTime.Parse(request.StartDate);
            startDate = startDate.AddDays(1 - Convert.ToInt32(startDate.DayOfWeek.ToString("d")));
            var endDate = DateTime.Parse(request.EndDate);
            var resultDic = new Dictionary<string, UserListItemModel>();

            var appUserList = await appUserRegisterMonthlyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();
            foreach (var item in appUserList)
            {
                var key = $"{item.Date}_{item.MallID}";
                UserListItemModel _item;
                if (!resultDic.ContainsKey(key))
                {
                    _item = new UserListItemModel();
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
                _item.InstallCount = item.InstallCount;
                _item.RegRate = item.RegRate.GetValueOrDefault();
                _item.Date = item.Date;
                _item.CardOpenCount = item.CardOpenCount;
                _item.CardBindCount = item.CardBindCount;
                _item.NetFollowCount = item.NetFollowCount;
                _item.CardRate = item.CardRate.GetValueOrDefault();
                _item.WXCount = item.WXCount;

            }
            return resultDic;
        }
        /// <summary>
        /// 用户数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async  Task<UserListResponse> GetAllUserDayList(WeChatRequest request)
        //{
        //    var startDate = DateTime.Parse(request.StartDate);
        //    var endDate = DateTime.Parse(request.EndDate);
        //    var resultDic = new Dictionary<string, UserListItemModel>();
        //    var appUserList = await appUserRegisterDailyCountRepo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<AppUserRegisterCount>();
        //    var resData = appUserList.Select(o => new AppUserRegisterCount()
        //    {
        //        ID = o.ID,
        //        MallID = o.MallID,
        //        MallName = o.MallName,
        //        FollowCount = o.FollowCount,
        //        CancelCount = o.CancelCount,
        //        InstallCount = o.InstallCount,
        //        RegRate = o.RegRate,
        //        Date = o.Date,

        //    }).ToList();
        //    foreach (var item in resData)
        //    {
        //        var key = $"{item.Date}";
        //        UserListItemModel _item;
        //        if (!resultDic.ContainsKey(key))
        //        {
        //            _item = new UserListItemModel();
        //            resultDic.Add(key, _item);
        //        }
        //        else
        //        {
        //            _item = resultDic[key];
        //        }

        //        _item.MallID = item.MallID;
        //        _item.MallName = item.MallName;
        //        _item.FollowCount = item.FollowCount+ _item.FollowCount;
        //        _item.CancelCount = item.CancelCount+_item.CancelCount;
        //        _item.InstallCount = item.InstallCount+_item.InstallCount;
        //        if (_item.RegRate!=null)
        //        {
        //            _item.RegRate = item.RegRate + _item.RegRate;
        //        }
        //        else
        //        {
        //            _item.RegRate = item.RegRate;
        //        }

        //        _item.Date = item.Date;
        //    }

        //    var registerUserDailyV2List = await registerUserDailyCountV2Repo.GetListAsync(request.MallIDs, startDate, endDate) ?? new List<RegisterUserDailyCountV2>();
        //    var resData1 = registerUserDailyV2List.Select(o => new RegisterUserDailyCountV2()
        //    {
        //        ID = o.ID,
        //        MallID = o.MallID,
        //        WXCount = o.WXCount,
        //        Date = o.Date,
        //    }).ToList();
        //    foreach (var item in resData1)
        //    {
        //        var key = $"{item.Date}";
        //        UserListItemModel _item;
        //        if (!resultDic.ContainsKey(key))
        //        {
        //            _item = new UserListItemModel();
        //            resultDic.Add(key, _item);
        //        }
        //        else
        //        {
        //            _item = resultDic[key];
        //        }
        //        _item.MallID = item.MallID;
        //        _item.MallName = item.MallName;
        //        _item.WXCount = item.WXCount+_item.WXCount;
        //        _item.Date = item.Date;

        //    }

        //    return new UserListResponse()
        //    {
        //        Data = resultDic.Values.OrderBy(o => o.MallName)
        //    };
        //}

        /// <summary>
        /// 每日APP用户注册汇总
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public static async Task<AppUserRegisterDailyResponse> GetAppRegisterUserDailyList(AppUserRegisterDailyRequest request)
        //{
        //    var filter = RegisterUserDailyCountV2Repo.Filter.Where(x => x.Date == request.Date);
        //    var list = await appUserRegisterDailyCountRepo.GetListPageAsync(pageIndex: request.PageIndex, pageSize: request.PageSize);
        //    //var resData = Mc.Util.ModelConverter.ConvertObject<List<ParkInfo>, List<ParkingModel>>(list.Item2);
        //    var resData = list.Item2.Select(o => new AppUserRegisterModel()
        //    {
        //        ID = o.ID,
        //        MallID = o.MallID,
        //        MallName = o.MallName,
        //        ShopID = o.ShopID,
        //        ShopName = o.ShopName,
        //        MallAreaID = o.MallAreaID,
        //        MallAreaName = o.MallAreaName,
        //        AppSettingID = o.AppSettingID,
        //        Avg = o.Avg ?? 0,
        //        InstallCount = o.InstallAllCount,
        //        AndroidInstallCount = o.AndroidInstallCount,
        //        IosInstallCount = o.InstallAllCount,
        //        FollowCount = o.FollowCount,
        //        CancelCount = o.CancelCount,
        //        WxCount = o.WXCount,
        //        RegisterCount = o.RegisterCount,
        //        AndroidRegCount = o.AndroidRegCount,
        //        IOSRegCount = o.IOSRegCount,
        //        RegRate = o.RegRate ?? 0,
        //        AndroidRegRate = o.AndroidRegRate ?? 0,
        //        IOSRegRate = o.IOSRegRate ?? 0,
        //        OutCount = o.OutCount,
        //        OutRate = o.OutRate ?? 0,
        //        AndroidOpenCount = o.AndriodOpenCount,
        //        IOSOpenCount = o.IOSOpenCount,
        //        OpenCount = o.OpenCount,
        //        Type = o.Type,
        //        InstallAllCount = o.InstallAllCount,
        //        CardRate = o.CardRate ?? 0,
        //        CardCount = o.CardCount,
        //        CardOpenCount = o.CardOpenCount,
        //        CardBindCount = o.CardBindCount,
        //        NetFollowCount = o.NetFollowCount

        //    }).ToList();
        //    return new AppUserRegisterDailyResponse
        //    {
        //        Data = new PageResponseDataModel<AppUserRegisterModel>()
        //        {
        //            Count = list.Item1,
        //            Items = resData
        //        }
        //    };

        //}


        #region 
        public static async Task<int> GetAndSaveSubData(ContractModel.WeChat.BaseWeChatRequest request)
        {
          
            var res = await WXService.WXAPI<ContractModel.WeChat.GetUserSummaryResponse, ContractModel.WeChat.GetUserSummaryRequest>(new ContractModel.WeChat.GetUserSummaryRequest(request: request));
            var res2 = await WXService.WXAPI<ContractModel.WeChat.GetUserCumulateResponse, ContractModel.WeChat.GetUserCumulateRequest>(new ContractModel.WeChat.GetUserCumulateRequest(request: request));
            if (res.errcode == 0 && res.list.Count > 0)
            {
                res.list = res.list.GroupBy(x => x.ref_date).Select(x => new GetUserSummaryModel {ref_date=x.Key, new_user = x.Sum(y => y.new_user),cancel_user = x.Sum(y=>y.cancel_user) }).ToList();
                foreach (var item in res.list)
                {
                    var count = res2.list.FirstOrDefault(o => o.ref_date == item.ref_date);
                    await appUserRegisterDailyCountSubRepo.Save(new Entity.AppUserRegisterCount()
                    {
                        ID = $"{item.ref_date.Replace("-", "")}_{request.MallID}",
                        MallID = request.MallID,
                        WeChatType = 1,//订阅号
                        Date = item.Date,
                        FollowCount = item.new_user,
                        CancelCount = item.cancel_user,
                        NetFollowCount = item.new_user - item.cancel_user,
                        WXCount = count == null ? 0 : count.cumulate_user,
                    });

                    //为周日时，插入周记录
                    if (item.Date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        //获取一周的数据
                        var weekStartDate = item.Date.AddDays(-6);
                        var list = await appUserRegisterDailyCountSubRepo.GetListAsync(request.MallID, weekStartDate, item.Date);
                        await appUserRegisterWeeklyCountSubRepo.SaveByDailys(list);
                    }
                    //为晦日时，插入月记录
                    if (item.Date.AddDays(1).Month != item.Date.Month)
                    {
                        var monthStartDate = new DateTime(item.Date.Year, item.Date.Month, 1);
                        var list = await appUserRegisterDailyCountSubRepo.GetListAsync(request.MallID, monthStartDate, item.Date);
                        await appUserRegisterMonthlyCountSubRepo.SaveByDailys(list);
                    }
                }
                return res.list.Count;
            }
            return 0;
        }
        #endregion
    }
}
