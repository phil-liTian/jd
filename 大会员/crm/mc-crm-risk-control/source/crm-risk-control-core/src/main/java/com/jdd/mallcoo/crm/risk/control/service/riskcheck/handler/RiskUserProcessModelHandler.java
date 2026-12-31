package com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler;

import cn.hutool.core.collection.ListUtil;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.RiskBonusHandleTypeEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 异常用户处理方式 handler
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
@Component
@Order(2)
public class RiskUserProcessModelHandler extends AbstractRiskCheckHandler {
    @Override
    public RiskCheckResult handle(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        // 配置后，白名单用户 触发异常用户规则 也不进入异常用户审核列表

        // 暂无异常用户规则 不做任何处理

        // NONE 默认为通过
        result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.NONE);

        RiskSetting riskSetting = getRiskSetting(param.getGroupId(), 0L);

        Integer group_projectAloneSetting = (riskSetting == null || (riskSetting != null && riskSetting.getProjectAloneSetting().equals(1))) ? 1 : 0;
        Integer group_ProjectAddSubRules = (riskSetting == null || (riskSetting != null && riskSetting.getProjectAddSubRules().equals(1))) ? 1 : 0;

        if (riskSetting != null) {
            result.setConsBonusLimitSetting(riskSetting.getConsBonusLimitSetting());
        } else {
            result.setConsBonusLimitSetting(0);
        }

        RiskSetting riskSetting_project = getRiskSetting(param.getGroupId(), param.getProjectId());
        List<Integer> myBlackRuleList = riskSetting != null ? riskSetting.getBlackRuleList() : new ArrayList<>();
        //Integer project_ProjectAddSubRules = 1;
        if (group_ProjectAddSubRules == 1) {
            if (riskSetting_project != null) {
                if (!CollectionUtils.isEmpty(riskSetting_project.getBlackRuleList())) {
                    myBlackRuleList.addAll(riskSetting_project.getBlackRuleList());
                }
            }
        }


        if (group_projectAloneSetting.equals(1)) {
            if (riskSetting_project != null) {
                if (riskSetting_project.getProjectAloneSetting().equals(1)) {
                    riskSetting = riskSetting_project;
                    if (param.getLimitBonusRiskSetting() != null && param.getLimitBonusRiskSetting() != 0) {
                        result.setConsBonusLimitSetting(param.getConsBonusLimitSetting());
                    } else {
                        result.setConsBonusLimitSetting(riskSetting_project.getConsBonusLimitSetting());
                    }
                }
            }
        }


        UserRiskTypeEnum userRiskType = getUserRiskType(riskUserRecord);
//        if (group_ProjectAddSubRules == 1) {
        if (isToAudit(param, myBlackRuleList, userRiskType, riskUserRecord, userRiskBlacklistRuleList)) {
            result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.TO_AUDIT);
            setRiskRuleMsg(result, ListUtil.of("黑名单用户积分需要审核"));
            result.setDesc("黑名单用户积分需要审核");
        }
//        }


        return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
    }

    /**
     * 是否需要审核
     *
     * @param param        请求参数
     * @param userRiskType 用户风险类型
     * @return
     */
    private boolean isToAudit(RiskCheckParam param, List<Integer> myBlackRuleList, UserRiskTypeEnum userRiskType, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        boolean isaudit = UserRiskTypeEnum.BLACK.equals(userRiskType) && myBlackRuleList.contains(UserActionEnum.TO_AUDIT.getCode()) && param.getBonus().compareTo(BigDecimal.ZERO) > 0;
        if (!isaudit) {
            if (UserRiskTypeEnum.BLACK.equals(userRiskType) && param.getBonus().compareTo(BigDecimal.ZERO) > 0) {
                //RiskUserRecord riskUserRecord = geRiskUserRecord(param.getGroupId(), param.getUserId(), param.getMobile());
                boolean isBLACK = false;//是否需要黑名单判断
                LocalDateTime now = LocalDateTime.now();
                if (riskUserRecord != null) {
                    //判断是否在当前期内
                    if (riskUserRecord.getStartTime() == null || riskUserRecord.getEndTime() == null) {
                        isBLACK = true;
                    } else {
                        isBLACK = riskUserRecord.getStartTime().isBefore(now) && riskUserRecord.getEndTime().isAfter(now);
                    }
                }
                if (isBLACK) {
                    if (riskUserRecord != null) {
                        boolean b = checkBonus_audit(riskUserRecord, param, userRiskBlacklistRuleList);
                        if (!b) {
                            return true;
                        }
                    }
                }
            }
        }
        return isaudit;
    }
}
