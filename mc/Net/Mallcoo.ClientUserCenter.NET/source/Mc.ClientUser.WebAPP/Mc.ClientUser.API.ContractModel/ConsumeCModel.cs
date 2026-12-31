using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class ConsumeCModel
    {
    } 

    public class GetConsumeListRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一页总条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 当前页面
        /// </summary>
        public int PageIndex { get; set; }
    }

    public class GetConsumeListResponse : ResponseModel<ConsumeCModel>
    {

    }
}
