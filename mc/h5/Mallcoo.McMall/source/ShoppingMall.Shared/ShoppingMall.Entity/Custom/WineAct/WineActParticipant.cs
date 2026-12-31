using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酒局活动参与人信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineActParticipant : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局活动ID（WineActivity.ID）
        /// </summary>
        public long WaID { get; set; }

        /// <summary>
        /// 参与人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 参与人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 参与人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 组局人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WineActParticipant()
        {

        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="waID"></param>
        /// <param name="uID"></param>
        /// <param name="nickName"></param>
        /// <param name="headImg"></param>
        /// <param name="mobile"></param>
        public WineActParticipant(long mallID, long waID, long uID, string nickName, string headImg, string mobile)
        {
            MallID = mallID;
            WaID = waID;
            UID = uID;
            NickName = nickName;
            HeadImg = headImg;
            Mobile = mobile;
        }
    }
}
