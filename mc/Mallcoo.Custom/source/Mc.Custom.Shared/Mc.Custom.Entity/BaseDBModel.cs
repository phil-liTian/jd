using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    #region 泛型基类最好不要直接在这些类中派生子类，方便后期扩展

    /// <summary>
    /// 数据库模型基类
    /// 包含基础的主键、MallID
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseDBModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public virtual long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public virtual string MallName { get; set; }

        public abstract object GetId();
    }

    /// <summary>
    /// 包含用户信息的接口
    /// </summary>
    public interface IAPIUserinfoEntity
    {
        /// <summary>
        /// 用户id
        /// </summary>
        long UserId { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        string UserName { get; set; }
    }

    /// <summary>
    /// 包含会员卡信息的接口
    /// </summary>
    public interface IAPIMallCardEntity
    {
        /// <summary>
        /// 用户id
        /// </summary>
        long UserId { get; set; }
        /// <summary>
        /// 会员卡id
        /// </summary>
        long CardId { get; set; }
        /// <summary>
        /// 会员卡编号
        /// </summary>
        string CardNo { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        string CardName { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        string Mobile { get; set; }
    }

    /// <summary>
    /// 包含用户信息的数据模型基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class APIUserinfoEntity : BaseDBModel, IAPIUserinfoEntity
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public virtual long UserId { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public virtual string UserName { get; set; }
    }

    /// <summary>
    /// 包含会员信息的数据模型基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class APIMallCardEntity : BaseDBModel, IAPIMallCardEntity
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public virtual long UserId { get; set; }
        /// <summary>
        /// 会员卡id
        /// </summary>
        public virtual long CardId { get; set; }
        /// <summary>
        /// 会员卡编号
        /// </summary>
        public virtual string CardNo { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public virtual string CardName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public virtual string Mobile { get; set; }
    }
    /// <summary>
    /// 既包含用户信息又包含会员信息
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class APIMallCardAndUserEntity : BaseDBModel, IAPIUserinfoEntity, IAPIMallCardEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public virtual long UserId { get ; set ; }
        /// <summary>
        /// 会员卡id
        /// </summary>
        public virtual long CardId { get ; set ; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public virtual string CardNo { get ; set ; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public virtual string CardName { get ; set ; }
        /// <summary>
        /// 用户名
        /// </summary>
        public virtual string UserName { get ; set ; }
        /// <summary>
        /// 手机号
        /// </summary>
        public virtual string Mobile { get; set; }
    }

    /// <summary>
    /// MP项目基础模型
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseMPEntity: BaseDBModel
    {

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public virtual long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public virtual string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public virtual long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public virtual string Updator { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public virtual bool IsDel { get; set; }
    }
    #endregion

    #region 具体主键类型的数据模型类，可直接继承这些类

    /// <summary>
    /// long主键的基础模型
    /// </summary>
    public abstract class LBaseMPEntity : BaseMPEntity, IAutoIncr<long>
    {

        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        //[BsonIgnore]
        public long ID { get; set; }
        public override object GetId()
        {
            return ID;
        }
    }

    /// <summary>
    /// guid主键的基础模型
    /// </summary>
    public abstract class GBaseMPEntity : BaseMPEntity, IAutoIncr<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public override object GetId()
        {
            return ID;
        }
    }

    /// <summary>
    /// 包含用户信息的基类
    /// 主键为long
    /// </summary>
    public abstract class LAPIUserinfoEntity : APIUserinfoEntity, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public override object GetId()
        {
            return ID;
        }

    }

    /// <summary>
    /// 包含用户信息的基类
    /// 主键为guid
    /// </summary>
    public abstract class GAPIUserinfoEntity : APIUserinfoEntity, IAutoIncr<string>
    {

        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public override object GetId()
        {
            return ID;
        }

    }

    /// <summary>
    /// 包含会员卡信息的基类
    /// 主键为long
    /// </summary>
    public abstract class LAPIMallCardEntity : APIMallCardEntity, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public override object GetId()
        {
            return ID;
        }

    }

    /// <summary>
    /// 包含会员卡信息的基类
    /// 主键为guid
    /// </summary>
    public abstract class GAPIMallCardEntity : APIMallCardEntity, IAutoIncr<string>
    {

        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public override object GetId()
        {
            return ID;
        }

    }

    /// <summary>
    /// 包含会员卡以及用户信息的基类
    /// 主键为long
    /// </summary>
    public abstract class LAPIMallCardAndUserEntity : APIMallCardAndUserEntity, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public override object GetId()
        {
            return ID;
        }
    }

    /// <summary>
    /// 包含会员卡以及用户信息的基类
    /// 主键为guid
    /// </summary>
    public abstract class GAPIMallCardAndUserEntity : APIMallCardAndUserEntity, IAutoIncr<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        public override object GetId()
        {
            return ID;
        }
    }

    /// <summary>
    /// 只包含ID的基类id类型为long
    /// </summary>
    public abstract class LIDEntity : BaseDBModel, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public override object GetId()
        {
            return ID;
        }

    }

    /// <summary>
    /// 只包含ID的基类id类型为GUID
    /// </summary>
    public abstract class GIDEntity : BaseDBModel, IAutoIncr<string>
    {

        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public override object GetId()
        {
            return ID;
        }
    }
    #endregion
}
