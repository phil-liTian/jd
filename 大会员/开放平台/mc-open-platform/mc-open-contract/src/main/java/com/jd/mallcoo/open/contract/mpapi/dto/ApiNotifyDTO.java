package com.jd.mallcoo.open.contract.mpapi.dto;

import com.jd.mallcoo.open.contract.mpapi.pojo.NotifyParam;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class ApiNotifyDTO {

    /**
     * 主键id
     */
    private long id;

    /**
     * 业务ID
     */
    private Integer bizId;

    /**
     * 业务
     */
    private String bizName;

    /**
     * 使用属性 1：标准；2：定制
     */
    private Integer useType;

    /**
     * 通知Code
     */
    private String code;

    /**
     * 通知名称
     */
    private String name;

    /**
     * 版本
     */
    private String version;

    /**
     * 通知场景
     */
    private String desc;

    /**
     * 消息体解密后示例
     */
    private String decryptDesc;

    /**
     * 通知参数
     */
    private List<NotifyParam> notifyParamList;

    /**
     * 文档id
     */
    private Long docId;

    /**
     * 数据状态
     */
    private int status;

    /**
     * 0 内部，1魔方
     */
    private  int source;

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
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

    public String getDecryptDesc() {
        return this.decryptDesc;
    }

    public void setDecryptDesc(String decryptDesc) {
        this.decryptDesc = decryptDesc;
    }

    public List<NotifyParam> getNotifyParamList() {
        return this.notifyParamList;
    }

    public void setNotifyParamList(List<NotifyParam> notifyParamList) {
        this.notifyParamList = notifyParamList;
    }

    public Long getDocId() {
        return this.docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public int getStatus() {
        return this.status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getCode() {
        return this.code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
