using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model
{
    /// <summary>
    /// 用户标签
    /// </summary>
    public class UserTagModel
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public String Name { get; set; }

        /// <summary>
        /// 标签分组
        /// </summary>
        public String Group { get; set; }

        /// <summary>
        /// 标签类别
        /// </summary>
        public String Type { get; set; }


    }

}
