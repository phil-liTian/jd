using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    public class GetNomalApppTypeListModel
    {
        /// <summary>
        /// 类型ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否基础应用类型
        /// </summary>
        public bool IsBaseType { get; set; }

    }
}
