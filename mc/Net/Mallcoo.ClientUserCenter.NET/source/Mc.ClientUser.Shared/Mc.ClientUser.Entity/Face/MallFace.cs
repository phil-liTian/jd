using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 商场Face厂商信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallFace:IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场基准FaceID
        /// </summary>
        public string BaseFaceID { get; set; }
        /// <summary>
        /// 厂商ID
        /// </summary>
        public FaceVendorType VendorID { get; set; }
        /// <summary>
        /// FaceID
        /// </summary>
        public string FaceID { get; set; }
        /// <summary>
        /// Face图片
        /// </summary>
        public string FaceImg { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// Face图像信息
        /// </summary>
        //public MallFaceInfo FaceInfo { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }
        #endregion

        /// <summary>
        /// 商场Face图像信息
        /// </summary>
        //[BsonIgnoreExtraElements]
        //public class MallFaceInfo
        //{
        //    /// <summary>
        //    /// 年龄
        //    /// </summary>
        //    public int? Age { get; set; }
        //    /// <summary>
        //    /// 性别
        //    /// </summary>
        //    public GenderType? Gender { get; set; }
        //}

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallFace()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
