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
    /// 绑定车辆
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BindCarInfo : IEntity<string>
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
        /// 授权渠道
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        /// <summary>
        /// 已授权的多个渠道，适应于增加招行后
        /// </summary>
        public List<AuthChannel> AuthChannelList { get; set; }

        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }


        /// <summary>
        /// 解绑方式（未解绑|0，H5|1，后台|2，注销会员自动解绑|3）  add by wulefu 20190704
        /// </summary>
        public int UnBindType { get; set; }
        
        /// <summary>
        /// 解绑原因  add by wulefu 20190704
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
        /// 订阅记录Id
        /// </summary>
        public string AuthApplyId { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }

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

        public BindCarInfo()
        {
            AuthChannel = AuthChannel.NoChannel;
            Status = 1;
            IsDel = false;
            CreateTime = DateTime.Now;
            UnBindType = 0;
            BindType = 0;
            UpdateTime = DateTime.Now;
        }
    }
}
