using ShoppingMall.ConsoleFlush.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Core
{
    /// <summary>
    /// 控制台工具类
    /// </summary>
    public class ConsoleUtil
    {
        /// <summary>
        /// 输入缓冲区的大小
        /// </summary>
        private const int READ_LINE_BUFF_SIZE = 2048;

        #region 可接收很多行输入的Console.ReadLine;
        /// <summary>
        /// 可接收很多行输入的Console.ReadLine;
        /// </summary>
        /// <returns></returns>
        public static string ReadLineBig()
        {
            Stream inStream = Console.OpenStandardInput(READ_LINE_BUFF_SIZE);
            Console.SetIn(new StreamReader(inStream, Console.InputEncoding, false, READ_LINE_BUFF_SIZE));
            return Console.ReadLine();
        }
        #endregion


        /// <summary>
        /// 刷数据入口提示
        /// </summary>
        public static void Main()
        {
        again: Console.WriteLine("欢迎使用积分商城控制台");
            Console.WriteLine("请根据下面列出的功能列表，选择前面的数字来使用功能");
            #region 数字对应功能提示
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1. 复制老商场的数据到新商场");
            Console.WriteLine("2. 清除指定商场下商户的数据");
            Console.WriteLine("3. 公共商品刷数据（注：仅限公共商品需求上线前使用）");
            Console.WriteLine("4. 刷新商场基础配置中的积分金额兑换比例（从 0.01 元变为 1 元）");
            Console.WriteLine("5. 公共库 三期 刷数据（分类、精选相关）");
            Console.WriteLine("6. 公共库 三期 价格规格未成功同步时的修正");
            Console.WriteLine("7. Region，Order,DeliverTemplate,UserAddress数据刷新");
            Console.WriteLine("8. 重新计算并刷新用户购买商品数量（UserGetProductRecord）");
            Console.WriteLine("9. 刷新订单确认收货时间");
            Console.WriteLine("10. 更新CostPrice数据");
            Console.WriteLine("11. 更新Product.SaleCount数据");
            Console.WriteLine("12. 更新TradeRebate.OrderTradeID数据");
            Console.WriteLine("13. 补优惠表金额数据");
            Console.WriteLine("14. 优惠表退款金额数据修补");
            Console.WriteLine("15. 自提码添加前缀");
            Console.WriteLine("16. 核销码状态重置");
            Console.WriteLine("17. 自动退款");
            Console.WriteLine("18. 退款中的订单处理");
            Console.WriteLine("19. 分销活动类型数据处理");
            Console.WriteLine("20. 秒杀数据更新程序");
            Console.WriteLine("22. 商场公共商品库商品成本价更新处理");
            Console.WriteLine("30. 开普勒异常订单自动退款");
            Console.WriteLine("40. 线上昂捷商品刷新");
            Console.WriteLine("50. 满减老数据刷新");
            Console.WriteLine("60. 退款单更新程序");
            Console.WriteLine("70. 昂捷订单更新程序");
            Console.WriteLine("80. 静安荟奥莱商场商户商品批量导入");
            Console.WriteLine("90. 订单优惠明细刷入OrderTime字段");
            Console.WriteLine("91. 分销员刷入绑定相关字段");
            Console.WriteLine("120. 订单自提明细刷入PickUpCompleteDate字段");
            Console.WriteLine("220. 三五好友酒局-刷新之前没有活动批次号酒局");
            Console.WriteLine("221. 三五好友酒局-聚合11月10号用户创建酒局次数");
            Console.WriteLine("300. 生成JDVOP相关信息");
            Console.WriteLine("400. 输入商品上下架记录数据");
            Console.WriteLine("500. 保存订单优惠类型数据");
            Console.WriteLine("600. 更新定制单所属渠道");
            Console.WriteLine("630. 集团层公共库");
            Console.WriteLine("----------------------------------------");
            #endregion
            Console.WriteLine("请输入数字，输入完成按回车");
            int type = int.Parse(Console.ReadLine());

            var result = TypeSwitch(type);
            if (result == 0) { goto again; }

            Console.WriteLine("感谢您的使用，再见！！！");
            Console.ReadKey();
        }


        #region 根据输入类别执行对应功能
        private static int TypeSwitch(int type)
        {
            try
            {
                switch (type)
                {
                    case 1:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //CopyMallConsole.GetInstance.Copy();
                        return 1;
                    case 2:
                        //ClearMallConsole.GetInstance.Clear();
                        Console.WriteLine("抱歉，此功能已经下线");
                        return 2;
                    case 3:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //PublicProductConsole.GetInstance.Flush();
                        return 3;
                    case 4:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //MallConfigConsole.GetInstance.Flush();
                        return 4;
                    case 5:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //Phase3Console.GetInstance.Flush();
                        return 5;
                    case 6:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //Phase3Console.GetInstance.Flush();
                        return 6;
                    case 7:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //RegionConsole.GetInstance.Flush();
                        return 7;
                    case 8:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //UserGetProductFlush.GetInstance.Flush();
                        return 8;
                    case 9:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //ReceiptTimeConsole.GetInstance.Flush();
                        return 9;
                    case 10:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //UpdateCostPriceConsole.GetInstance.Flush();
                        return 10;
                    case 11:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //ProductFlushConsole.GetInstance.Flush();
                        return 11;
                    case 12:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //TradeRebateConsole.GetInstance.Flush();
                        return 12;
                    case 13:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //OrderPromotionDetailConsole.GetInstance.Flush();
                        return 13;
                    case 14:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //OrderPromotionDetailConsole.GetInstance.Flush1();
                        return 14;
                    case 15:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //PickUpPrefixConsole.GetInstance.Flush();
                        return 15;
                    case 16:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //DeliveryCouponConsole.GetInstance.Flush();
                        return 16;
                    case 17:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //AutoRefundConsole.GetInstance.Flush();
                        return 17;
                    case 18:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //RefundOrderDataConsole.GetInstance.Flush();
                        return 18;
                    case 19:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //DistributionConsole.GetInstance.Flush();
                        return 19;

                    case 20:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //SeckillConsole.GetInstance.Flush();
                        return 20;
                    case 22:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //ProductCostPriceUpdateConsole.GetInstance.Flush();
                        return 22;
                    case 30:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //OrderAutoReturnConsole.GetInstance.Flush();
                        return 30;
                    case 40:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //RMISProductConsole.GetInstance.Flush();
                        return 40;
                    case 50:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //MoneyOffConsole.GetInstance.Flush();
                        return 50;
                    case 60:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //ReturnOrderConsole.GetInstance.Flush();
                        return 60;
                    case 70:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //RMISOrderFlushConsole.GetInstance.Flush();
                        return 70;
                    case 80:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //ProductImportConsole.GetInstance.Import();
                        return 80;
                    case 90:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //OrderPromotionDetailConsole.GetInstance.FlushPromotion();
                        return 90;
                    case 91:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //DistributionConsole.GetInstance.FlushBindingStatus();
                        return 91;
                    case 120:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //OrderDetailPickUpConsole.GetInstance.Flush();
                        return 120;
                    case 220:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //WineActivityConsole.GetInstance.FlushActNo();
                        return type;
                    case 221:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //WineActivityConsole.GetInstance.FlushLimit();
                        return type;
                    case 300:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //JDVOPConsole.GetInstance.Generate();
                        return 300;
                    case 400:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //ProductFlushConsole.GetInstance.ProductHistoryFlush();
                        return 400;
                    case 500:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //OrderPromotionDetailConsole.GetInstance.FlushPromotionType();
                        return 500;
                    case 600:
                        Console.WriteLine("抱歉，此功能已经下线");
                        //CustomConsole.GetInstance.Flush();
                        return 600;
                    case 630:
                        GroupPubProductConsole.GetInstance.Flush();
                        return 630;
                    default:
                        Console.WriteLine("抱歉，未找到对应的功能，请重新输入");
                        return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return -1;
        }
        #endregion
    }
}
