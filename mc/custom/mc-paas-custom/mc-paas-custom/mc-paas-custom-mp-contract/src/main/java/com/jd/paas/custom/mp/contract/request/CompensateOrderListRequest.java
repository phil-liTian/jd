package com.jd.paas.custom.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 10:26
 * @Desc 补偿订单请求
 */
@Data
public class CompensateOrderListRequest extends BasePageRequest {
    /**
     * 会员手机号
     */
    @ApiModelProperty(value = "会员手机号")
    private String mobile;

    /**
     * 卡号
     */
    @ApiModelProperty(value = "卡号")
    private String cardNo;

    /**
     * 订单流水号
     */
    @ApiModelProperty(value = "订单流水号")
    private String serialNo;


    private List<LocalDateTime> consumeTimes;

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

    private List<LocalDateTime> createTimes;

    /**
     * 创建时间-开始
     */
    @ApiModelProperty(value = "创建时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createStartTime;

    /**
     * 创建时间-结束
     */
    @ApiModelProperty(value = "创建时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createEndTime;

    /**
     * 状态
     */
    @ApiModelProperty(value = "状态")
    private Integer status;
}
