package com.jd.paas.custom.mp.contract.request;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 13:59
 * @Desc 根据消费单检索关联权益
 */
@Data
public class SearchRightsByTradeRequest extends BaseMallIdRequest {
    /**
     * 用户中心交易单id
     */
    private long id;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 订单流水号
     */
    private String tradeSerialNo;

    /**
     * 交易编号
     */
    private String tradeID;
}
