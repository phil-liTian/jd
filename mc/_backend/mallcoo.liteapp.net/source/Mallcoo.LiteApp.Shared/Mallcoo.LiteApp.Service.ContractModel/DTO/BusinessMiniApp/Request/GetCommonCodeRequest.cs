using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取通用链接
    /// 此通用链接可以被多平台使用
    /// </summary>
    public class GetCommonCodeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 多个地址，暂时没有限制多少数据，最好不要太多
        /// </summary>
        public List<GetCommonCodeUrlEntity> GetCommonCodeUrlEntities { get; set; }

        /// <summary>
        /// 业务平台
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }

    /// <summary>
    /// 支持传入多个url
    /// </summary>
    public class GetCommonCodeUrlEntity
    {
        /// <summary>
        /// 请保证key不重复
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 原链接
        /// </summary>
        public string Url { get; set; }
    }
}
