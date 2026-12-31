package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.BonusLimitQueryRequest;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.BonusLimitVO;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.RiskBonusDataService;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import org.springframework.beans.factory.annotation.Autowired;

/**
 * @author yuanchengman
 * @date 2020-12-09
 */
public class RiskBonusDataServiceV2Impl implements RiskBonusDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Override
    public long getRiskBonusAuditCount(Long groupId, Long projectId) {
        // crm2.0 子集团层的异常积分待审核功能暂时不做。所以只有商场层使用该接口
        if (projectId == null) {
            return 0;
        }

        BonusLimitQueryRequest request = new BonusLimitQueryRequest();
        request.setProjectId(projectId);

        CrmV2Result<BonusLimitVO> resultVO = crmV2Api.getBonusHistoryUserUnAuditCount(request);

        CrmV2ResultUtil.checkResultVOT(resultVO);
        return resultVO.getData().getCount();
    }
}
