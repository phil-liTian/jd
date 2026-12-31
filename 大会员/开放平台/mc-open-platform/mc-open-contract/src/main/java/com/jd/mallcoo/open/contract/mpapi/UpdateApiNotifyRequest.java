package com.jd.mallcoo.open.contract.mpapi;

import com.jd.mallcoo.open.contract.mpapi.pojo.NotifyParam;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class UpdateApiNotifyRequest {

    /**
     * 主键id
     */
    @NotNull(message = "id不能为空")
    private Long id;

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
     * 通知名称
     */
    private String name;

    /**
     * 通知Code
     */
    private String code;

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
     * 是否是热更新
     */
    private boolean hotEditFlag;

    private  int source;

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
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

    public String getCode() {
        return this.code;
    }

    public void setCode(String code) {
        this.code = code;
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

    public boolean getHotEditFlag() {
        return this.hotEditFlag;
    }

    public void setHotEditFlag(boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }
}
