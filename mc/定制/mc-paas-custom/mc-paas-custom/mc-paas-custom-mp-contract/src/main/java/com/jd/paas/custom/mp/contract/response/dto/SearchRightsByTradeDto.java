package com.jd.paas.custom.mp.contract.response.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 14:02
 * @Desc 根据消费单检索关联权益返回model
 */
@Data
public class SearchRightsByTradeDto {
    /**
     * 满赠补偿信息
     */
    private List<RefundCompensateOrderDto.ImsRightsEntityDto> imsRightsList;

    /**
     * 补偿积分详情
     */
    private RefundCompensateOrderDto.CompensateBonusDto compensateBonus;

    /**
     * 参考金额
     */
    private double estimateAmount;

    /**
     * 实付金额
     */
    private double realAmount;

    /**
     * 是否需要创建退货补偿单
     */
    private boolean needCompensate;
}
