package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 券冻结/解冻 入参
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class FreezeAndThawParam {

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
     * 事务ID【必填】(发券时传入的事务ID[即:三级渠道ID],一旦传入则代表当前事物下的券通通冻结或解冻,请谨慎操作)
     */
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 是否冻结【必填】(true:冻结 false:解冻[恢复正常])
     */
    @JsonProperty("IsFreeze")
    private Boolean isFreeze;

    /**
     * 是否必须全部成功(如果此字段等于true,有一张不能冻结,则全部不会冻结)【必填】
     */
    @JsonProperty("IsAllSuccess")
    private Boolean isAllSuccess;
}
