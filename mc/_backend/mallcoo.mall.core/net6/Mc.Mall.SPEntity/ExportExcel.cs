using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class ExportExcel : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 后台用户名/开放平台APPID (注：通过开放写入的数据为AppID)
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }


        #region ExportExcelType
        private ExportExcelType _exportExcelType;
        /// <summary>
        /// 导出类型(弃用,ExportType取代)
        /// </summary>
        [Obsolete]
        public ExportExcelType ExportExcelType { get { return _exportExcelType; } set { try { _exportExcelType = value; ExportType = (int)value; } catch { } } }
        /// <summary>
        /// 导出类型
        /// </summary>s
        public int ExportType { get; set; }

        #endregion 

        /// <summary>
        /// 查询条件
        /// </summary>
        public string FilterExp { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportExcelStatus ExportExcelStatus { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始导出时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExportInTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ExportExcel()
        {
            ExportExcelStatus = ExportExcelStatus.Queue;
            CreateTime = DateTime.Now;
        }
    }
}
