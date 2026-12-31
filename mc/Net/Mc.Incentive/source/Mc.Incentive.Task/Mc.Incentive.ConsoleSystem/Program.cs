using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Incentive.Task.Service;

namespace Mc.Incentive.ConsoleSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("开始执行：刷新集团满赠基础规则表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //IncentiveBaseRuleService.GetInstance.RefreshFieldsForLevelTypeAndJoinMallListAsync().Wait();
            //Console.WriteLine("执行结束：刷新集团满赠基础规则表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            Console.WriteLine("开始执行：刷新集团满赠订单表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            IncentiveOrderService.GetInstance.RefreshFieldsForLevelTypeAndMallNameAsync().Wait();
            Console.WriteLine("执行结束：刷新集团满赠订单表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            Console.ReadLine();
        }
    }
}
