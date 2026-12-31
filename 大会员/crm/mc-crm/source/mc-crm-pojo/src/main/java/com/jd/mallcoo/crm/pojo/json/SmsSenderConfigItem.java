package com.jd.mallcoo.crm.pojo.json;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-22
 */
public class SmsSenderConfigItem {
    private String appId;

    private String publicKey;

    private String privateKey;

    private String apiUrl;

    private String desc;

    public SmsSenderConfigItem() {
    }

    public SmsSenderConfigItem(String appId, String publicKey, String privateKey, String apiUrl, String desc) {
        this.appId = appId;
        this.publicKey = publicKey;
        this.privateKey = privateKey;
        this.apiUrl = apiUrl;
        this.desc = desc;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
