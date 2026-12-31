package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class AddUserBuyChanceRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 营销活动ID
     */
    @Schema(description = "营销活动ID")
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    @JsonProperty("UserId")
    private long userId;

    /**
     * 业务订单号，用于判重，同一笔交易只能增加一次机会
     */
    @Schema(description = "业务订单号，用于判重，同一笔交易只能增加一次机会")
    @JsonProperty("BusinessOrderId")
    private String businessOrderId;

    /**
     * 业务类型，暂时只有IMS，JDFree
     */
    @Schema(description = "业务类型，暂时只有IMS，JDFree")
    @JsonProperty("BusinessType")
    private Integer businessType;

    /**
     * 本次增加机会
     */
    @Schema(description = "本次增加机会")
    @JsonProperty("Count")
    private int count;

    /**
     * 业务号，用于业务方区别触发条件(例如:IMS营销计划ID)
     */
    @Schema(description = "业务号，用于业务方区别触发条件(例如:IMS营销计划ID)")
    @JsonProperty("BusinessCode")
    private String businessCode;
}
