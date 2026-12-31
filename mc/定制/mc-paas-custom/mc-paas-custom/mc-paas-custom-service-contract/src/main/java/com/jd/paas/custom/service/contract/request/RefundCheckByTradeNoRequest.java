package com.jd.paas.custom.service.contract.request;

import com.jd.paas.custom.service.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModel;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:13
 * @Desc 退单预校验及退单请求参数
 */
@ApiModel("退单预校验")
@Data
public class RefundCheckByTradeNoRequest extends BaseMallIdRequest {
    /**
     * 流水号
     */
    private String tradeNo;

    /**
     * 商户编码
     */
    private String shopCode;
}
