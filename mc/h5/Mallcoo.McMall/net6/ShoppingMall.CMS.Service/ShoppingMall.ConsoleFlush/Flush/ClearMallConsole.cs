using ShoppingMall.CMS.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 清除指定商场数据
    /// </summary>
    public class ClearMallConsole
    {
        #region GetInstance
        private static Lazy<ClearMallConsole> _lazy = new Lazy<ClearMallConsole>(() => { return new ClearMallConsole(); });
        public static ClearMallConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private ClearMallConsole() { }
        #endregion 

        public void Clear()
        {
            again: Console.WriteLine("欢迎使用 清除指定商场和商户的数据 功能");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("使用说明：");
            Console.WriteLine("a：按照提示设置 需要清除的商场ID、需要清除的商户ID");
            Console.WriteLine("b. 等待数据清除操作，在清除中途会输出一些提示信息，清除完成后会提示");
            Console.WriteLine("----------------------------------------");
            
            Console.WriteLine("请输入需要清除的商场ID，多个用“,”分割，输入完成按回车");
            string mallIDStr = Core.ConsoleUtil.ReadLineBig();
            string[] mallIDStrList = mallIDStr.Split(',');
            List<long> mallIDList = mallIDStrList.Select(x => long.Parse(x)).ToList();
            
            Console.WriteLine("请输入需要清除的商户ID，多个用“,”分割，输入完成按回车");
            string shopIDStr = Core.ConsoleUtil.ReadLineBig();
            string[] shopIDStrList = shopIDStr.Split(',');
            List<long> shopIDList = shopIDStrList.Select(x => long.Parse(x)).ToList();
            //long shopID = long.Parse(Console.ReadLine());

            if (mallIDList == null || mallIDList.Count == 0 || shopIDList == null || shopIDList.Count == 0)
            {
                Console.WriteLine("输入不正确，请重新输入");
                goto again;
            }
            if (mallIDList.Count != shopIDList.Count)
            {
                Console.WriteLine("抱歉，输入的商场ID（共“{0}”个）与输入的商户ID（共“{1}”个） 数量不匹配", mallIDList.Count, shopIDList.Count);
                goto again;
            }
            
            Console.WriteLine("输入完成，开始执行清除操作");
            Console.WriteLine("----------------------------------------");

            for (int i = 0; i < mallIDList.Count; i++)
            {
                ClearProductInfoFlushBusiness.GetInstance.Clear(mallIDList[i], shopIDList[i]);
            }
        }
    }
}
