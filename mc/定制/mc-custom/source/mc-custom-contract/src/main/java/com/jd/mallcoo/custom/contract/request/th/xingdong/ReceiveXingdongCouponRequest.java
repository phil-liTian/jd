package com.jd.mallcoo.custom.contract.request.th.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 领取型动计划的券
 *
 */
public class ReceiveXingdongCouponRequest extends BaseMallIDRequest {
    /**
     * 权益ID
     */
    @JsonProperty("RightsId")
    @ApiModelProperty(value = "权益ID",name = "RightsId")
    private  long rightsId;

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

    public long getRightsId() {
        return rightsId;
    }

    public void setRightsId(long rightsId) {
        this.rightsId = rightsId;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }
}
