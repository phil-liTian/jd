using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    public class ShopRelationMqRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 唯一ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 第三方ID（投放时传入的一级渠道ID）【删除投放时无值】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 对应的商户ID集合【删除投放时无值】
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 渠道ID（投放时传入的PutInChannelID）
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 操作类型（1：删除，2：修改）
        /// </summary>
        public int OperateType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}-{ThirdPartyID}-{CVRID}";
        }
    }
}
