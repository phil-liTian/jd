using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 收集字段
    /// </summary>
    public enum InfoField
    {
        /// <summary>
        /// 子女姓名
        /// </summary>
        [Description("子女姓名")]
        ChildName,
        /// <summary>
        /// 子女姓名
        /// </summary>
        [Description("子女性别")]
        ChildGender,
        /// <summary>
        /// 子女生日
        /// </summary>
        [Description("子女生日")]
        ChildBirthday,
        /// <summary>
        /// 子女年龄
        /// </summary>
        [Description("子女年龄")]
        ChildAge,
        /// <summary>
        /// 子女头像
        /// </summary>
        [Description("子女头像")]
        ChildHeadImg,
        /// <summary>
        /// 宠物昵称
        /// </summary>
        [Description("宠物昵称")]
        PetName,
        /// <summary>
        /// 宠物性别
        /// </summary>
        [Description("宠物性别")]
        PetGender,
        /// <summary>
        /// 宠物头像
        /// </summary>
        [Description("宠物头像")]
        PetHeadImg,
        /// <summary>
        /// 宠物生日
        /// </summary>
        [Description("宠物生日")]
        PetBirthday,
        /// <summary>
        /// 宠物品种
        /// </summary>
        [Description("宠物品种")]
        PetBreed,
        /// <summary>
        /// 宠物体重
        /// </summary>
        [Description("宠物体重")]
        PetWeight,
        /// <summary>
        /// 宠物是否绝育
        /// </summary>
        [Description("宠物是否绝育")]
        PetIsSterilization,
        /// <summary>
        /// 备用字段1
        /// </summary>
        [Description("备用字段1")]
        Remark1,
        /// <summary>
        /// 备用字段2
        /// </summary>
        [Description("备用字段2")]
        Remark2,
        /// <summary>
        /// 备用字段3
        /// </summary>
        [Description("备用字段3")]
        Remark3,
        /// <summary>
        /// 备用字段4
        /// </summary>
        [Description("备用字段4")]
        Remark4,
    }
}
