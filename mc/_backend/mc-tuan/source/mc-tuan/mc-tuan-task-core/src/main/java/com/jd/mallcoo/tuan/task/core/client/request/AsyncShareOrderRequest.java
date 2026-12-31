package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.AsyncSharingDataExtend;
import lombok.Data;
import org.apache.commons.lang3.StringUtils;

/**
 * 创建异步分账订单请求
 */
@Data
public class AsyncShareOrderRequest {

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
     * 应用类型（交易中心）
     */
    @JsonProperty("PayTarget")
    private int payTarget;

    /**
     * 业务订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 分账相关描述
     */
    @JsonProperty("SharingDataExtend")
    private AsyncSharingDataExtend sharingDataExtend;

    /**
     * 索引Key
     */
    public String getSearchKey() {
        return orderNo;
    }

    /**
     * 校验
     */
    public boolean validate() {
        if (mallId <= 0) {
            return false;
        }

        if (shopId <= 0 && mchId <= 0) {
            return false;
        }

        if (StringUtils.isEmpty(orderNo)) {
            return false;
        }

        return true;
    }
}
