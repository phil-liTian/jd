using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获邀请记录接口
    /// </summary>
    public class GetInviteRecordRequest: RequestModel
    {

        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public  int PageIndex { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public  int PageSize { get; set; }

        public GetInviteRecordRequest() {
            PageIndex = 1;
            PageSize = 10;

        }
    }
}
