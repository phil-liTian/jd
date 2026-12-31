package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 第三方积分商城礼品同步请求
 * 支持初始全量推送和增量推送（只传有变动的上下架商品）
 */
public class HJSyncPointsMallGiftRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "礼品列表", name = "Gifts")
    @JsonProperty("Gifts")
    private List<HJPointsMallGiftItemModel> gifts;

    public List<HJPointsMallGiftItemModel> getGifts() {
        return gifts;
    }

    public void setGifts(List<HJPointsMallGiftItemModel> gifts) {
        this.gifts = gifts;
    }

    @Override
    public String validate() {
        if (gifts == null || gifts.isEmpty()) {
            return "礼品列表不能为空";
        }
        return null;
    }
}