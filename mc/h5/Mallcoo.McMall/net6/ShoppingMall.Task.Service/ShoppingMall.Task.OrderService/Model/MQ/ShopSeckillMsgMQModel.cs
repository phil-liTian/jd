using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.MQ
{
    /// <summary>
    /// 商户秒杀活动MQ消息推送实体
    /// </summary>
    public class ShopSeckillMsgMQModel
    {
       
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get;set; }

        /// <summary>
        /// 秒杀活动名称
        /// </summary>
        public string SeckillName { get; set; }

        /// <summary>
        /// 秒杀活动时间
        /// </summary>
        public string SeckillDateDesc { get; set; } 

        /// <summary>
        /// 活动链接
        /// </summary>
        public string Link { get;set; }

        public ShopSeckillMsgMQModel()
        {
        }

        public ShopSeckillMsgMQModel(long mallID, long shopID, string shopName, string seckillName, string seckillDateDesc, string link)
        {
            MallID = mallID;
            ShopID = shopID;
            ShopName = shopName;
            SeckillName = seckillName;
            SeckillDateDesc = seckillDateDesc;
            Link = link;
        }
    }
}
