using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 绑定车辆  -  交投
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomBindCarInfo : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 绑定的车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PlateNoColor { get; set; }

        /// <summary>
        /// 动力类型
        /// </summary>
        public string PowerType { get; set; }

        /// <summary>
        /// 车辆所属
        /// </summary>
        public string Ownership { get; set; }

        /// <summary>
        /// ETC开通情况 0 未开通  1 已开通
        /// </summary>
        public int ETCStatus { get; set; }

        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 解绑方式（未解绑|0，H5|1，后台|2）  add by wulefu 20190704
        /// </summary>
        public int UnBindType { get; set; }
        
        /// <summary>
        /// 解绑原因
        /// </summary>
        public string Reason { get; set; }
        
        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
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
        /// 绑定方式（用户绑定|0，后台绑定|1）
        /// </summary>
        public int BindType { get; set; }

        /// <summary>
        /// 后台绑定人 ID
        /// </summary>
        public long BindUserId { get; set; }

        /// <summary>
        /// 后台绑定人 名称
        /// </summary>
        public string BindUserName { get; set; }

        public CustomBindCarInfo()
        {
            Status = 1;
            IsDel = false;
            CreateTime = DateTime.Now;
            UnBindType = 0;
            BindType = 0;
            UpdateTime = DateTime.Now;
        }
    }
}
