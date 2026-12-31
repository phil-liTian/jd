using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Fund
{
    [BsonIgnoreExtraElements]
    public class FundDetailExportTask : TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// 提现单号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 账单导出任务类型
        /// </summary>
        public BillExportTaskType BillExportTaskType { get;set; }


        /// <summary>
        /// 导出时间范围类型
        /// </summary>
        public ExportTimeRangeType TimeRangeType { get; set; }


        /// <summary>
        ///导出自定义时间段-起始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 导出自定义时间段-截止日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 导出时间范围-默认月份时间段
        /// </summary>
        public string ExportMonthDesc { get; set; }
        /// <summary>
        /// 导出获取状态
        /// </summary>
        public ExportAcquireStatus Status { get; set; }
        /// <summary>
        /// 接收邮箱
        /// </summary>
        public string ReceiveEmail { get; set; }
        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 发送成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendSuccessTime { get; set; }

        /// <summary>
        /// 错误原因
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 开始导出时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExportInTime { get; set; }


        public FundDetailExportTask()
        {
            CreateTime = DateTime.Now;
            Status = ExportAcquireStatus.Queue;
        }
        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplyUserId { get; set; }

        /// <summary>
        /// 申请人姓名
        /// </summary>
        public string ApplyUserName { get; set; }
        /// <summary>
        /// 申请账号
        /// </summary>
        public string ApplyAccount { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 扩展过滤器
        /// </summary>
        public string FilterExp { get; set; }

        /// <summary>
        /// Key值
        /// </summary>
        /// <returns></returns>
        public override string GetSerchKey()
        {
            return ID.ToString();
        }
    }
}
