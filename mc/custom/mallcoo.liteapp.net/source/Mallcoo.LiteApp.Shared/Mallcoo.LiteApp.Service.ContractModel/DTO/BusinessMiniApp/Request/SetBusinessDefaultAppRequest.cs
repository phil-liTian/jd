using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 设置业务默认小程序
    /// </summary>
    public class SetBusinessDefaultAppRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 使用环境
        /// </summary>
        public UseEnvironmentType UseEnvironmentType { get; set; }

        /// <summary>
        /// 业务
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 小程序appid
        /// </summary>
        public long MiniId { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 查询key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
