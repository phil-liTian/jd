package com.jd.mallcoo.open.api.web.model.clientuser;

import lombok.Data;

/**
 * 检查消费积分或满赠响应
 */
@Data
public class ConsBonusFullGiftResponse {
    private Boolean isConsBonus;
    private Boolean isFullGift;
    private ConsumeBonus consumeBonus;
}
