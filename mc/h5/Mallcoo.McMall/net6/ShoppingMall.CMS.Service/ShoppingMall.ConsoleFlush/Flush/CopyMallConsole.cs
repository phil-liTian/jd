using ShoppingMall.CMS.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 将一个商场的数据，完整刷新到一个新的商场中
    /// </summary>
    public class CopyMallConsole
    {
        #region GetInstance
        private static Lazy<CopyMallConsole> _lazy = new Lazy<CopyMallConsole>(() => { return new CopyMallConsole(); });
        public static CopyMallConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private CopyMallConsole() { }
        #endregion 

        /// <summary>
        /// 复制商场数据到新商场
        /// </summary>
        public void Copy()
        {
            again: Console.WriteLine("欢迎使用 复制商场数据到新商场 功能");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("使用说明：");
            Console.WriteLine("a：按照提示设置 需要复制的商场ID、需要复制的商户ID、新的商场ID、新的商户ID");
            Console.WriteLine("b. 等待数据复制操作，在复制中途会输出一些提示信息，复制完成后会提示");
            Console.WriteLine("----------------------------------------");

            Console.WriteLine("请输入需要复制的商场ID，输入完成按回车");
            long copyMallID = long.Parse(Console.ReadLine());
            Console.WriteLine("请输入需要复制的商户ID，输入完成按回车");
            long copyShopID = long.Parse(Console.ReadLine());
            Console.WriteLine("请输入新的商场ID，多个用“,”分割，输入完成按回车");
            string mallIDStr = Core.ConsoleUtil.ReadLineBig();
            string[] mallIDStrList = mallIDStr.Split(',');
            List<long> mallIDList = mallIDStrList.Select(x => long.Parse(x)).ToList();

            Console.WriteLine("请输入新的商户ID，多个用“,”分割，输入完成按回车");
            string shopIDStr = Core.ConsoleUtil.ReadLineBig();
            string[] shopIDStrList = shopIDStr.Split(',');
            List<long> shopIDList = shopIDStrList.Select(x => long.Parse(x)).ToList();
            
            if (copyMallID <= 0 || copyShopID <= 0 || mallIDList == null || mallIDList.Count == 0 || shopIDList == null || shopIDList.Count == 0)
            {
                Console.WriteLine("输入不正确，请重新输入");
                goto again;
            }
            if (mallIDList.Count != shopIDList.Count)
            {
                Console.WriteLine("抱歉，输入的商场ID（共“{0}”个）与输入的商户ID（共“{1}”个） 数量不匹配", mallIDList.Count, shopIDList.Count);
                goto again;
            }

            Console.WriteLine("输入完成，开始执行复制操作");
            Console.WriteLine("----------------------------------------");

            for (int i = 0; i < mallIDList.Count; i++)
            {
                CopyProductInfoFlushBusiness.GetInstance.Flush(copyMallID, copyShopID, mallIDList[i], shopIDList[i]);
            }
        }
    }
}
