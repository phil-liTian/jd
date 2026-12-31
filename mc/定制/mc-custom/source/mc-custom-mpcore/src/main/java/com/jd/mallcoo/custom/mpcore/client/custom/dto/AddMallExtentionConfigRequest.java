package com.jd.mallcoo.custom.mpcore.client.custom.dto;

public class AddMallExtentionConfigRequest {
    /**
     * 商场ID
     */
    private Long mallID ;

    /**
     * 描述
     */
    private String description ;

    /**
     * 名称 - Key
     */
    private String configKey ;

    /**
     * 值 - Value
     */
    private String configValue ;

    /**
     * 操作人ID
     */
    private Long opetorID ;

    /**
     * 操作人
     */
    private String opertor ;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getConfigKey() {
        return configKey;
    }

    public void setConfigKey(String configKey) {
        this.configKey = configKey;
    }

    public String getConfigValue() {
        return configValue;
    }

    public void setConfigValue(String configValue) {
        this.configValue = configValue;
    }

    public Long getOpetorID() {
        return opetorID;
    }

    public void setOpetorID(Long opetorID) {
        this.opetorID = opetorID;
    }

    public String getOpertor() {
        return opertor;
    }

    public void setOpertor(String opertor) {
        this.opertor = opertor;
    }
}
