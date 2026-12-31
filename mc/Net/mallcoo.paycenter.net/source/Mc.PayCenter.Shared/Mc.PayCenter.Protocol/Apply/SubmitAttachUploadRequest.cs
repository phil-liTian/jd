using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 附件上传申请参数
    /// </summary>
    public class SubmitAttachUploadRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 打款金额
        /// </summary>
        public string Body { get; set; }
        /// <summary>
        /// 商户Id（ShopPayAccount主键）
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 进件类别
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }

        /// <summary>
        /// 查询key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return Id.ToString();
        }
    }
}
