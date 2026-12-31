package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.RiskBonusDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.springframework.beans.factory.annotation.Autowired;

/**
 * @author yuanchengman
 * @date 2020-12-09
 */
public class RiskBonusDataServiceV3Impl implements RiskBonusDataService {

    @Autowired
    private CrmV3Api crmV3Api;

    @Override
    public long getRiskBonusAuditCount(Long groupId, Long projectId) {
        ResultVO<BizResult<Long>> resultVO = crmV3Api.getBonusHistoryUserUnAuditCount(groupId, projectId);

        ResultVOUtil.checkResultVOT(resultVO);

        return resultVO.data.data;
    }
}
