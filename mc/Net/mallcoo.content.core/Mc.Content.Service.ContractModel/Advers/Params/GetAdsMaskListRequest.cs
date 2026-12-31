using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.ContractModel.Advers.Params
{
    /// <summary>
    /// 获取遮罩广告列表入参
    /// </summary>
    public class GetAdsMaskListRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }       

    }
    /// <summary>
    /// 查询详情入参
    /// </summary>
    public class GetAdsMaskDetailRequest:RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 遮罩广告ID
        /// </summary>
        public long MaskID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long? UserID { get; set; }
    }




}
