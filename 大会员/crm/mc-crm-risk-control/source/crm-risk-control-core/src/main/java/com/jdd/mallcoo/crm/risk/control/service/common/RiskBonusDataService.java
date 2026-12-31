package com.jdd.mallcoo.crm.risk.control.service.common;


import com.jdd.mallcoo.crm.risk.control.domain.Comsume;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
public interface RiskBonusDataService {
    /**
     * 查询疑似重复积分列表
     *
     * @param projectId       项目id
     * @param shopId          商户id
     * @param amount          金额
     * @param consBonusOrigin 渠道
     * @param tradeStartTime  起始消费时间
     * @param tradeEndTime    截止消费时间
     * @return
     */
    List<Comsume> getConsumeList(Long projectId, Long shopId, BigDecimal amount, Integer consBonusOrigin, LocalDateTime tradeStartTime, LocalDateTime tradeEndTime);
}
