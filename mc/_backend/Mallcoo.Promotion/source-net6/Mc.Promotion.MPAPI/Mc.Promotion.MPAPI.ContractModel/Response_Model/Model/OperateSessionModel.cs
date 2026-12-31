using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 操作场次数据
    /// </summary>
    public class OperateSessionModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 操作数量【正数增加，负数减少】
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// 操作类型【1、新增；2、修改；3、删除】
        /// </summary>
        public int OperateType { get; set; }
    }
}
