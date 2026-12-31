package com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler;

import com.jdd.mallcoo.crm.risk.control.domain.Comsume;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.IsAllShopEnum;
import com.jdd.mallcoo.crm.risk.control.enums.RuleTypeEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.repository.RiskBonusRuleRepository;
import com.jdd.mallcoo.crm.risk.control.service.common.RiskBonusDataService;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 异常积分规则检查 hanlder
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
@Component
@Order(3)
public class RiskBonusRuleCheckHandler extends AbstractRiskCheckHandler {

    @Autowired
    private RiskBonusRuleRepository riskBonusRuleRepository;

    @Autowired
    private RiskBonusDataService riskBonusDataService;

    @Override
    public RiskCheckResult handle(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        // 前置检查，判断哪些行为可以进行异常积分规则检查
        if (!isValidUserAction(param)) {
            return handleNext(result, param,riskUserRecord,userRiskBlacklistRuleList);
        }

        // 参数检查
        checkParam(param);

        // 查询异常积分规则
        List<RiskBonusRule> totalRules = riskBonusRuleRepository.listByGroupIdProjectId(
                param.getGroupId(), param.getProjectId(), param.getActionTime());
        List<RiskBonusRule> checkRules = new ArrayList<>();
        if (CollectionUtils.isEmpty(totalRules)) {
            return handleNext(result, param,riskUserRecord,userRiskBlacklistRuleList);
        }

        // 检查单笔消费金额
        if (!checkAmount(result, param, totalRules, checkRules)) {
            return handleNext(result, param,riskUserRecord,userRiskBlacklistRuleList);
        }

        // 检查单笔积分
        if (!checkBonus(result, param, totalRules, checkRules)) {
            return handleNext(result, param,riskUserRecord,userRiskBlacklistRuleList);
        }

        // 检查疑似重复积分
        if (!checkDuplicateBonus(result, param, totalRules, checkRules)) {
            return handleNext(result, param,riskUserRecord,userRiskBlacklistRuleList);
        }
        Integer mybonusRiskSetting = 0;
        if (!CollectionUtils.isEmpty(checkRules)) {
            if (checkRules.size() == 1) {
                mybonusRiskSetting = checkRules.get(0).getBonusRiskSetting();
            } else {
                List<RiskBonusRule> projectRiskBonusRule = checkRules.stream().filter(f -> f.getProjectId() > 0).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(projectRiskBonusRule)) {
                    if (projectRiskBonusRule.stream().anyMatch(a -> a.getBonusRiskSetting().equals(2))) {
                        mybonusRiskSetting = 2;
                    } else if (projectRiskBonusRule.stream().anyMatch(a -> a.getBonusRiskSetting().equals(1))) {
                        mybonusRiskSetting = 1;
                    }
                } else {
                    if (checkRules.stream().anyMatch(a -> a.getBonusRiskSetting().equals(2))) {
                        mybonusRiskSetting = 2;
                    } else if (checkRules.stream().anyMatch(a -> a.getBonusRiskSetting().equals(1))) {
                        mybonusRiskSetting = 1;
                    }
                }
            }
        }
        param.setBonusRiskSetting(mybonusRiskSetting);
        return handleNext(result, param,riskUserRecord,userRiskBlacklistRuleList);
    }

    private void checkParam(RiskCheckParam param) {
        if (param.getBonus() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "消费积分不能为空");
        }
        if (param.getAmount() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "消费金额不能为空");
        }
        if (param.getActionTime() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "消费时间不能为空");
        }
        if (UserActionEnum.CONSUME.equals(param.getUserAction())) {
            if (param.getShopId() == null) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "商户id不能为空");
            }
            if (param.getConsBonusOrigin() == null) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "积分来源不能为空");
            }
        }
    }


    private boolean isValidUserAction(RiskCheckParam param) {
        return param.getUserAction().equals(UserActionEnum.CONSUME)
                || param.getUserAction().equals(UserActionEnum.BONUS_OTHER);
    }

    /**
     * 检查单笔消费金额
     *
     * @param result
     * @param param
     * @param totalRules
     * @return
     */
    private boolean checkAmount(RiskCheckResult result, RiskCheckParam param, List<RiskBonusRule> totalRules, List<RiskBonusRule> checkRules) {
        List<RiskBonusRule> currentRules = totalRules.stream().filter(t -> t.getRuleType().equals(RuleTypeEnum.AMOUNT.getCode()))
                .collect(Collectors.toList());
        if (CollectionUtils.isEmpty(currentRules)) {
            return true;
        }

        List<String> exMsgList = new ArrayList<>(currentRules.size());
        for (RiskBonusRule rule : currentRules) {
            if (isRiskAmount(param, rule)) {
                String exMsg = MessageFormat.format("触发异常积分规则（id:{0,number,#}）：消费金额大于{1,number,#.##}；",
                        rule.getId(), rule.getAbnormalValue());
                exMsgList.add(exMsg);
                if (!checkRules.stream().anyMatch(a -> a.getId().equals(rule.getId()))) {
                    checkRules.add(rule);
                }
            }
        }

        result.setTriggerRiskRule(result.isTriggerRiskRule() || !exMsgList.isEmpty());
        setRiskRuleMsg(result, exMsgList);

        return true;
    }

    /**
     * 检查单笔积分
     *
     * @param result
     * @param param
     * @param totalRules
     * @return
     */
    private boolean checkBonus(RiskCheckResult result, RiskCheckParam param, List<RiskBonusRule> totalRules, List<RiskBonusRule> checkRules) {
        List<RiskBonusRule> currentRules = totalRules.stream().filter(t -> t.getRuleType().equals(RuleTypeEnum.BONUS.getCode()))
                .collect(Collectors.toList());
        if (CollectionUtils.isEmpty(currentRules)) {
            return true;
        }

        List<String> exMsgList = new ArrayList<>(currentRules.size());
        for (RiskBonusRule rule : currentRules) {
            if (isRiskBonus(param, rule)) {
                String exMsg = MessageFormat.format("触发异常积分规则（id:{0,number,#}）：单笔消费积分大于{1,number,#.##}；",
                        rule.getId(), rule.getAbnormalValue());
                exMsgList.add(exMsg);
                if (!checkRules.stream().anyMatch(a -> a.getId().equals(rule.getId()))) {
                    checkRules.add(rule);
                }
            }
        }

        result.setTriggerRiskRule(result.isTriggerRiskRule() || !exMsgList.isEmpty());
        setRiskRuleMsg(result, exMsgList);

        return true;
    }

    /**
     * 检查疑似重复积分
     *
     * @param result
     * @param param
     * @param totalRules
     * @return
     */
    private boolean checkDuplicateBonus(RiskCheckResult result, RiskCheckParam param, List<RiskBonusRule> totalRules, List<RiskBonusRule> checkRules) {
        // 只有消费积分才检查疑似重复积分
        if (!UserActionEnum.CONSUME.equals(param.getUserAction())) {
            return true;
        }

        List<RiskBonusRule> currentRules = totalRules.stream().filter(t -> t.getRuleType().equals(RuleTypeEnum.DUPLICATE_BONUS.getCode()))
                .collect(Collectors.toList());
        if (CollectionUtils.isEmpty(currentRules)) {
            return true;
        }

        BigDecimal maxMinute = currentRules.stream().map(RiskBonusRule::getAbnormalValue).max(BigDecimal::compareTo).get();
        LocalDateTime tradeStartTime = param.getActionTime().minusMinutes(maxMinute.longValue());
        LocalDateTime tradeEndTime = param.getActionTime().plusMinutes(maxMinute.longValue()).plusSeconds(1);

        List<Comsume> repeatedBonus = riskBonusDataService.getConsumeList(param.getProjectId(), param.getShopId(),
                param.getAmount(), param.getConsBonusOrigin(), tradeStartTime, tradeEndTime);
        if (CollectionUtils.isEmpty(repeatedBonus)) {
            return true;
        }

        List<String> exMsgList = new ArrayList<>(currentRules.size());
        for (RiskBonusRule rule : currentRules) {
            if (!CollectionUtils.isEmpty(repeatedBonus)) {
                if (ischeckDuplicateBonus(param, rule)) {
                    String exMsg = MessageFormat.format("触发异常积分规则（id:{0,number,#}）：已存在{1}分钟内相同店铺相同金额的消费",
                            rule.getId(), rule.getAbnormalValue());
                    exMsgList.add(exMsg);

                    if (!checkRules.stream().anyMatch(a -> a.getId().equals(rule.getId()))) {
                        checkRules.add(rule);
                    }
                }
            }
        }

        result.setTriggerRiskRule(result.isTriggerRiskRule() || !exMsgList.isEmpty());
        setRiskRuleMsg(result, exMsgList);

        return true;
    }

    private boolean ischeckDuplicateBonus(RiskCheckParam param, RiskBonusRule rule) {
        var baseCheckRes =
                //适用范围 - 商户 || 业态
                (!CollectionUtils.isEmpty(rule.getShopList()) && rule.getShopList().contains(param.getShopId())
                        || !CollectionUtils.isEmpty(rule.getCategoryList()) && rule.getCategoryList().contains(param.getCategoryId())
                        || IsAllShopEnum.YES.getCode() == rule.getIsAllShop()
                );
//        if (!CollectionUtils.isEmpty(rule.getConsBonusOriginList())) {
//            //如果填写了消费积分渠道的适用范围,则表示该规则仅适用于消费积分类型下所填写的消费积分渠道场景的风控拦截；
//            baseCheckRes = baseCheckRes && param.getConsBonusOrigin() != null && rule.getConsBonusOriginList().contains(param.getConsBonusOrigin());
//        }

        return baseCheckRes;
    }

    /**
     * 判断消费金额是否触发风控规则
     *
     * @param param
     * @param rule
     * @return
     */
    private boolean isRiskAmount(RiskCheckParam param, RiskBonusRule rule) {
        var baseCheckRes =
                param.getAmount().compareTo(rule.getAbnormalValue()) == 1
                        //适用范围 - 商户 || 业态
                        && (!CollectionUtils.isEmpty(rule.getShopList()) && rule.getShopList().contains(param.getShopId())
                        || !CollectionUtils.isEmpty(rule.getCategoryList()) && rule.getCategoryList().contains(param.getCategoryId())
                        || IsAllShopEnum.YES.getCode() == rule.getIsAllShop()
                );
        if (!CollectionUtils.isEmpty(rule.getConsBonusOriginList())) {
            //如果填写了消费积分渠道的适用范围,则表示该规则仅适用于消费积分类型下所填写的消费积分渠道场景的风控拦截；
            baseCheckRes = baseCheckRes && param.getConsBonusOrigin() != null && rule.getConsBonusOriginList().contains(param.getConsBonusOrigin());
        }

        return baseCheckRes;
    }

    /**
     * 判断消费积分是否触发风控规则
     *
     * @param param
     * @param rule
     * @return
     */
    private boolean isRiskBonus(RiskCheckParam param, RiskBonusRule rule) {
        if (param.getUserAction().equals(UserActionEnum.CONSUME)) {
            var baseCheckRes =
                    param.getBonus().compareTo(rule.getAbnormalValue()) == 1
                            //适用范围 - 商户 || 业态
                            && (!CollectionUtils.isEmpty(rule.getShopList()) && rule.getShopList().contains(param.getShopId())
                            || !CollectionUtils.isEmpty(rule.getCategoryList()) && rule.getCategoryList().contains(param.getCategoryId())
                            || IsAllShopEnum.YES.getCode() == rule.getIsAllShop()
                    );
            if (!CollectionUtils.isEmpty(rule.getConsBonusOriginList())) {
                //如果填写了消费积分渠道的适用范围,则表示该规则仅适用于消费积分类型下所填写的消费积分渠道场景的风控拦截；
                baseCheckRes = baseCheckRes && param.getConsBonusOrigin() != null && rule.getConsBonusOriginList().contains(param.getConsBonusOrigin());
            }

            return baseCheckRes;
        } else {
            var baseCheckRes = param.getBonus().compareTo(rule.getAbnormalValue()) == 1;
            return baseCheckRes;
        }

    }
}
