using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth.XC
{
    /// <summary>
    /// 外部数据-新城吾悦岗位数据
    /// </summary>
    public class MdmPositionModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 岗位主键
        /// </summary>
        public string hid { get; set; }
        /// <summary>
        /// 上级组织HID
        /// </summary>
        public string superiorHid { get; set; }
        /// <summary>
        ///  数据状态，A是有效，I（大写i）是无效
        /// </summary>
        public string masterdataDataStatus { get; set; }
        /// <summary>
        /// 数据新增或修改，主数据会设置为NULL，业务系统可在此字段上打处理标记
        /// </summary>
        public string masterDataResult { get; set; }
        /// <summary>
        /// 岗位编码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 岗位名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 所属组织单元
        /// </summary>
        public string orgHid { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string psitionStatus { get; set; }
    }
}
