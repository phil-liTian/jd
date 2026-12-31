package com.jd.mallcoo.open.api.web.model.groupon.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 增加团购机会参数
 */
@Data
public class AddTuanChanceParam {
    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 第三方会员ID(猫酷的外部编号)
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityID")
    private Long activityID;

    /**
     * 业务订单ID
     */
    @JsonProperty("BusinessOrderID")
    private String businessOrderID;

    /**
     * 本次增加机会
     */
    @JsonProperty("Count")
    private Integer count;
}
