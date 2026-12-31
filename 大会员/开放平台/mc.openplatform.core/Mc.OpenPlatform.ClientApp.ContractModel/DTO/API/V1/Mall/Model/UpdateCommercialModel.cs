using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Model
{
    public class UpdateCommercialModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string ParentID { get; set; }

        /// <summary>
        /// 业态类型
        /// </summary>
        public int Type { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

    }
}
