using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.LH
{
    public class CustomCheckMemberRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// RefID
        /// </summary>
        public string QueryValue { get; set; }


        /// <summary>
        /// 查询方式(1:会员号 2:实体卡号 3:手机号 4:OpenID 5:车牌号)
        /// </summary>
        public int QueryType { get; set; } = 1;
        

    }
}
