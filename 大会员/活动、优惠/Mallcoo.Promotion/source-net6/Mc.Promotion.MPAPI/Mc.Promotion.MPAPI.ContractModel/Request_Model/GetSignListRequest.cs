using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Request_Model
{
    /// <summary>
    /// 查询报名记录列表入参
    /// </summary>
    public class GetSignListRequest: PageBaseRequestModel
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string KeyWord { get; set; }
        /// <summary>
        /// 查询状态【0、全部；1、待审核；2、未签到；3、已签到】
        /// </summary>
        public int SearchType { get; set; } = 0;
    }
}
