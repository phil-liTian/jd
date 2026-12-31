using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetUserInfoChangeItemsResponse : ResponseModel<GetUserInfoChangeItemsModel>
    {

    }

    public class GetUserInfoChangeItemsModel
    {
        public List<UserInfoChangeItemsModel> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    public class GetUserInfoChangeItemsRequest : RequestModel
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
        /// 记录ID
        /// </summary>
        public long HistoryID { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; }
    }
    /// <summary>
    /// 降级预计算Model
    /// </summary>
    public class UserInfoChangeItemsModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 用户资料变更历史表id
        /// </summary>
        public long HistoryID { get; set; }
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
        /// <summary>
        ///发生变更的字段名描述
        /// </summary>
        public string FieldDesc { get; set; }
        /// <summary>
        ///发生变更的字段名
        /// </summary>
        public string FieldName { get; set; }
        /// <summary>
        ///变更后的字段值
        /// </summary>
        public string NewValue { get; set; }
        /// <summary>
        ///变更后的字段值描述
        /// </summary>
        public string NewValueDesc { get; set; }
        /// <summary>
        ///变更前的字段值
        /// </summary>
        public string OldValue { get; set; }
        /// <summary>
        ///变更前的字段值描述
        /// </summary>
        public string OldValueDesc { get; set; }
    }
}
