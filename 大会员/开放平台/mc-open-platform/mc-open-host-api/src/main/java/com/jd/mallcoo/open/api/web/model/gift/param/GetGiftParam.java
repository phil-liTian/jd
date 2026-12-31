package com.jd.mallcoo.open.api.web.model.gift.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取礼品详情参数
 */
@Data
public class GetGiftParam {
    /**
     * 礼品ID
     */
    @JsonProperty("GiftID")
    private Long giftID;
}
