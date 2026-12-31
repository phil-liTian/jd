using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity.Sales
{
    /// <summary>
    /// 销售-日销售数据
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesDataDaily : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }


        /// <summary>
        /// （收入）上报日期,唯一索引控制
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime IncomeDate { get; set; }

        /// <summary>
        /// （收入）上报总金额
        /// </summary>
        public double IncomeAmount { get; set; }

        /// <summary>
        /// （收入）上报总笔数
        /// </summary>
        public int IncomeCount { get; set; }


        /// <summary>
        /// 商家当月有上报数据加1，计算上报状态
        /// </summary>
        public int ReportShopCount { get; set; }

        /// <summary>
        /// 是否上报完成
        /// </summary>
        public bool IsFinished { get; set; }


        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// （收入）上报日期，年
        /// </summary>
        public int IncomeYear { get; set; }
        /// <summary>
        /// （收入）上报日期，月
        /// </summary>
        public int IncomeMonth { get; set; }
        /// <summary>
        /// （收入）上报日期，日
        /// </summary>
        public int IncomeDay { get; set; }

        /// <summary>
        /// 审核金额
        /// </summary>
        public double ApproveAmount { get; set; }

        /// <summary>
        /// 审核笔数
        /// </summary>
        public int ApproveCount { get; set; }

        public SalesDataDaily()
        {
            CreateTime = UpdateTime = DateTime.Now;
        }

    }

}
