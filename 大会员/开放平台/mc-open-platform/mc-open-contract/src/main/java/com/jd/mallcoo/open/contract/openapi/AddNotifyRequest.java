package com.jd.mallcoo.open.contract.openapi;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class AddNotifyRequest {

    /**
     * 项目id集合
     */
    private List<Long> mallIdList;

    /**
     * 订阅通知Code
     */
    @NotBlank(message = "不能为空")
    private String notifyCode;

    /**
     * JSON格式的业务回调数据
     */
    @NotBlank(message = "不能为空")
    private String bizData;

    /**
     * 源系统身份标识
     */
    @NotBlank(message = "源系统身份标识不能为空")
    private String sourceSystem;

    /**
     * 优先级，0-低 1-高。此字段标志着该笔通知是否走快速通道
     */
    private Integer priority;

    /**
     * 通知url，如果业务系统自己配置了通知url，则可以上送
     */
    private String url;

    private List<String> appIdList;

    public List<String> getAppIdList() {
        return appIdList;
    }

    public void setAppIdList(List<String> appIdList) {
        this.appIdList = appIdList;
    }

    public String getNotifyCode() {
        return this.notifyCode;
    }

    public void setNotifyCode(String notifyCode) {
        this.notifyCode = notifyCode;
    }

    public List<Long> getMallIdList() {
        return this.mallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        this.mallIdList = mallIdList;
    }

    public String getBizData() {
        return this.bizData;
    }

    public void setBizData(String bizData) {
        this.bizData = bizData;
    }

    public String getUrl() {
        return this.url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSourceSystem() {
        return this.sourceSystem;
    }

    public void setSourceSystem(String sourceSystem) {
        this.sourceSystem = sourceSystem;
    }

    public Integer getPriority() {
        return this.priority;
    }

    public void setPriority(Integer priority) {
        this.priority = priority;
    }
}
