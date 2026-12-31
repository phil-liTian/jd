package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 用户信息实体-[多券领取接口]
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetCouponUserInfo {

    /**
     * 事务ID【非必传】
     */
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID【必填】【不可重复】
     */
    @JsonProperty("TraceID")
    private String traceID;

    /**
     * 投放ID【必填】
     */
    @JsonProperty("Picmid")
    private String picmid;

    /**
     * 用户ID【三选一】
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 用户姓名【选填】
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 昵称【选填】
     */
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 猫酷会员卡号【三选一】
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 手机号码【三选一】
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 国际电话区号【选填】
     */
    @JsonProperty("InternationalMobileCode")
    private String internationalMobileCode;
}
