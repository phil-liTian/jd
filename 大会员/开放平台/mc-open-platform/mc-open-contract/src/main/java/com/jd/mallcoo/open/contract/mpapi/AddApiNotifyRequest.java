package com.jd.mallcoo.open.contract.mpapi;

import com.jd.mallcoo.open.contract.mpapi.pojo.NotifyParam;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class AddApiNotifyRequest {

    /**
     * 业务ID
     */
    @NotNull(message = "业务类别不能为空")
    private Integer bizId;

    /**
     * 业务
     */
    @NotNull(message = "业务类别不能为空")
    private String bizName;

    /**
     * 使用属性 1：标准；2：定制
     */
    @NotNull(message = "使用属性不能为空")
    private Integer useType;

    /**
     * 通知code
     */
    @NotBlank(message = "不能为空")
    private String code;

    /**
     * 通知名称
     */
    @NotBlank(message = "通知名称不能为空")
    private String name;

    /**
     * 版本
     */
    @NotBlank(message = "版本不能为空")
    private String version;

    /**
     * 通知场景
     */
    @NotBlank(message = "通知场景不能为空")
    private String desc;

    /**
     * 消息体解密后示例
     */
    @NotBlank(message = "消息体解密后示例不能为空")
    private String decryptDesc;

    /**
     * 通知参数
     */
    private List<NotifyParam> notifyParamList;

    /**
     * 是否是热更新
     */
    private boolean hotEditFlag;

    /**
     * 热更新关联记录
     */
    private Long refNotifyId;

    /**
     * 0内部 1外部
     */
    private  Integer source;

    public boolean isHotEditFlag() {
        return hotEditFlag;
    }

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

    public Long getRefNotifyId() {
        return this.refNotifyId;
    }

    public void setRefNotifyId(Long refNotifyId) {
        this.refNotifyId = refNotifyId;
    }
}
