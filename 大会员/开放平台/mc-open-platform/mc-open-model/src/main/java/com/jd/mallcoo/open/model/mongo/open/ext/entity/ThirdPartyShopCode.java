package com.jd.mallcoo.open.model.mongo.open.ext.entity;

import com.jd.mallcoo.open.model.mongo.open.entity.EntityBase;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "ThirdPartyShopCode")
public class ThirdPartyShopCode extends EntityBase {

    @Field("MallID")
    private Long mallId;

    @Field("IsInline")
    private Boolean isInline;

    @Field("DevID")
    private Long devId;

    @Field("TPSTID")
    private String tpstId;

    @Field("ShopID")
    private Long shopId;

    @Field("ThirdPartyCode")
    private String thirdPartyCode;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Boolean getIsInline() {
        return isInline;
    }

    public void setIsInline(Boolean inline) {
        isInline = inline;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getTpstId() {
        return tpstId;
    }

    public void setTpstId(String tpstId) {
        this.tpstId = tpstId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getThirdPartyCode() {
        return thirdPartyCode;
    }

    public void setThirdPartyCode(String thirdPartyCode) {
        this.thirdPartyCode = thirdPartyCode;
    }
}
