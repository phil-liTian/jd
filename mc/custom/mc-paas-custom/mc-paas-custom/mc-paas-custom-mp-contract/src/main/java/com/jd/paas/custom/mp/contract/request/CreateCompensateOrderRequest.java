package com.jd.paas.custom.mp.contract.request;

import com.jd.paas.custom.mp.contract.response.dto.SearchRightsByTradeDto;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 17:30
 * @Desc 创建退货补偿单请求参数
 */
@Data
public class CreateCompensateOrderRequest extends SearchRightsByTradeDto {
    /**
     * 项目ID
     */
    private long mallId;

    /**
     * 补偿备注
     */
    private String compensateRemark;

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
}
