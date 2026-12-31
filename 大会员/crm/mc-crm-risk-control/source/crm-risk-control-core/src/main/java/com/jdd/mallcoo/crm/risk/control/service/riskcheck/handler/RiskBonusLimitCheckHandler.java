package com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler;

import cn.hutool.core.collection.ListUtil;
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
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 积分上限检查
 *
 * @author yuanchengman
 * @date 2020-12-29
 */
@Component
@Order(5)
public class RiskBonusLimitCheckHandler extends AbstractRiskCheckHandler {
    @Override
    public RiskCheckResult handle(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        // 前置检查，判断哪些行为可以进行积分上限检查
        if (!isValidUserAction(param)) {
            return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
        }
        if (!param.getBonusLimit()) {
            return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
        }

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

        setRiskRuleMsg(result, ListUtil.of("触发积分上限规则"));

        // 若在积分超上限之前同时命中异常积分规则，且异常积分处理方式 和 超上限积分处理方式配置不同时，按“人工审核”处理

        // 正常用户
        RiskBonusHandleTypeEnum handleType = convertToRiskBonusHandleType(riskSetting, result, param, group_projectAloneSetting);
        result.setRiskBonusHandleType(handleType);
        result.setDesc(MessageFormat.format("{0};{1}", "触发积分上限规则", result.isTriggerRiskRule() ? "触发异常积分规则" : ""));
        LocalDateTime now = LocalDateTime.now();
        if (UserRiskTypeEnum.BLACK.equals(userRiskType)) {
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
                if (riskSetting.getBlackRefuseRuleList().contains(WhiteRuleUnlimitedEnum.RISK_BONUS_AND_BONUS_LIMIT.getCode())) {
                    result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.REJECT);
                    result.setDesc("黑名单用户触发异常积分规则直接驳回");
                } else {
                    //是否勾了 “黑名单-积分需要审核”
                    if (myBlackRuleList.contains(UserActionEnum.TO_AUDIT.getCode())) {
                        result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.BLACK_AUDITED);
                        result.setDesc("黑名单用户积分需要审核");
                    } else {
                        if (group_ProjectAddSubRules == 1) {

                            if (riskUserRecord != null) {
                                if (!checkBonus_audit(riskUserRecord, param, userRiskBlacklistRuleList)) {
                                    result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.BLACK_AUDITED);
                                    result.setDesc("黑名单用户积分需要审核");
                                }
                            }
                        }
                    }
                }
            }

        } else if (UserRiskTypeEnum.WHITE.equals(userRiskType)) {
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
                // 白名单用户 是否不受限制，积分进入审核列表且自动审核通过
                if (riskSetting.getWhiteRuleList().contains(WhiteRuleUnlimitedEnum.RISK_BONUS_AND_BONUS_LIMIT.getCode())) {
                    result.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED);
                    result.setDesc("白名单用户触发异常积分规则自动通过");
                }
            }
        }

        return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
    }

    private boolean isValidUserAction(RiskCheckParam param) {
        return param.getUserAction().equals(UserActionEnum.CONSUME)
                || param.getUserAction().equals(UserActionEnum.BONUS_OTHER);
    }

    private RiskBonusHandleTypeEnum convertToRiskBonusHandleType(Integer bonusLimitSetting, UserActionEnum userAction) {
        if (bonusLimitSetting == null) {
            return RiskBonusHandleTypeEnum.TO_AUDIT;
        }

        if (bonusLimitSetting == 1) {
            // 消费类操作 积0分 其他类操作驳回
            if (UserActionEnum.CONSUME.equals(userAction)) {
                return RiskBonusHandleTypeEnum.ZERO;
            }
            return RiskBonusHandleTypeEnum.REJECT;
        }
        return RiskBonusHandleTypeEnum.TO_AUDIT;
    }

    private RiskBonusHandleTypeEnum convertToRiskBonusHandleType(RiskSetting riskSetting, RiskCheckResult result, RiskCheckParam param, Integer group_projectAloneSetting) {

        Integer bonusRiskSetting = riskSetting.getBonusRiskSetting();
        Integer bonusLimitSetting = riskSetting.getBonusLimitSetting();

        if (param.getBonusRiskSetting() != null && param.getBonusRiskSetting() > 0) {
            bonusRiskSetting = param.getBonusRiskSetting();
        }

        if (group_projectAloneSetting.equals(1)) {
            if (riskSetting.getProjectId() != null && riskSetting.getProjectId().longValue() > 0 && riskSetting.getProjectAloneSetting() == 1) {
                if (param.getLimitBonusRiskSetting() != null && param.getLimitBonusRiskSetting() > 0) {
                    bonusLimitSetting = param.getLimitBonusRiskSetting();
                }
            }

        }

        //Integer bonusLimitSetting = riskSetting.getBonusLimitSetting();
        if (result.isTriggerRiskRule()) {

            // 同时触发 “积分超上限规则” 和 “异常积分规则” 且 处理方式配置不同时，按 “人工审核” 处理。
            //if (!riskSetting.getBonusRiskSetting().equals(riskSetting.getBonusLimitSetting())) {
            if (!bonusRiskSetting.equals(bonusLimitSetting)) {
                bonusLimitSetting = RiskBonusHandleTypeEnum.TO_AUDIT.getCode();
            }
        }

        if (bonusLimitSetting == null) {
            return RiskBonusHandleTypeEnum.TO_AUDIT;
        }

        if (bonusLimitSetting == 1) {
            // 消费类操作 积0分 其他类操作驳回
            if (UserActionEnum.CONSUME.equals(param.getUserAction())) {
                return RiskBonusHandleTypeEnum.ZERO;
            }
            return RiskBonusHandleTypeEnum.REJECT;
        }
        return RiskBonusHandleTypeEnum.TO_AUDIT;
    }
}
