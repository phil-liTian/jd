using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 营销活动
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanActivity : Extend, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 活动分类
        /// </summary>
        public TuanActivityType Type { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public TuanActivityStatus Status { get; set; }

        /// <summary>
        /// 参加活动商品数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 商品参与活动类型
        /// </summary>
        public GoodsJoinActivityType GoodsJoinType { get; set; }

        #region 全局限量购买独有

        /// <summary>
        /// 团购商品限购种类
        /// </summary>
        public int KindLimit { get; set; }

        /// <summary>
        /// 商品限购类型
        /// </summary>
        public GoodsLimitType? GoodsLimitType { get; set; }

        /// <summary>
        /// 团购商品限购机会
        /// </summary>
        public int ChanceLimit { get; set; }

        /// <summary>
        /// 额外机会说明
        /// </summary>
        public string ExtraChanceDesc { get; set; }
        #endregion
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreateUserID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdateUserID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 获取规则说明的方法
        /// </summary>
        /// <returns></returns>
        public string GetDescription()
        {
            string desc = string.Empty;
            if (GoodsLimitType == Enum.GoodsLimitType.BuyChance)
            {
                desc = string.Format("【{0}】活动商品，您可以任意选购{1}件", TagName, ChanceLimit);
            }
            else
            {
                desc = string.Format("【{0}】活动商品，您可以任意选购{1}种", TagName, KindLimit);
            }
            return desc;
        }
    }
}
