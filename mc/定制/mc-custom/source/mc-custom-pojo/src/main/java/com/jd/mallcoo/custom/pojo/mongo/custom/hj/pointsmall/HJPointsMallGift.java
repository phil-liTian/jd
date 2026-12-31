package com.jd.mallcoo.custom.pojo.mongo.custom.hj.pointsmall;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 积分商城礼品信息
 * 接收第三方积分商城推送的礼品数据，只存储当前最新状态
 */
@Document(collection = "HJPointsMallGift")
public class HJPointsMallGift extends BaseMallIdEntity {

    /**
     * 第三方商品ID
     */
    @Field(value = "GiftId")
    private String giftId;

    /**
     * 商品名称
     */
    @Field(value = "GiftName")
    private String giftName;

    /**
     * 商品图片
     */
    @Field(value = "GiftImage")
    private String giftImage;

    /**
     * 商品详情地址
     */
    @Field(value = "DetailUrl")
    private String detailUrl;


    /**
     * 不同会员等级对应的积分价格列表
     */
    @Field(value = "GradePrices")
    private List<GiftGradePriceModel> gradePrices;

    /**
     * 商品分类 1:实物 2:自提 3:虚拟充值
     * 默认 1
     */
    @Field(value = "GiftCategory")
    private Integer giftCategory;

    /**
     * 上下架状态 1:上架 0:下架
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 最后同步时间
     */
    @Field(value = "LastSyncTime")
    private LocalDateTime lastSyncTime;

    public String getDetailUrl() {
        return detailUrl;
    }

    public void setDetailUrl(String detailUrl) {
        this.detailUrl = detailUrl;
    }

    public String getGiftId() {
        return giftId;
    }

    public void setGiftId(String giftId) {
        this.giftId = giftId;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public String getGiftImage() {
        return giftImage;
    }

    public void setGiftImage(String giftImage) {
        this.giftImage = giftImage;
    }

    public List<GiftGradePriceModel> getGradePrices() {
        return gradePrices;
    }

    public void setGradePrices(List<GiftGradePriceModel> gradePrices) {
        this.gradePrices = gradePrices;
    }

    public Integer getGiftCategory() {
        return giftCategory;
    }

    public void setGiftCategory(Integer giftCategory) {
        this.giftCategory = giftCategory;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getLastSyncTime() {
        return lastSyncTime;
    }

    public void setLastSyncTime(LocalDateTime lastSyncTime) {
        this.lastSyncTime = lastSyncTime;
    }
}