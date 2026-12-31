#if Mc_ClientUser_Entity
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.MemberServiceDesk
{
    /// <summary>
    /// 会员客服台配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberServiceDeskConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        #region 用户信息栏管理
        /// <summary>
        /// 可见用户资料管理（选中字段才会展示在会员客服台的用户信息栏）
        /// </summary>
        public List<MallCardFieldsSetting> VisibleFieldsList { get; set; }

        /// <summary>
        /// 脱敏可见用户资料管理（同时选中为可见与脱敏可见的，统一按脱敏可见处理）
        /// </summary>
        public List<MallCardFieldsSetting> SensitiveFieldsList { get; set; }

        /// <summary>
        /// 支持查看用户标签
        /// </summary>
        public bool CanViewUserTag { get; set; }

        /// <summary>
        /// 支持查看用户BI标签
        /// </summary>
        public bool CanViewBITag { get; set; }

        /// <summary>
        /// BI侧项目ID
        /// </summary>
        public string BIMallID { get; set; }

        /// <summary>
        /// 选中的BI标签组
        /// </summary>
        public List<string> SelectBITagList { get; set; }

        #endregion

        #region 会员卡信息栏管理

        /// <summary>
        /// 支持查看用户消费积分记录
        /// </summary>
        public bool CanViewConsume { get; set; }

        #endregion

        #region 操作台管理

        /// <summary>
        /// 客服台可操作
        /// </summary>
        public List<MSDCanOperateAction> OperateList { get; set; }

        /// <summary>
        /// 客服台可跳转业务操作
        /// </summary>
        public List<MSDCanJumpAction> JumpList { get; set; }

        /// <summary>
        /// 客服台自定义跳转业务操作
        /// </summary>
        public List<CustomJumpConfig> CustomJumpList { get; set; }

        #endregion

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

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
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }


        public MemberServiceDeskConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;

            OperateList = new List<MSDCanOperateAction>();
            JumpList = new List<MSDCanJumpAction>();
            CustomJumpList = new List<CustomJumpConfig>();
        }
    }

    /// <summary>
    /// 会员客服台配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomJumpConfig 
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 后台地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 后台地址带入参数
        /// </summary>
        public List<string> FieldList { get; set; }
    }
}
