using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetUserInfoChangeHistoryResponse : ResponseModel<GetUserInfoChangeHistoryModel>
    {

    }

    public class GetUserInfoChangeHistoryModel
    {
        public List<UserInfoChangeHistoryModel> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    public class GetUserInfoChangeHistoryRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 记录创建时间-起始
        /// </summary>
        public DateTime? CreateStartTime { get; set; }
        /// <summary>
        /// 记录创建时间-结束
        /// </summary>
        public DateTime? CreateEndTime { get; set; }
        /// <summary>
        /// 变更来源 1| 后台 2| 前端 3| 接口
        /// </summary>
        public int ModifySource { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class UserInfoChangeHistoryModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreaterID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creater { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public int ModifySource { get; set; }
        /// <summary>
        ///变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public string ModifySourceDesc { get; set; }
    }
}
