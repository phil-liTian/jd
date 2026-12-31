package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 券作废(领取撤销)入参
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelSendParam {

    /**
     * 用户ID【三选一】
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 猫酷会员卡号【三选一】
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 用户手机号码【三选一】
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 事务ID【必填】
     */
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 是否必须全部成功(如果此字段等于true,则有一张券撤销失败则全部券都将撤销失败)【必填】
     * 默认是:true
     */
    @JsonProperty("IsAllSuccess")
    private Boolean isAllSuccess = true;
}
