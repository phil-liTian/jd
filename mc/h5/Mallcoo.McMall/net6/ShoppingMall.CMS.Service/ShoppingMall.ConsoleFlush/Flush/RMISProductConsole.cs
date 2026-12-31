using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class RMISProductConsole
    {
        #region GetInstance
        private static Lazy<RMISProductConsole> _lazy = new Lazy<RMISProductConsole>(() => { return new RMISProductConsole(); });
        public static RMISProductConsole GetInstance => _lazy.Value;
        private RMISProductConsole() { }
        #endregion

        /// <summary>
        /// 昂捷商场Id
        /// </summary>
        private long mallId = 11958;


        /// <summary>
        /// 不需要调整的商户
        /// </summary>
        private List<long> excludeShopIds = new List<long> { 1255031, 1255131, 1275077, 7777777 };

        /// <summary>
        /// 必须包含得商户 1260717 纪梵
        /// </summary>
        private List<long> includeShopIds= new List<long> { 1260717 };

        /// <summary>
        /// 昂捷渠道商品Id 测试环境 74 正式环境 48
        /// </summary>
        private long channelId = 48;

        public void Flush() {
            Console.WriteLine("欢迎使用 积分商城 昂捷商品数据刷新程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1.昂捷渠道数据已经添加");
            Console.WriteLine("2.确保相关配置已经准备好");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 15 分钟）");
            Console.ReadLine();

            RMISProductFlushBusiness.GetInstance.Flush(mallId, excludeShopIds, includeShopIds, channelId);
        }
    }
}
