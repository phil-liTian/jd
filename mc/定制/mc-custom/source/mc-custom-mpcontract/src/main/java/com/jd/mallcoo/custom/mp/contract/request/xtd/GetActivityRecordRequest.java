package com.jd.mallcoo.custom.mp.contract.request.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class GetActivityRecordRequest extends BasePageRequest {

    private String activityId;

    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 手机号
     */
    private String mobile;


    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
