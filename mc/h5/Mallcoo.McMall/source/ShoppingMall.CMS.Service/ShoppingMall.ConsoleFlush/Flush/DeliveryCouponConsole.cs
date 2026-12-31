using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class DeliveryCouponConsole
    {
        #region GetInstance
        private static Lazy<DeliveryCouponConsole> _lazy = new Lazy<DeliveryCouponConsole>(() => { return new DeliveryCouponConsole(); });
        public static DeliveryCouponConsole GetInstance => _lazy.Value;
        private DeliveryCouponConsole() { }
        #endregion
        public void Flush()
        {
            again: Console.WriteLine("欢迎使用自提码状态重置程序");
            Console.WriteLine("此功能将更新已全额退款、且未核销过（未使用）的自提码状态为（不可用）");
            
            //输入商场ID
            MallID: Console.WriteLine("请输入商场ID：【必填】");
            var _mallID = Console.ReadLine();
            int mallID = 0;
            if (int.TryParse(_mallID, out mallID)==false)
            {
                Console.WriteLine("商场ID输入错误，仅支持数字");
                goto MallID;
            }

            //输入商户ID
            ShopID: Console.WriteLine("请输入商户ID：【选填,如果不指定，请直接回车下一步】");
            var _shopID = Console.ReadLine();
            int shopID = 0;
            if (string.IsNullOrEmpty(_shopID)==false && int.TryParse(_shopID, out shopID) == false)
            {
                Console.WriteLine("商户ID输入错误，仅支持数字");
                goto ShopID;
            }
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine("我们将更新商场ID为"+mallID+",商户ID为"+shopID+"的自提码数据！");
            Console.WriteLine("确定好之后，请直接输入回车键开始刷数据");
            Console.ReadLine();

            PickUpPrefixFlushBusiness.GetInstance.ResetCouponStatus(mallID, shopID);

            Console.WriteLine("更新成功");
            Console.WriteLine("重新开始请输入Y ? 结束程序请输入N");
            var type=Console.ReadLine();

            if (type.ToLower() == "y")
            {
                goto again;
            }
        }
    }
}
