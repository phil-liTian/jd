package com.jd.paas.custom.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 11:34
 * @Desc 消费单检索条件
 */
@Data
public class SearchConsumeOrdersRequest extends BaseMallIdRequest {
    /**
     * 订单流水号
     */
    private String tradeSerialNo;

    /**
     * 消费商户id
     */
    private Long shopId;

    /**
     * 消费金额
     */
    private double amount;

    /**
     * 消费时间-开始
     */
    @ApiModelProperty(value = "消费时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime consumeStartTime;

    /**
     * 消费时间-结束
     */
    @ApiModelProperty(value = "消费时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime consumeEndTime;

    /**
     * 手机号
     */
    private String mobile;
}
