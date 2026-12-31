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
    public class GetUserInfoChangeHistoryRequest : BaseRequest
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
        /// 变更来源 1| 后台 2| 前端 3| 接口
        /// </summary>
        public int modifySource { get; set; }
        /// <summary>
        /// 变更时间起
        /// </summary>
        public string createTimeStart { get; set; }
        /// <summary>
        /// 变更时间止
        /// </summary>
        public string createTimeEnd { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int pageSize { get; set; }
        public GetUserInfoChangeHistoryRequest()
        {
        }
    }

    public class GetUserInfoChangeHistoryResponse
    {
        public List<GetUserInfoChangeHistoryDTO> list { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public int totalCount { get; set; }
    }

    /// <summary>
    /// 查询用户资料修改记录
    /// </summary>
    public class GetUserInfoChangeHistoryDTO
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }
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
    }

}
