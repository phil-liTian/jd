using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Repository.IGC;
using Mc.Custom.Entity.BI;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class IGCService
    {
        static CardMemberShipLevelCountRepo cardMemberShipLevelCountRepo => RepositoryContainer.Resolve<CardMemberShipLevelCountRepo>();
        public static async Task CardMembershipLevelJob()
        {
            var CardMemberList = await BIService.BIAPI_New<IGCCardMemberLevelInfo>(new BIRequest()
            {
                ProjectId = 736,
                APIId = "5dea0a3bf90e533f0cd3182f",
                Action = "query/GetBookmarkAttributeResult",
                StartDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                EndDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                APIType = "Attribute",
            });

            CardMemberShipLevelCount cardMemberShipLevelCount = new CardMemberShipLevelCount();
            foreach (var item in CardMemberList)
            {
                switch (item._member_card_title_dim)
                {
                    case "电子会员":
                        cardMemberShipLevelCount.ElectronicMemberCount = item.index_count;
                        break;
                    case "尊享会员":
                        cardMemberShipLevelCount.RespectingMemberCount = item.index_count;
                        break;
                    case "铂金会员":
                        cardMemberShipLevelCount.PlatinumMemberCount = item.index_count;
                        break;
                    case "钻石会员":
                        cardMemberShipLevelCount.MasonryMemberCount = item.index_count;
                        break;
                    default:
                        break;
                }

            }
            cardMemberShipLevelCount.TotalCount = CardMemberList.Sum(x => x.index_count);
            cardMemberShipLevelCount.Date = DateTime.Now.Date.AddDays(-1).AddHours(4);
            await cardMemberShipLevelCountRepo.UpdateOneAsync(o => o.Date == cardMemberShipLevelCount.Date, cardMemberShipLevelCount, true);
        }
    }
}
