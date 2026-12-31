using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地用户附属信息
    /// </summary>
    public  class XTDAncillaryInfo:LIDEntity
    {
        #region 用户信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 会员卡编号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion
        #region  配置信息
        /// <summary>
        /// 配置ID
        /// </summary>
        public long SettingID { get; set; }
        /// <summary>
        /// 配置名称
        /// </summary>
        public string SettingTitle { get; set; }
        /// <summary>
        /// 标签ID
        /// </summary>
        public long? MemberTagID { get; set; }
        /// <summary>
        /// 标签name
        /// </summary>
        public string MemberTagName { get; set; }
        #endregion
        /// <summary>
        /// 子女姓名
        /// </summary>
        public string ChildName { get; set; }
        /// <summary>
        /// 子女性别
        /// </summary>
        public string ChildGender { get; set; }
        /// <summary>
        /// 子女年龄
        /// </summary>
        public string ChildAge { get; set; }
        /// <summary>
        /// 子女生日
        /// </summary>
        public string ChildBirthday { get; set; }
        /// <summary>
        /// 子女头像
        /// </summary>
        public string ChildHeadImg { get; set; }
        /// <summary>
        ///宠物昵称
        /// </summary>
        public string PetName { get; set; }
        /// <summary>
        /// 宠物性别
        /// </summary>
        public string PetGender { get; set; }
        /// <summary>
        ///宠物头像
        /// </summary>
        public string PetHeadImg { get; set; }
        /// <summary>
        /// 宠物生日
        /// </summary>
        public string PetBirthday { get; set; }
        /// <summary>
        /// 宠物品种
        /// </summary>
        public string PetBreed { get; set; }
        /// <summary>
        /// 宠物体重
        /// </summary>
        public string PetWeight { get; set; }
        /// <summary>
        /// 宠物是否绝育
        /// </summary>
        public string PetIsSterilization { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 备用字段4
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 备用字段5
        /// </summary>
        public string Remark5 { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;
        #region 日志
        /// <summary>
        /// 日志
        /// </summary>
        public List<OperateRecord> Log { get; set; }
        #endregion
    }
    /// <summary>
    /// 操作记录
    /// </summary>
    public class OperateRecord 
    {
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long   OperaterID { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string  OperaterName { get; set; }
        /// <summary>
        /// 备注信息
        /// </summary>
        public string Remarks { get; set; }
    }
}
