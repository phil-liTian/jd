package com.jd.mallcoo.custom.core.client.liteapp.dto;

public class DecryptWeChatDataRequest {
    /**
     * MallId
     */
    private Long MallId;


    /**
     * AppId
     */
    private String AppId;

    /**
     * 包括敏感数据在内的完整用户信息的加密数据
     */
    private String EncryptedData;


    /**
     * 加密算法的初始向量
     */
    private String Iv;


    /**
     * 用户的code
     */
    private String Code;

    public Long getMallId() {
        return MallId;
    }

    public void setMallId(Long mallId) {
        MallId = mallId;
    }

    public String getAppId() {
        return AppId;
    }

    public void setAppId(String appId) {
        AppId = appId;
    }

    public String getEncryptedData() {
        return EncryptedData;
    }

    public void setEncryptedData(String encryptedData) {
        EncryptedData = encryptedData;
    }

    public String getIv() {
        return Iv;
    }

    public void setIv(String iv) {
        Iv = iv;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
    }
}
