using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 品牌
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Brand : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 英文名
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 别名
        /// </summary>
        public string OtherNames { get; set; }

        /// <summary>
        /// 品牌logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///微博账号
        /// </summary>
        public string SinaWeibo { get; set; }

        /// <summary>
        /// 腾讯微博账号
        /// </summary>
        public string TcWeibo { get; set; }

        /// <summary>
        ///微信号
        /// </summary>
        public string WeChat { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 发展商
        /// </summary>
        public string Developer { get; set; }

        /// <summary>
        /// 品牌类型，国际品牌/国内品牌
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 网址
        /// </summary>
        public string WebSite { get; set; }

        /// <summary>
        /// 目标客群
        /// </summary>
        public string Customer { get; set; }

        /// <summary>
        /// 店面数量
        /// </summary>
        public string ShopNumber { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// 目标客群性别
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 目标客群年龄类别，少年/青年
        /// </summary>
        public string AgeType { get; set; }

        /// <summary>
        /// 目标客群年龄段，21岁~30岁
        /// </summary>
        public string AgeGroup { get; set; }

        /// <summary>
        /// 消费类型，生活类消费/商务消费
        /// </summary>
        public string ConsumeType { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public string Grade { get; set; }

        /// <summary>
        /// 风格
        /// </summary>
        public string Style { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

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
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        ///新品图集合
        /// </summary>
        public List<NewProd> NewProductList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Brand()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            NewProductList = new List<NewProd>();
        }
    }

    /// <summary>
    /// 新品图
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class NewProd
    {
        /// <summary>
        /// 新品图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
