package com.jd.mallcoo.custom.contract.request.hj;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * 查询用户可兑换礼品请求
 * 根据用户积分和卡级筛选可兑换的礼品
 */
public class HJQueryRedeemableGiftRequest extends BaseMallIDRequest {

    private long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    @Override
    public String validate() {
        if (getMallID() <= 0) {
            return "MallID不能为空";
        }
        if (getUserId() == null || getUserId() <= 0) {
            return "UserID不能为空";
        }
        return null;
    }
}