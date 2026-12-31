using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.XHJ
{
    public class KefutaiExchange
    {
        static MLong_CustomRepostory<CustomCsTicketBonus> CustomCsTicketBonus_CustomRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomCsTicketBonus>>();
        public static async Task<bool> CustomCsTicketBonusFuc()
        {
            var list = await CustomCsTicketBonus_CustomRepostory.GetListAsync(x => !string.IsNullOrEmpty(x.RedeemGifts), x => new { x.Amount, x.ID, x.MallID, x.UnionNo });
            var newlist = list.GroupBy(x => new { x.MallID, x.UnionNo }).ToList();
            foreach (var x in newlist)
            {
                var templist = x.ToList();
                foreach (var k in templist)
                {
                    var ExchangeTotalAmount = x.Sum(o => o.Amount);
                    await CustomCsTicketBonus_CustomRepostory.FindOneAndUpdateAsync(j => j.ID == k.ID, MongoDB.Driver.Builders<CustomCsTicketBonus>.Update.Set(l=>l.ExchangeTotalAmount, ExchangeTotalAmount));
                    Console.WriteLine($"当前MallID{k.MallID},操作单号：{k.UnionNo},更新换礼总金额{ExchangeTotalAmount}更新完成");
                }
            }
            return true;
        }

    }
}
