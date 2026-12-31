using Mc.Mall.Code;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Preferential
{
    public class RightsSetModel
    {
        /// <summary>
        /// 是否存在数据
        /// </summary>
        public bool IsHasData { get; set; } = false;
        /// <summary>
        /// 没有数据的原因
        /// </summary>
        public string Mess { get; set; }
        /// <summary>
        /// 是否有权限编辑
        /// </summary>
        public bool IsHasEdit { get; set; }
        /// <summary>
        /// 优惠配置列表
        /// </summary>
        public List<RightsSetParam> List { get; set; }
    }

    public class RightsSetParam
    {

        public long MallID { get; set; }

        public long ID { get; set; }

        public string TypeName { get; set; }

        public string RightName { get; set; }

        public string RightTypeName { get; set; }

        public string OrderRecord { get; set; }

        public string Href { get; set; }

        public Status Status { get; set; } = Status.Normal;

        public string StatusName { get { return Status.GetDesc(); } }
    }
}
