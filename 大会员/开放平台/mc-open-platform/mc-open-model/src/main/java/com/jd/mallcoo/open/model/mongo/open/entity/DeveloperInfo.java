package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
@Document(collection = "DeveloperInfo")
public class DeveloperInfo {

    /**
     * 主键
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 第三方名称
     */
    @Field("Name")
    private String name;

    /**
     * 第三方简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 第三方开发者logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 对接人手机号码
     */
    @Field("PhoneNumber")
    private String phoneNumber;

    /**
     * 对接人真实姓名
     */
    @Field("RealName")
    private String realName;

    /**
     * 邮箱
     */
    @Field("Email")
    private String email;

    /**
     * 状态
     */
    @Field("State")
    private int state;

    /**
     * 是否启用敏感信息检查
     */
    @Field("IsCheckSensitiveInfo")
    private boolean isCheckSensitiveInfo;

    /**
     * 禁止输出手机号码
     */
    @Field("DisableOutputMobile")
    private boolean disableOutputMobile;

    /**
     * 禁止输出地址
     */
    @Field("DisableOutputAddress")
    private boolean disableOutputAddress;

    /**
     * 禁止输出邮箱
     */
    @Field("DisableOutputEmail")
    private boolean disableOutputEmail;

    /**
     * 禁止输出微信号
     */
    @Field("DisableOutputWXID")
    private boolean disableOutputWXID;

    /**
     * 禁止输出QQ号码
     */
    @Field("DisableOutputQQ")
    private boolean disableOutputQQ;

    /**
     * 禁止输出车牌号码
     */
    @Field("DisableOutputPlateNumber")
    private boolean disableOutputPlateNumber;

    /**
     * 记录创建者id
     */
    @Field("CreateID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("CreateName")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdateID")
    private Long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("UpdateName")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPhoneNumber() {
        return phoneNumber;
    }

    public void setPhoneNumber(String phoneNumber) {
        this.phoneNumber = phoneNumber;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public boolean getIsCheckSensitiveInfo() {
        return isCheckSensitiveInfo;
    }

    public void setIsCheckSensitiveInfo(boolean checkSensitiveInfo) {
        this.isCheckSensitiveInfo = checkSensitiveInfo;
    }

    public boolean getDisableOutputMobile() {
        return disableOutputMobile;
    }

    public void setDisableOutputMobile(boolean disableOutputMobile) {
        this.disableOutputMobile = disableOutputMobile;
    }

    public boolean getDisableOutputAddress() {
        return disableOutputAddress;
    }

    public void setDisableOutputAddress(boolean disableOutputAddress) {
        this.disableOutputAddress = disableOutputAddress;
    }

    public boolean getDisableOutputEmail() {
        return disableOutputEmail;
    }

    public void setDisableOutputEmail(boolean disableOutputEmail) {
        this.disableOutputEmail = disableOutputEmail;
    }

    public boolean getDisableOutputWXID() {
        return disableOutputWXID;
    }

    public void setDisableOutputWXID(boolean disableOutputWXID) {
        this.disableOutputWXID = disableOutputWXID;
    }

    public boolean getDisableOutputQQ() {
        return disableOutputQQ;
    }

    public void setDisableOutputQQ(boolean disableOutputQQ) {
        this.disableOutputQQ = disableOutputQQ;
    }

    public boolean getDisableOutputPlateNumber() {
        return disableOutputPlateNumber;
    }

    public void setDisableOutputPlateNumber(boolean disableOutputPlateNumber) {
        this.disableOutputPlateNumber = disableOutputPlateNumber;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
