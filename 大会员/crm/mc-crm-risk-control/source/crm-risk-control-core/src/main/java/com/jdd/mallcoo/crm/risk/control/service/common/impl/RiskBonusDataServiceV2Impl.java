package com.jdd.mallcoo.crm.risk.control.service.common.impl;

import com.jdd.mallcoo.crm.risk.control.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.client.vo.v2.Comsume2VO;
import com.jdd.mallcoo.crm.risk.control.client.vo.v2.Consume2QueryRequest;
import com.jdd.mallcoo.crm.risk.control.domain.Comsume;
import com.jdd.mallcoo.crm.risk.control.objmapping.ComsumeMapping;
import com.jdd.mallcoo.crm.risk.control.service.common.RiskBonusDataService;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import org.springframework.beans.factory.annotation.Autowired;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
public class RiskBonusDataServiceV2Impl implements RiskBonusDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Override
    public List<Comsume> getConsumeList(Long projectId, Long shopId, BigDecimal amount, Integer consBonusOrigin, LocalDateTime tradeStartTime, LocalDateTime tradeEndTime) {
        Consume2QueryRequest request = new Consume2QueryRequest();
        request.setProjectId(projectId);
        request.setShopId(shopId);
        request.setAmount(amount);
        request.setConsBonusOrigin(consBonusOrigin);
        request.setTradeStartTime(tradeStartTime);
        request.setTradeEndTime(tradeEndTime);

        CrmV2Result<List<Comsume2VO>> resultVO = crmV2Api.getConsumeList(request);

        CrmV2ResultUtil.checkResultVOT(resultVO);

        return ComsumeMapping.INSTANCE.toComsumeList2(resultVO.getData());
    }
}
