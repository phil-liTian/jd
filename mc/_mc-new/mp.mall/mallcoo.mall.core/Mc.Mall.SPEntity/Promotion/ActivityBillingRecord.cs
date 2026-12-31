using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 开票记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActivityBillingRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public List<long> OrderIdList { get; set; }
        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string BusinessOrderNo { get; set; }
        /// <summary>
        /// 跳转URL
        /// </summary>
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 开票结果【1、开票中；2、成功；3；失败】
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 开票金额
        /// </summary>
        public int InvoiceAmount { get; set; }

        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string GoodsClassifyNo { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public long GoodsNo { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public int GoodsRate { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string NormsName { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ActivityBillingRecord()
        {
            Status = 1;
            CreateTime = DateTime.Now;
        }
    }
}
