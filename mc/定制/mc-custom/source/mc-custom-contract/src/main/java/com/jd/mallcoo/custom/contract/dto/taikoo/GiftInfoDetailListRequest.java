package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/3/21 17:09
 * @Desc TODO
 */
public class GiftInfoDetailListRequest extends BaseMallIDRequest {
    /**
     * 礼品id集合
     */
    private List<Long> giftIds;

    public List<Long> getGiftIds() {
        return giftIds;
    }

    public void setGiftIds(List<Long> giftIds) {
        this.giftIds = giftIds;
    }
}
