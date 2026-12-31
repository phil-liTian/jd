using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{

    /// <summary>
    /// 昂捷刷数据程序
    /// </summary>
    public  class RMISOrderFlushConsole
    {
        #region GetInstance
        private static Lazy<RMISOrderFlushConsole> _lazy = new Lazy<RMISOrderFlushConsole>(() => { return new RMISOrderFlushConsole(); });
        public static RMISOrderFlushConsole GetInstance => _lazy.Value;
        private RMISOrderFlushConsole() { }
        #endregion


        public void Flush()
        {
            Console.WriteLine("欢迎使用 昂捷订单更新程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();


            Console.WriteLine("开始处理订单发货");
            RMISOrderFlushBusiness.GetInstance.OrderSendFlush(2403468, "SF6026216625213");
            Console.WriteLine("处理订单发货结束");

            Console.WriteLine("开始处理退单驳回");
            RMISOrderFlushBusiness.GetInstance.ReturnOrderReject(2033466);
            Console.WriteLine("开始处理退单成功");

        }

    }
}
