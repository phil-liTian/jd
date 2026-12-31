using Mc.Custom.Enum.XTD;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取团购配置
    /// </summary>
    public class GrouponConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long  MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}"; 
        }
    }
    /// <summary>
    ///团购配置返回体
    /// </summary>

    public class GrouponConfigResponse : ResponseModel<GrouponConfig>
    { 
    
    
    }
    /// <summary>
    /// 团购配置
    /// </summary>
    public class GrouponConfig 
    {

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 团购展示方式
        /// </summary>
        public CommonTuanShowType CommonTuanShowType { get; set; }
        /// <summary>
        /// 拼团展示方式
        /// </summary>
        public GroupTuanShowType GroupTuanShowType { get; set; }
        /// <summary>
        /// 秒杀
        /// </summary>
        public FlashSaleModel FlashSale { get; set; }
        /// <summary>
        /// 当前时间
        /// </summary>
        public DateTime CurrentTime { get { return DateTime.Now; } }
        /// <summary>
        /// 是否开启每日秒杀
        /// </summary>
        public bool IsOpenDaySeckill { get; set; } = true;
    }
    /// <summary>
    /// 秒杀列表
    /// </summary>
    public class FlashSaleModel 
    {
        /// <summary>
        /// 秒杀展示方式
        /// </summary>
        public FlashTuanShowType FlashTuanShowType { get; set; } = FlashTuanShowType.Horizontal;
        /// <summary>
        /// 团购详情
        /// </summary>
        public object Tuans { get; set; }
    }
}
