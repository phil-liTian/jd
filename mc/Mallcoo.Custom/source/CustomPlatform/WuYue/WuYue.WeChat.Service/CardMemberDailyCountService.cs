using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Repository;

namespace WuYue.WeChat.Service
{
   public  class CardMemberDailyCountService
    {
      
        private static CardMemberDailyCountRepo cardMemberDailyCountRepo => RepositoryContainer.Resolve<CardMemberDailyCountRepo>();
        public static async Task<CardMemberDailyResponse> GetAppRegisterUserDailyList(CardMemberDailyRequest request)
        {
            var list = await cardMemberDailyCountRepo.GetListPageAsync(pageIndex: request.PageIndex, pageSize: request.PageSize);
            var resData = list.Item2.Select(o => new CardMemberDailyModel()
            {
                ID = o.ID,
                MallID = o.MallID,
                MallName = o.MallName,
                ShopID = o.ShopID,
                ShopName = o.ShopName,
                MallAreaID = o.MallAreaID,
                MallAreaName = o.MallAreaName,
                AppSettingID = o.AppSettingID,
                Count = o.Count,
                OpenCardCount = o.OpenCardCount,
                BindingCardCount = o.BindingCardCount,
                IOSCount = o.IOSCount,
                AndroidCount = o.AndroidCount,
                LAPPCount = o.LAPPCount,
                WXCount = o.WXCount,
                AppCount = o.AppCount,
                KouBeiCount = o.KouBeiCount,
                DianPingCount = o.DianPingCount,
                Avg = o.Avg,
                UpgradeCount = o.UpgradeCount,
                DegradeCount = o.DegradeCount

    }).ToList();
            return new CardMemberDailyResponse
            {
                Data = new PageResponseDataModel<CardMemberDailyModel>()
                {
                    Count = list.Item1,
                    Items = resData
                }
            };

        }
    }
}
