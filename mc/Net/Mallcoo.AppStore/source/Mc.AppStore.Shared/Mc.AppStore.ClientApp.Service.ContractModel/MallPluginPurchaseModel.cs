using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.AppStore.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 商场购买过插件
    /// </summary>
    public class MallPluginPurchaseModel
    {
        /// <summary>
        /// 插件ID
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 插件名称
        /// </summary>
        public string PName { get; set; }
        /// <summary>
        /// 插件编号
        /// </summary>
        public string PSerialNo { get; set; }

        /// <summary>
        /// 插件状态(2|已启用 1|未开始 0|已过期 -1|已删除 -2|已禁用 -3|已取消 )
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 通过插件集合查询商场购买过的插件集合
    /// </summary>
    public class MallPluginPurchaseResponse:ResponseModel<List<MallPluginPurchaseModel>>
    {

    }
}
