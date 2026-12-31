package com.jd.mallcoo.custom.contract.request.th.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import jodd.util.StringUtil;

import java.util.Base64;

/**
 * @author liuxiaoqing45
 * @date 2025-08-26
 */
public class ReceiveCouponRequest extends BaseMallIDRequest {
    /**
     * 活动投放id
     */
    @JsonProperty("ActivityPutId")
    @ApiModelProperty(value = "活动投放id",name = "ActivityPutId")
    private  long activityPutId;

    /**
     *
     */
    @JsonProperty("OpenId")
    @ApiModelProperty(value = "openid",name = "OpenId")
    private String openId;


    /**
     * miniOpenid
     */
    @JsonProperty("MiniOpenId")
    @ApiModelProperty(value = "miniOpenId",name = "MiniOpenId")
    private String miniOpenId;

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }

    public String getOpenId() {
        if(StringUtil.isEmpty(this.openId)){
            throw new BizException(0,"参数异常");
        }
        try {
           return new String(Base64.getDecoder().decode(this.openId));
        } catch (Exception e) {
            throw new BizException(0,"非法的openid");
        }
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public long getActivityPutId() {
        return activityPutId;
    }

    public void setActivityPutId(long activityPutId) {
        this.activityPutId = activityPutId;
    }
}
