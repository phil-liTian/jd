using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class DeliverTemplate : Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 层级类别
        /// </summary>
        public TierType TierType { get; set; }

        #region 省市区
        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }
        #endregion

        /// <summary>
        /// 计价方式
        /// </summary>
        public DeliverTemplateType DeliverTemplateType { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public int SendTime { get; set; }

        /// <summary>
        /// 运送方式（1：快递； 2：EMS； 3：平邮 ；4，京东速配）
        /// </summary>
        public List<TransportFormType> TransportFormTypeList { get; set; }

        /// <summary>
        /// 是否包邮
        /// </summary>
        public ShoulderFreightType ShoulderFreightType { get; set; }

        /// <summary>
        /// 满额包邮方式
        /// </summary>
        public SatisfyPinkageType SatisfyPinkageType { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 快递其他配置
        /// </summary>
        public List<DeliverTemplateDetail> DetailList { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion


        public DeliverTemplate()
        {
            this.DetailList = new List<DeliverTemplateDetail>();
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            this.Status = Mc.Mall.Enum.Status.Normal;
            this.TransportFormTypeList = new List<TransportFormType>();
            this.ShoulderFreightType = ShoulderFreightType.CustomFreight;
        }
    }

    /// <summary>
    /// 默认模板配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeliverTemplateDetail
    {
        /// <summary>
        /// 区域ID
        /// </summary>
        public List<int> AreaIds { get; set; }

        /// <summary>
        /// 区域名称
        /// </summary>
        public string AreaNames { get; set; }

        /// <summary>
        /// 首件
        /// </summary>
        public int FirstNumber { get; set; }

        /// <summary>
        /// 首件运费
        /// </summary>
        public decimal FirstAmount { get; set; }

        /// <summary>
        /// 续件
        /// </summary>
        public int NextNumber { get; set; }

        /// <summary>
        /// 续件运费
        /// </summary>
        public decimal NextAmount { get; set; }

        /// <summary>
        /// 满xx元包邮（若为 null 或 0 ，则表示未配置且不启用此值）
        /// </summary>
        public decimal? SatisfyPinkage { get; set; }

        /// <summary>
        /// 运费模板类型
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeliverTemplateDetail()
        {
            AreaIds = null;
        }
    }
}
