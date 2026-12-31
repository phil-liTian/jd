package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 11:29
 * @Desc 用户订单
 */
public class UserOrderListRequest extends BasePageRequest {
    /**
     * 手机号
     */
    private String mobile;

    /**
     * 礼品id
     */
    private List<Long> giftIds;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public List<Long> getGiftIds() {
        return giftIds;
    }

    public void setGiftIds(List<Long> giftIds) {
        this.giftIds = giftIds;
    }
}
