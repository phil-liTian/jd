package com.jdd.mallcoo.crm.risk.control.service.common.impl;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.ComsumeQueryRequest;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.ComsumeVO;
import com.jdd.mallcoo.crm.risk.control.domain.Comsume;
import com.jdd.mallcoo.crm.risk.control.objmapping.ComsumeMapping;
import com.jdd.mallcoo.crm.risk.control.service.common.RiskBonusDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.springframework.beans.factory.annotation.Autowired;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
public class RiskBonusDataServiceV3Impl implements RiskBonusDataService {

    @Autowired
    private CrmV3Api crmV3Api;

    @Override
    public List<Comsume> getConsumeList(Long projectId, Long shopId, BigDecimal amount, Integer consBonusOrigin, LocalDateTime tradeStartTime, LocalDateTime tradeEndTime) {
        ComsumeQueryRequest request = new ComsumeQueryRequest();
        request.setProjectId(projectId);
        request.setShopId(shopId);
        request.setAmount(amount);
        request.setConsBonusOrigin(consBonusOrigin);
        request.setTradeStartTime(tradeStartTime);
        request.setTradeEndTime(tradeEndTime);

        ResultVO<BizResult<List<ComsumeVO>>> resultVO = crmV3Api.getConsumeList(request);

        ResultVOUtil.checkResultVOT(resultVO);

        return ComsumeMapping.INSTANCE.toComsumeList(resultVO.data.data);
    }
}
