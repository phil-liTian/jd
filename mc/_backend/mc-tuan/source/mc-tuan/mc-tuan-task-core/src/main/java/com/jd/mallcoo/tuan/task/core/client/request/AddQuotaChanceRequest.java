package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class AddQuotaChanceRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 营销活动ID
     */
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;

    /**
     * 业务订单号，用于判重，同一笔交易只能增加一次机会
     */
    @JsonProperty("BusinessOrderId")
    private String businessOrderId;

    /**
     * 业务类型，暂时只有IMS，JDFree
     */
    @JsonProperty("BusinessType")
    private int businessType;

    /**
     * 本次增加机会
     */
    @JsonProperty("Count")
    private int count;

    /**
     * 业务号，用于业务方区别触发条件(例如:IMS营销计划ID)
     */
    @JsonProperty("BusinessCode")
    private String businessCode;
}
