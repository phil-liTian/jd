package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.FieldType;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 应用管理
 *
 * @author zhangzhiheng19
 */
@Document(collection = "App")
public class App {

    /**
     * 主键ID
     */
    @Id
    private String id;

    /**
     * 应用logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 项目ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 项目名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 集团ID
     */
    @Field("MallGroupID")
    private long mallGroupId;

    /**
     * 集团名称
     */
    @Field("MallGroupName")
    private String mallGroupName;

    /**
     * 组织类型  1集团  2项目  3内部
     */
    @Field("OrgType")
    private int orgType;

    /**
     * 组织类型  0内部 1魔方
     */
    @Field("Source")
    private int source;

    /**
     * 组织类型  1MD5 2SHA256
     */
    @Field("SignType")
    private int signType;

    /**
     * 外部APPID
     */
    @Field("OuterAppID")
    private String outerAppId;
    /**
     * 项目权限
     */
    @Field("MallIDList")
    private List<Long> mallIdList;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private long devId;

    /**
     * 应用名称
     */
    @Field("Name")
    private String name;

    /**
     * 应用简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 是否永久有效
     */
    @Field("IsPerpetual")
    private boolean isPerpetual;

    /**
     * 应用有效开始时间[IsPerpetual等于false时有效]
     */
    @Field("BeginTime")
    private LocalDateTime beginTime;

    /**
     * 应用有效结束时间[IsPerpetual等于false时有效]
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 是否是基础应用类型
     */
    @Field("IsBaseType")
    private boolean isBaseType;

    /**
     * 应用类型ID
     */
    @Field("AppTypeID")
    private long appTypeId;

    /**
     * 作用域集合
     */
    @Field("ScopeList")
    private List<String> scopeList;

    /**
     * 状态
     */
    @Field("State")
    private int state;

    /**
     * 创建人ID
     */
    @Field("CreateID")
    private long creatorId;

    /**
     * 创建人名称
     */
    @Field("CreateName")
    private String creator;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @Field("UpdateID")
    private long updatorId;

    /**
     * 最后修改人名称
     */
    @Field("UpdateName")
    private String updator;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public String getMallGroupName() {
        return mallGroupName;
    }

    public void setMallGroupName(String mallGroupName) {
        this.mallGroupName = mallGroupName;
    }

    public int getOrgType() {
        return orgType;
    }

    public void setOrgType(int orgType) {
        this.orgType = orgType;
    }

    public List<Long> getMallIdList() {
        return mallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        this.mallIdList = mallIdList;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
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

    public boolean getIsPerpetual() {
        return isPerpetual;
    }

    public void setIsPerpetual(boolean perpetual) {
        isPerpetual = perpetual;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public boolean getIsBaseType() {
        return isBaseType;
    }

    public void setIsBaseType(boolean baseType) {
        isBaseType = baseType;
    }

    public long getAppTypeId() {
        return appTypeId;
    }

    public void setAppTypeId(long appTypeId) {
        this.appTypeId = appTypeId;
    }

    public List<String> getScopeList() {
        return scopeList;
    }

    public void setScopeList(List<String> scopeList) {
        this.scopeList = scopeList;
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

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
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

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public int getSignType() {
        return signType;
    }

    public void setSignType(int signType) {
        this.signType = signType;
    }

    public String getOuterAppId() {
        return outerAppId;
    }

    public void setOuterAppId(String outerAppId) {
        this.outerAppId = outerAppId;
    }
}
