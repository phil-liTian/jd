package com.jdd.mallcoo.crm.risk.control.service;

import com.jdd.mallcoo.crm.risk.control.contract.request.RiskCheckRequest;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.objmapping.RiskCheckMapping;
import com.jdd.mallcoo.crm.risk.control.repository.RiskSettingRepository;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;

/**
 * 异常积分检查
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
@Service
public class RiskBonusCheckService {

    @Autowired
    private RiskCheckService riskCheckBizService;
    @Autowired
    private RiskSettingRepository riskSettingRepository;

    public RiskCheckResult check(RiskCheckRequest request) {
        if (request.getLimitBonusRiskSetting() == null) {
            request.setLimitBonusRiskSetting(0);
        }
        if (request.getConsBonusLimitSetting() == null) {
            request.setConsBonusLimitSetting(0);
        }
        if (request.getBonus() == null) {
            request.setBonus(BigDecimal.ZERO);
        }
        if (request.getAmount() == null) {
            request.setAmount(BigDecimal.ZERO);
        }
        if (request.getCategoryId() == null) {
            request.setCategoryId(0L);
        }
        if (request.getShopId() == null) {
            request.setShopId(0L);
        }

        RiskCheckParam param = RiskCheckMapping.INSTANCE.toParam(request);
        return riskCheckBizService.handle(param);
    }

    public RiskSetting getRiskSetting(Long groupId) {
        RiskSetting riskSetting = riskSettingRepository.getByGroupId(groupId, 0L);
        return riskSetting;
    }
}
