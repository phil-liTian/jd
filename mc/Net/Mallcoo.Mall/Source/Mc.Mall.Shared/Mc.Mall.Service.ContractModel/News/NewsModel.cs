using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Service.ContractModel.News
{
    /// <summary>
    /// 公告入参
    /// </summary>
    public class GetNewsRequest: RequestModel
    {
        /// <summary>
        /// 发布平台ID 1|运营平台 2|IMS智能营销 3|BI数据分析 4|云CRM 5|商管平台 6|服务市场 7|ME数据统计 8|开放平台 9|接口监控平台 10|店铺销售监控系统
        /// </summary>
        public int? PlatformID;

        /// <summary>
        /// 发布开始时间
        /// </summary>
        public DateTime? startTime;

        /// <summary>
        /// 发布结束时间
        /// </summary>
        public DateTime? endTime;

    }

    /// <summary>
    /// 公告出参
    /// </summary>
    public class NewsResponse : ResponseModel<List<GetNews>>
    {

    }

    /// <summary>
    /// 公告参数
    /// </summary>
    public class GetNews
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title;

        /// <summary>
        /// 类别(发布类型)
        /// </summary>
        public string Category;

        /// <summary>
        /// 类别ID(发布类型ID)
        /// </summary>
        public int? CategoryID;

        /// <summary>
        /// 发布平台ID
        /// </summary>
        public int? PlatformID;

        /// <summary>
        /// 发布平台
        /// </summary>
        public string Platform;

        /// <summary>
        /// 内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 发布开始日期
        /// </summary>
        public DateTime PubDateStart;

        /// <summary>
        /// 发布状态（1：正常； -1：已删除）
        /// </summary>
        public Status Status;

        /// <summary>
        /// IP
        /// </summary>
        public string IP;

        /// <summary>
        /// 发布人
        /// </summary>
        public string Creator;

        /// <summary>
        /// 发布人ID
        /// </summary>
        public long? CreatorID;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Createtime;

        /// <summary>
        /// 修改者
        /// </summary>
        public string UpdateUser;

        /// <summary>
        /// 修改者ID
        /// </summary>
        public long? UpdateUserID;

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime;
    }
}
