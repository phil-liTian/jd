package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 获取企微配置模型
 * 对应 C# GetBusinessConfigModel
 */
public class GetBusinessConfigModel {
    
    /**
     * 企微用户列表
     */
    @JsonProperty("corpUserList")
    private List<MyCorpUser> corpUserList;
    
    /**
     * 商场ID
     */
    @JsonProperty("mallId")
    private Integer mallId;
    
    /**
     * 名称
     */
    @JsonProperty("name")
    private String name;
    
    /**
     * 企微二维码
     */
    @JsonProperty("weiXinQrCode")
    private String weiXinQrCode;

    public List<MyCorpUser> getCorpUserList() {
        return corpUserList;
    }

    public void setCorpUserList(List<MyCorpUser> corpUserList) {
        this.corpUserList = corpUserList;
    }

    public Integer getMallId() {
        return mallId;
    }

    public void setMallId(Integer mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getWeiXinQrCode() {
        return weiXinQrCode;
    }

    public void setWeiXinQrCode(String weiXinQrCode) {
        this.weiXinQrCode = weiXinQrCode;
    }
}