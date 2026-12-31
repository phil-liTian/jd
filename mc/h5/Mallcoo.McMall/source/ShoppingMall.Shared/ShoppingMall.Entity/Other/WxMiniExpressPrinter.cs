using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 微信物流助手-面单打印员
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniExpressPrinter : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        public WxMiniExpressPrinter(long mallID, long shopID, string mobile, long userID,string name, string appID)
            :this()
        {
            MallID = mallID;
            ShopID = shopID;
            Mobile = mobile;
            UserID = userID;
            AppID = appID;
            Name=name;
        }

        public WxMiniExpressPrinter()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }


        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 打印员姓名
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// 微信小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }


    }
}
