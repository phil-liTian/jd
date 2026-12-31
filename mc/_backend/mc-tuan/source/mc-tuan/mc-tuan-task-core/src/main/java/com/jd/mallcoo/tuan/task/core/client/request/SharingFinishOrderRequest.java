package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.apache.commons.lang3.StringUtils;

@Data
public class SharingFinishOrderRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 店铺ID
     */
    @JsonProperty("ShopId")
    private long shopId;

    /**
     * 平台子商户ID，和店铺ID二选一，优先使用ShopId
     */
    @JsonProperty("MchId")
    private long mchId;

    /**
     * 完结分账单号，业务完结分账单号，注意唯一
     */
    @JsonProperty("SharingOrderNo")
    private String sharingOrderNo;

    /**
     * 业务订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 完结描述
     */
    @JsonProperty("Description")
    private String description;

    /**
     * 应用类型（交易中心）
     */
    @JsonProperty("PayTarget")
    private int payTarget;

    public String getSearchKey() {
        return orderNo;
    }

    /**
     * 验证方法
     */
    public boolean validate() {
        if (mallId <= 0) {
            return false;
        }

        if (shopId <= 0 && mchId <= 0) {
            return false;
        }

        if (StringUtils.isEmpty(sharingOrderNo)) {
            return false;
        }

        if (StringUtils.isEmpty(orderNo)) {
            return false;
        }

        return true;
    }
}
