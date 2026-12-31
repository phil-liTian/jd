using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 猫管家已核销列表查询接口参数
    /// </summary>
    public class GetVerifyListParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long userID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetVerifyListParam()
        {
            pageSize = 10;
            pageIndex = 1;
        }
    }
}
