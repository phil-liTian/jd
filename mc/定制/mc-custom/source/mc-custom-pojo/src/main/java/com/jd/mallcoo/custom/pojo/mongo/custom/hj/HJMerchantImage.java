package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 荟聚集团商户图片记录
 * 存储运营后台为各商户上传的图片信息
 */
@Document(collection = "HJMerchantImage")
public class HJMerchantImage extends BaseMallIdEntity {

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 图片地址
     */
    @Field("ImageUrl")
    private String imageUrl;

    /**
     * 状态：1=正常, 0=冻结, -1=删除
     */
    @Field("Status")
    private Integer status;

    /**
     * 备注（可选）
     */
    @Field("Remark")
    private String remark;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}