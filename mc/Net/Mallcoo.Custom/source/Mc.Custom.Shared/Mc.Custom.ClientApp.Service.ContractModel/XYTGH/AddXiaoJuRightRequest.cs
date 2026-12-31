using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XYTGH
{
    /// <summary>
    /// 添加小桔权益
    /// </summary>
    public class AddXiaoJuRightRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }
        /// <summary>
        /// 业务ID(必填，根据该字段判断唯一性)  
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 交易时间(必填)   格式：yyyy-MM-dd HH:mm:ss  
        /// </summary>
        public DateTime? Time { get; set; }
    }
}
