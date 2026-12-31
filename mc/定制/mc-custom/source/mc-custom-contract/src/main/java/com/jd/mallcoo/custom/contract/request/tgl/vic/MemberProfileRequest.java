package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/11/5 17:21
 * @Desc 会员画像
 */
public class MemberProfileRequest extends BaseMallIDRequest {
    /**
     * 会员卡号
     */
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
