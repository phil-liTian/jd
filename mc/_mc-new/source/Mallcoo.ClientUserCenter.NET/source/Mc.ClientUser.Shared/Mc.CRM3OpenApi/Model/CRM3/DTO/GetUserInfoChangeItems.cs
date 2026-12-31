using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取查询用户资料修改记录 入参
    /// </summary>
    public class GetUserInfoChangeItemsRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户资料变更历史表id
        /// </summary>
        public long historyId { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int pageSize { get; set; }
    }

    public class GetUserInfoChangeItemsResponse
    {
        public List<GetUserInfoChangeItemsDTO> list { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public int totalCount { get; set; }
    }

    /// <summary>
    /// 查询用户资料修改记录
    /// </summary>
    public class GetUserInfoChangeItemsDTO
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }
        /// <summary>
        /// 用户资料变更历史表id
        /// </summary>
        public long historyId { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long createrId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string creater { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string createTime { get; set; }
        /// <summary>
        /// 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public int modifySource { get; set; }
        /// <summary>
        ///变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public string modifySourceDesc { get; set; }
        /// <summary>
        ///发生变更的字段名描述
        /// </summary>
        public string fieldDesc { get; set; }
        /// <summary>
        ///发生变更的字段名
        /// </summary>
        public string fieldName { get; set; }
        /// <summary>
        ///变更后的字段值
        /// </summary>
        public string newValue { get; set; }
        /// <summary>
        ///变更后的字段值描述
        /// </summary>
        public string newValueDesc { get; set; }
        /// <summary>
        ///变更前的字段值
        /// </summary>
        public string oldValue { get; set; }
        /// <summary>
        ///变更前的字段值描述
        /// </summary>
        public string oldValueDesc { get; set; }
    }

}
