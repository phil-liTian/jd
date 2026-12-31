using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 公共商品库-渠道
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductChannel : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 商品库ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场Id 0表示公共商品库渠道
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品库名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品库备注
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 运费模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 来源类型
        /// </summary>
        public Enum.ProductSource3TP SourceType { get; set; }


        /// <summary>
        /// 集团ID 
        /// </summary>
        public long GroupID { get;set; }

        #region 跨境交易相关配置
        /// <summary>
        /// 是否跨境交易（true：是，false：否）
        /// </summary>
        public bool IsCrossBorderTran { get; set; }

        /// <summary>
        /// 平台海关备案编号
        /// </summary>
        public string PlatformCustomsRecordNo { get; set; } = "";

        /// <summary>
        /// 平台海关备案名称
        /// </summary>
        public string PlatformCustomsRecordName { get; set; } = "";
        #endregion

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        public ProductChannel()
        {

            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
