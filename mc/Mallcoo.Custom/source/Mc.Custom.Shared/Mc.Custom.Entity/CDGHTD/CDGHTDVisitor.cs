using Mc.Custom.Enum.CDGHTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CDGHTD
{
    [BsonIgnoreExtraElements]
    public class CDGHTDVisitor : LBaseMPEntity
    {

        public long UID { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string IDcard { get; set; }
        public string Avatar { get; set; }
        public int SysNo { get; set; }
        public string DepartName { get; set; }
        public int DepartId { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        public VisitorReason VisitorReason { get; set; }
        public PersonType PersonType { get; set; }
        public string VisitQrCode { get; set; }

    }
    /// <summary>
    /// 点歌记录列表
    /// </summary>
    public class CDGHTDPlaySongRecord : LBaseMPEntity
    {
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string MallCardNum { get; set; }
        public string SongID { get; set; }
        public string SongTitle { get; set; }
        //
        public int PlayStatus { get; set; }
        public string PlayErrorMessage { get; set; }
        public string VCode { get; set; }
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        public string OrderNo { get; set; }
    }
    /// <summary>
    /// 全局配置
    /// </summary>
    public class CDGHTDSongConfig : LBaseMPEntity
    {
        public int PerPersonPerDayLimit { get; set; }
        public int PerDayLimit { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

    }
    /// <summary>
    /// 管理歌单
    /// </summary>
    public class CDGHTDManageSongOrder : LBaseMPEntity
    {
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        public string SongID { get; set; }
        public string SongTitle { get; set; }
        /// <summary>
        /// 歌曲状态 1 正常   0 下线
        /// </summary>
        public int SongStatus { get; set; } = 1;


    }

    public class CDGHTDManageSongCouponRecord : LBaseMPEntity
    {
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        public string SongID { get; set; }
        public string SongTitle { get; set; }
        public string VCode { get; set; }
        public string CouponResCode { get; set; }
        public string CouponResData { get; set; }
        public string UserName { get; set; }
        public long UseID { get; set; }
        public string Phone { get; set; }
    }



}
