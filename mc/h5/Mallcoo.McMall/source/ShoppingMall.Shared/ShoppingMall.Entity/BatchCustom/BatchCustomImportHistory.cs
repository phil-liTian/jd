using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制单导入历史记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchCustomImportHistory : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量下单编号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 导出数量
        /// </summary>
        public int Qutity { get; set; }

        /// <summary>
        /// 导入批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 导出状态 1 成功  2 失败
        /// </summary>
        public int ImportStatus { get; set; }


        /// <summary>
        /// 导入结果
        /// </summary>
        public string Msg { get; set; }

        public BatchCustomImportHistory()
        {
        }

        public BatchCustomImportHistory(long mallID, string bCOrderNo, int qutity, string batchNo, int importStatus)
        {
            MallID = mallID;
            BCOrderNo = bCOrderNo;
            Qutity = qutity;
            BatchNo = batchNo;
            ImportStatus = importStatus;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
