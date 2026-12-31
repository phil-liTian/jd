using Mc.ClientUser.Enum.OcrTemplate;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OCRTemplate
{
    /// <summary>
    /// 自动运维测试
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrAutomationTestTask : IAutoIncr<long>
    { /// <summary>
      ///自增主键
      /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 任务名称
        /// </summary>
        public string TaskName { get; set; }
        /// <summary>
        /// 环境类型（本地和测试|0，预生产|1，生产|2）
        /// </summary>
        public string EnvironmentType { get; set; }
        /// <summary>
        /// 样本范围
        /// </summary>
        public SampleRangeType SampleRangeType { get; set; }
        /// <summary>
        /// 样本上传文件名称
        /// </summary>
        public string SampleFileName { get; set; }
        /// <summary>
        /// 样本上传文件路径
        /// </summary>
        public string SampleFilePath { get; set; }
        /// <summary>
        /// 模版上传文件名称
        /// </summary>
        public string TemplateFileName { get; set; }
        /// <summary>
        /// 模版上传文件路径
        /// </summary>
        public string TemplateFilePath { get; set; }
        /// <summary>
        /// 取用模版方式
        /// </summary>
        public TemplateType TemplateType { get; set; }
        /// <summary>
        /// 执行状态
        /// </summary>
        public QueueTaskStatus TaskStatus { get; set; }
        /// <summary>
        /// 是否执行识别任务0-未执行,1-已执行
        /// </summary>
        public int IsDiscern { get; set; }
        /// <summary>
        ///完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishedTime { get; set; }

        /// <summary>
        /// 0:不运维;1:线上
        /// </summary>
        public int AutomationAmountLock { get; set; }
        /// <summary>
        /// 自动运维金额模式
        /// 0:默认值
        /// 1:对于待更替商户-模板，结合原有min、max进行两论回测
        /// 2:待更替商户-模板中，max、min直接做更新替换
        /// 3:待更替商户-模板中，max、min全部不做替换
        /// 4:对于待更替商户-模板，结合原有type、前置词进行两论回测
        /// </summary>
        public int AutomationAmountMode { get; set; }
        /// <summary>
        /// 0:不运维;1:线上
        /// </summary>
        public int AutomationDateLock { get; set; }
        /// <summary>
        /// 0:不运维;1:线上
        /// </summary>
        public int AutomationTimeLock { get; set; }
        /// <summary>
        /// 0:不运维;1:线上
        /// </summary>
        public int AutomationShopAliasLock { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public OcrAutomationTestTask()
        {
            IsDiscern = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
