using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    public class AddMemberTagParam:BaseParam
    {
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///标签ID
        /// </summary>
        public List<long> TagIDList;

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
    }
}
