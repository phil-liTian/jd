package com.jdd.mallcoo.crm.risk.control.service.riskcheck;

import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.repository.RiskSettingRepository;
import com.jdd.mallcoo.crm.risk.control.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler.AbstractRiskCheckHandler;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.annotation.AnnotationAwareOrderComparator;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.annotation.PostConstruct;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
@Component
public class RiskCheckService {

    @Autowired
    private List<AbstractRiskCheckHandler> handlers;
    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;
//    @Autowired
//    private RiskSettingRepository riskSettingRepository;

    @PostConstruct
    private void init() {
        // 按 Order 注解的值升序
        handlers.sort(AnnotationAwareOrderComparator.INSTANCE);

        // 设置执行顺序
        int size = handlers.size();
        for (int i = 0; i < size; i++) {
            if (i == size - 1) {
                handlers.get(i).setNext(null);
            } else {
                handlers.get(i).setNext(handlers.get(i + 1));
            }
        }
    }

    /**
     * 异常积分检查入口
     *
     * @param param 异常积分检查参数
     * @return
     */
    public RiskCheckResult handle(RiskCheckParam param) {
        if (CollectionUtils.isEmpty(handlers)) {
            throw new BizException(MpBizCodeEnum.RISH_CHECK_HANDLER_NOT_EXIST);
        }

//        RiskSetting riskSetting = riskSettingRepository.getByGroupId(param.getGroupId(), 0L);
//        RiskSetting riskSetting_project = riskSettingRepository.getByGroupId(param.getGroupId(), param.getProjectId());
        RiskUserRecord riskUserRecord = riskUserRecordRepository.geRiskUserRecord(param.getGroupId(), param.getUserId(), param.getMobile());

        AbstractRiskCheckHandler abstractRiskCheckHandler = handlers.get(0);

        try {
            return abstractRiskCheckHandler.handle(new RiskCheckResult(), param, riskUserRecord, new ArrayList<>());
        } finally {
            abstractRiskCheckHandler.clearThreadLocal();
        }
    }
}
