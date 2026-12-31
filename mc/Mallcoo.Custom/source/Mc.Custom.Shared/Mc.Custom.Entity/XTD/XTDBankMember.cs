using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地-建行 
    /// </summary>
    public class XTDBankMember: BaseDBModel, IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
       [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 小程序openid
        /// </summary>
        public string MiniOpenID { get;set; }
        /// <summary>
        /// 验证状态   
        /// 0——代表用户有MUSE新天地卡并且手机号跟预留的手机号一致；
        /// 1——代表用户有MUSE新天地卡但手机号跟预留的手机号不一致；
        /// 2——代表用户没有绑卡或者用户没有MUSE新天地卡
        /// </summary>
        public string VerifyStatus { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public  DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public  long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public  string Creator { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public  long UserId { get; set; }
        /// <summary>
        /// 会员卡编号
        /// </summary>
        public  string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public  string Mobile { get; set; }
        /// <summary>
        ///是否升级卡级成功
        /// </summary>
        public bool isUpgradeSuccess { get; set; }
        /// <summary>
        /// 卡级失败原因
        /// </summary>
        public string UpgradeFailMessage { get; set; }
        /// <summary>
        /// 是否添加标签成功
        /// </summary>
        public bool IsAddTagSuccess { get; set; }
        /// <summary>
        /// 添加标签失败原因
        /// </summary>
        public string AddTagFailMessage { get; set; }
        /// <summary>
        /// /
        /// </summary>
        /// <returns></returns>
        public override object GetId()
        {
            return ID;
        }
    }

}
