package com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler;

import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.RiskBonusHandleTypeEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.enums.WhiteRuleUnlimitedEnum;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 命中异常积分规则后的处理方式 handler
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
@Component
@Order(4)
public class RiskBonusProcessModelHandler extends AbstractRiskCheckHandler {
    @Override
    public RiskCheckResult handle(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        RiskSetting riskSetting = getRiskSetting(param.getGroupId(), 0L);
        Integer group_projectAloneSetting = (riskSetting == null || (riskSetting != null && riskSetting.getProjectAloneSetting().equals(1))) ? 1 : 0;
        if (riskSetting != null) {
            result.setConsBonusLimitSetting(riskSetting.getConsBonusLimitSetting());
        } else {
            result.setConsBonusLimitSetting(0);
        }
        if (group_projectAloneSetting.equals(1)) {
            RiskSetting riskSetting_project = getRiskSetting(param.getGroupId(), param.getProjectId());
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


        if (!result.isTriggerRiskRule()) {
            return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
        }
        //不允许项目单独处理
        if (group_projectAloneSetting.equals(0)) {
            // 正常用户
            if (param.getUserAction().equals(UserActionEnum.CONSUME)) {
                result.setRiskBonusHandleType(param.getBonusRiskSetting() == 1 ? RiskBonusHandleTypeEnum.ZERO : RiskBonusHandleTypeEnum.TO_AUDIT);
                //result.setConsBonusLimitSetting(param.getBonusRiskSetting() == 0 ? riskSetting.getConsBonusLimitSetting() : param.getConsBonusLimitSetting());
            } else {
                result.setRiskBonusHandleType(riskSetting.getBonusRiskSetting() == 1 ? RiskBonusHandleTypeEnum.REJECT : RiskBonusHandleTypeEnum.TO_AUDIT);
                //result.setConsBonusLimitSetting(riskSetting.getConsBonusLimitSetting());
            }
        } else {
            if (param.getBonusRiskSetting() == null || param.getBonusRiskSetting() == 0) {
                // 正常用户
                if (param.getUserAction().equals(UserActionEnum.CONSUME)) {
                    result.setRiskBonusHandleType(riskSetting.getBonusRiskSetting() == 1 ? RiskBonusHandleTypeEnum.ZERO : RiskBonusHandleTypeEnum.TO_AUDIT);
                    // result.setConsBonusLimitSetting(param.getBonusRiskSetting() == 0 ? riskSetting.getConsBonusLimitSetting() : param.getConsBonusLimitSetting());
                } else {
                    result.setRiskBonusHandleType(riskSetting.getBonusRiskSetting() == 1 ? RiskBonusHandleTypeEnum.REJECT : RiskBonusHandleTypeEnum.TO_AUDIT);
                    //result.setConsBonusLimitSetting(riskSetting.getConsBonusLimitSetting());
                }

            } else {
                // 正常用户
                if (param.getUserAction().equals(UserActionEnum.CONSUME)) {
                    result.setRiskBonusHandleType(param.getBonusRiskSetting() == 1 ? RiskBonusHandleTypeEnum.ZERO : RiskBonusHandleTypeEnum.TO_AUDIT);
                    // result.setConsBonusLimitSetting(param.getBonusRiskSetting() == 0 ? riskSetting.getConsBonusLimitSetting() : param.getConsBonusLimitSetting());
                } else {
                    result.setRiskBonusHandleType(riskSetting.getBonusRiskSetting() == 1 ? RiskBonusHandleTypeEnum.REJECT : RiskBonusHandleTypeEnum.TO_AUDIT);
                    // result.setConsBonusLimitSetting(riskSetting.getConsBonusLimitSetting());
                }
            }
        }


        result.setDesc("触发异常积分规则");
        LocalDateTime now = LocalDateTime.now();
        //RiskUserRecord riskUserRecord = geRiskUserRecord(param.getGroupId(), param.getUserId(), param.getMobile());
        boolean isBLACK = false;//是否需要黑名单判断
        if (riskUserRecord != null) {
            //判断是否在当前期内
            if (riskUserRecord.getStartTime() == null || riskUserRecord.getEndTime() == null) {
                isBLACK = true;
            } else {
                isBLACK = riskUserRecord.getStartTime().isBefore(now) && riskUserRecord.getEndTime().isAfter(now);
            }
        }
        if (isBLACK) {
            // 黑名单用户 是否直接驳回
            if (UserRiskTypeEnum.BLACK.equals(userRiskType)) {
                if (riskSetting.getBlackRefuseRuleList().contains(WhiteRuleUnlimitedEnum.RISK_BONUS_AND_BONUS_LIMIT.getCode())) {
                    result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.REJECT);
                    result.setDesc("黑名单用户触发异常积分规则直接驳回");

                    // 命中异常积分规则，且用户为黑名单，则不判断积分超上限，直接按驳回处理
                    return handleNext(result, param, true, riskUserRecord, userRiskBlacklistRuleList);
                }
            } else if (UserRiskTypeEnum.WHITE.equals(userRiskType)) {
                // 白名单用户 是否不受限制，积分进入审核列表且自动审核通过
                if (riskSetting.getWhiteRuleList().contains(WhiteRuleUnlimitedEnum.RISK_BONUS_AND_BONUS_LIMIT.getCode())) {
                    result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED);
                    result.setDesc("白名单用户触发异常积分规则自动通过");

                    // 命中异常积分规则，且用户为白名单，则不判断积分超上限，直接按通过处理
                    return handleNext(result, param, true, riskUserRecord, userRiskBlacklistRuleList);
                }
            }
        }


        return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
    }
}
