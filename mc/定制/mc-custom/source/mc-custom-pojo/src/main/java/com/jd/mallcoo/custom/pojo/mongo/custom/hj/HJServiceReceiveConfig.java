package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 物品领取 全局配置
 * 礼品包装 全局配置
 */
@Document(collection = "HJServiceReceiveConfig")
public class HJServiceReceiveConfig extends BaseMallIdEntity {

    /**
     * 配置类型 ServiceTypeEnum
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 协议
     */
    @Field(value = "Agreement")
    private String agreement;

    /**
     * 广告图片
     */
    @Field(value = "photo")
    private String photo;

    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;

    /**
     * 打开 链接
     */
    @Field(value = "SysID")
    private String sysID;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }
}
