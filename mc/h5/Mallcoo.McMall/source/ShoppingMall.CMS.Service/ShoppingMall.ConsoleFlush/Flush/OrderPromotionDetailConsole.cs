using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class OrderPromotionDetailConsole
    {

        #region GetInstance
        private static Lazy<OrderPromotionDetailConsole> _lazy = new Lazy<OrderPromotionDetailConsole>(() => { return new OrderPromotionDetailConsole(); });
        public static OrderPromotionDetailConsole GetInstance => _lazy.Value;
        private OrderPromotionDetailConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用补优惠价格程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. OrderPromotionDetail表已经备份完成。");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            OrderPromotionDetailFlushBusiness.GetInstance.Flush();
        }

        public void Flush1() {
            Console.WriteLine("欢迎使用补优惠价格程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            OrderPromotionDetailFlushBusiness.GetInstance.Flush1();

        }

        /// <summary>
        /// 订单优惠明细 更新OrderTime字段
        /// </summary>
        public void FlushPromotion() {
            Console.WriteLine("欢迎使用订单优惠明细输入OrderTime程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();
            OrderPromotionDetailBusiness.GetInstance.Flush(1);
        }
        /// <summary>
        /// 订单优惠明细 更新OrderTime字段
        /// </summary>
        public void FlushPromotionType() {
            Console.WriteLine("欢迎使用保存订单优惠类型程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 5分钟）");
            Console.ReadLine();
            OrderBusiness.GetInstance.SaveOrderPromotionType();
        }

    }
}
