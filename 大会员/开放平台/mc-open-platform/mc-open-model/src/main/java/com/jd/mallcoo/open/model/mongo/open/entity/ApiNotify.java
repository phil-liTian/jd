package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 通知业务配置
 *
 * @author zhangzhiheng19
 */
@Document(collection = "ApiNotify")
public class ApiNotify extends EntityBase {

    /**
     * 业务ID
     */
    @Field("BizID")
    private Integer bizId;

    /**
     * 业务
     */
    @Field("BizName")
    private String bizName;

    /**
     * 使用属性 1：标准；2：定制
     */
    @Field("UseType")
    private Integer useType;

    /**
     * 通知Code
     */
    @Field("Code")
    private String code;

    /**
     * 通知名称
     */
    @Field("Name")
    private String name;

    /**
     * 版本
     */
    @Field("Version")
    private String version;

    /**
     * 通知场景
     */
    @Field("Desc")
    private String desc;

    /**
     * 文档id
     */
    @Field("DocId")
    private Long docId;

    /**
     * 消息体解密后示例
     */
    @Field("DecryptDesc")
    private String decryptDesc;

    /**
     * 首次上线时间
     */
    @Field("FirstOnlineTime")
    private LocalDateTime firstOnlineTime;

    /**
     * 是否在列表页展示。热更新关联记录不在列表页展示
     * true：隐藏 false：显示
     */
    @Field("HideFlag")
    private Boolean hideFlag;

    /**
     * 热更新时原数据禁止编辑以及再次点击热更新
     */
    @Field("LimitEditFlag")
    private Boolean limitEditFlag;

    /**
     * 从哪条记录热更新来的
     */
    @Field("RefNotifyId")
    private Long refNotifyId;

    /**
     * 通知接口来源0内部  1魔方
     */
    @Field("Source")
    private  Integer source;

    public Integer getSource() {
        return source;
    }

    public void setSource(Integer source) {
        this.source = source;
    }

    public Integer getBizId() {
        return this.bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public String getBizName() {
        return this.bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }

    public Integer getUseType() {
        return this.useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getCode() {
        return this.code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getVersion() {
        return this.version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getDesc() {
        return this.desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Long getDocId() {
        return this.docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public String getDecryptDesc() {
        return this.decryptDesc;
    }

    public void setDecryptDesc(String decryptDesc) {
        this.decryptDesc = decryptDesc;
    }

    public LocalDateTime getFirstOnlineTime() {
        return this.firstOnlineTime;
    }

    public void setFirstOnlineTime(LocalDateTime firstOnlineTime) {
        this.firstOnlineTime = firstOnlineTime;
    }

    public Boolean getHideFlag() {
        return this.hideFlag;
    }

    public void setHideFlag(Boolean hideFlag) {
        this.hideFlag = hideFlag;
    }

    public Boolean getLimitEditFlag() {
        return this.limitEditFlag;
    }

    public void setLimitEditFlag(Boolean limitEditFlag) {
        this.limitEditFlag = limitEditFlag;
    }

    public Long getRefNotifyId() {
        return this.refNotifyId;
    }

    public void setRefNotifyId(Long refNotifyId) {
        this.refNotifyId = refNotifyId;
    }
}
