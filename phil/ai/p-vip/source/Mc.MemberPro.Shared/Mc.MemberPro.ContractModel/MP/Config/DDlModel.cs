using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MemberPro.ContractModel.MP.Config
{
    /// <summary>
    /// 卡级名称下拉框Model
    /// </summary>
    public class DDlModel
    {
        /// <summary>
        /// 主键ID（select2自动补全要求）
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 名称（select2自动补全要求）
        /// </summary>
        public string name { get; set; }
    }
}
