using Mc.Custom.Enum.GHHL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.GHHL
{
    /// <summary>
    /// 会员车牌绑定关系表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberCarNo : LBaseMPEntity
    {

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID;

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile;

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo;

        /// <summary>
        /// 车牌号
        /// </summary>
        public List<string> CarNoList;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MemberCarNo()
        {
            CreateTime = DateTime.Now;
        }
    }



}
