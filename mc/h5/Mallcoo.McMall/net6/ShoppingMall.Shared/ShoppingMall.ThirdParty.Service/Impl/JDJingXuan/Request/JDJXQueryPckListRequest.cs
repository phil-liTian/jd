using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request
{
    /// <summary>
    /// 权益包信息查询接口
    /// </summary>
    public class JDJXQueryPckListRequest: JDJXBaseRequest
    {
        /// <summary>
        /// 权益包编号集合
        /// 对应权益包编号。为权益包编号集合，逗号分分割,例2个权益包的权益包编号”XXXXXX,XXXXXX”,单次最多可以传15个权益包;
        /// 如入参中包含【权益包编号集合】，则【pageNum】与【pageSize】必须为空。
        /// </summary>
        public string packageNoList { get; set; }

        /// <summary>
        /// 页码
        /// 调取对应权益池中权益包时入参的页数。
        /// 如入参中包含【pageNum】与【pageSize】则【权益包编号集合】必须为空。
        /// 如入参中包含【pageNum】时，则【pageSize】为必填。
        /// </summary>
        public int? pageNum { get; set; }

        /// <summary>
        /// 单页数量
        /// 单次调取的权益包列表数量，大最值为15，建议为10。
        /// 如入参中包含【Pagesize】时，则【page】为必填。
        /// </summary>
        public int? pageSize { get; set; }


        /// <summary>
        /// 权益池编号
        /// 由菁权益平台在该机构下的项目中配置的权益池，该项目ID只能调取该权益池下的权益包编号。
        /// </summary>
        public string poolId { get; set; }
    }
}
