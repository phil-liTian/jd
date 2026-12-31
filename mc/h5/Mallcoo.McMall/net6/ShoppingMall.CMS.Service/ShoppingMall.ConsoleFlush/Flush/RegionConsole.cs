using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 积分商城 Region刷新数据
    /// </summary>
    public class RegionConsole
    {
        #region GetInstance
        private static Lazy<RegionConsole> _lazy = new Lazy<RegionConsole>(() => { return new RegionConsole(); });
        public static RegionConsole GetInstance => _lazy.Value;
        private RegionConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用 积分商城 Region数据刷新程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1.确保Region已经导入成功");
            Console.WriteLine("2.影响数据表，UserAddress,DeliverTemplate,Order。");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 15 分钟）");
            Console.ReadLine();

            //UpdateRegionsBusiness.GetInstance.SyncRegionFromJD();//数据来源JD接口，但是没有行政区号

            //UpdateRegionsBusiness.GetInstance.SyncRegionFromTX();//数据来源腾讯地址API，存在行政区号
            Console.WriteLine("=====开始更新运费模板表=====");
            UpdateRegionsBusiness.GetInstance.UpdateDeliveryTemplate();//1.修复运费模板数据，预计2分钟

            Console.WriteLine("=====开始更新用户地址表=====");
            UpdateRegionsBusiness.GetInstance.UpdateUserAddress(0);//2.修复用户地址数据

            Console.WriteLine("=====开始更新订单表=====");
            UpdateRegionsBusiness.GetInstance.UpdateOrder(0);//3.修复订单数据

            Console.WriteLine("=====所有数据处理结束=====");
            Console.ReadLine();
        }     
    }
}
