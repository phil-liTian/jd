package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 积分商城礼品项模型
 * 单个商品的推送信息
 */
public class HJPointsMallGiftItemRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "第三方商品ID", name = "GiftId")
    @JsonProperty("GiftId")
    private String giftId;

    @ApiModelProperty(value = "商品名称", name = "GiftName")
    @JsonProperty("GiftName")
    private String giftName;

    @ApiModelProperty(value = "商品图片", name = "GiftImage")
    @JsonProperty("GiftImage")
    private String giftImage;

    @ApiModelProperty(value = "商品详情地址", name = "DetailUrl")
    @JsonProperty("DetailUrl")
    private String detailUrl;

    @ApiModelProperty(value = "不同会员等级对应的积分价格列表", name = "GradePrices")
    @JsonProperty("GradePrices")
    private List<GiftGradePriceItemModel> gradePrices;

    @ApiModelProperty(value = "商品分类 1:实物 2:自提 3:虚拟充值", name = "GiftCategory")
    @JsonProperty("GiftCategory")
    private Integer giftCategory = 1;

    @ApiModelProperty(value = "上下架状态 1:上架 0:下架", name = "Status")
    @JsonProperty("Status")
    private Integer status;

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

    public List<GiftGradePriceItemModel> getGradePrices() {
        return gradePrices;
    }

    public void setGradePrices(List<GiftGradePriceItemModel> gradePrices) {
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

    public String getDetailUrl() {
        return detailUrl;
    }

    public void setDetailUrl(String detailUrl) {
        this.detailUrl = detailUrl;
    }
}