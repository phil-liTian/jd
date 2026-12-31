using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 数据字典返回结果
    /// </summary>
    public class BasicDataModel
    {
        /// <summary>
        /// 数据主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 排序编号
        /// </summary>
        public long SortNum { get; set; }

        /// <summary>
        /// 是否选中
        /// </summary>
        public bool Checked { get; set; }

        /// <summary>
        /// 子集
        /// </summary>
        public List<BasicDataModel> ChildList { get; set; }
    }
}
