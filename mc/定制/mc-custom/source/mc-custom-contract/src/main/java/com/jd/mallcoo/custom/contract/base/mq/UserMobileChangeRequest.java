package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;

public class UserMobileChangeRequest implements ICustomValidate {
    /// <summary>
    /// 项目ID
    /// </summary>
    public Long ProjectType ;
    /// <summary>
    /// 集团ID
    /// </summary>
    public Long GroupID ;
    /// <summary>
    /// 商场ID
    /// </summary>
    public Long MallID ;
    /// <summary>
    /// 用户ID
    /// </summary>
    public Long UserID ;
    /// <summary>
    ///修改之前手机号
    /// </summary>
    public String OldMobile ;
    /// <summary>
    /// 修改之后手机号
    /// </summary>
    public String NewMobile ;
    /// <summary>
    /// 创建时间
    /// </summary>
    public String CreateTime ;
    /// <summary>
    ///修改人ID
    /// </summary>
    public Long UpdatorID ;
    /// <summary>
    ///修改人
    /// </summary>
    public String Updator ;
    /// <summary>
    /// 备注
    /// </summary>
    public String Remark ;

    public Long getProjectType() {
        return ProjectType;
    }

    public void setProjectType(Long projectType) {
        ProjectType = projectType;
    }

    public Long getGroupID() {
        return GroupID;
    }

    public void setGroupID(Long groupID) {
        GroupID = groupID;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Long getUserID() {
        return UserID;
    }

    public void setUserID(Long userID) {
        UserID = userID;
    }

    public String getOldMobile() {
        return OldMobile;
    }

    public void setOldMobile(String oldMobile) {
        OldMobile = oldMobile;
    }

    public String getNewMobile() {
        return NewMobile;
    }

    public void setNewMobile(String newMobile) {
        NewMobile = newMobile;
    }

    public String getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(String createTime) {
        CreateTime = createTime;
    }

    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }

    @Override
    public String validate() {
        return null;
    }
}
