package com.jd.mallcoo.crm.business.bonus.center.tactic;

import com.jd.mallcoo.crm.business.BonusBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.client.vo.RiskCheckResult;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.BonusUpdateEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.openapi.contract.RiskCheckRequest;
import com.jd.mallcoo.crm.pojo.ActiveBonusRule;
import com.jd.mallcoo.crm.pojo.ActiveBonusRuleHistory;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

@Component
@Scope("prototype")
public class ActiveTac extends BonusTacticSuper {

    //region 注入
    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private ActiveBonusRuleRepository activeBonusRuleRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private BonusBiz bonusBiz;
    @Autowired
    private ActiveBonusRuleHistoryRepository activeBonusRuleHistoryRepository;
    @Autowired
    private AutoIncrementBiz autoIncrementBiz;

    //endregion

    @Override
    public BizResult<ModifyMemberBonusDTO> Handling(BonusCenterEntity entity) {

        BizResult<ModifyMemberBonusDTO> res = new BizResult<>();
        res.data = new ModifyMemberBonusDTO();
        res.data.isUpLimit = false;
        res.data.cardTypeId = entity.getCardTypeId();
        var bonusConfig = bonusConfigRepository.GetBonusConfig(entity.getBonusPoolID());
        BigDecimal getBonus = BigDecimal.ZERO;
        ActiveBonusRule activeBonusRule = null;
        var member = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        res.data.cardNO = member.getCardNo();
        res.data.mobile = member.getMobile();
        if (entity.getBonus().compareTo(BigDecimal.ZERO) == -1) {
            LocalDateTime now = LocalDateTime.now();

            var activeBonusRuleList = activeBonusRuleRepository.getListByProjectIDAndBonusAction(entity.getProjectID(), entity.getBonusAction(), now);
            if (!CollectionUtils.isEmpty(activeBonusRuleList)) {
                activeBonusRule = activeBonusRuleList.stream().sorted(Comparator.comparing(ActiveBonusRule::getWeight).reversed().thenComparing(ActiveBonusRule::getCreateTime).reversed()).findFirst().orElse(null);
            }
            if (activeBonusRule != null) {
                if (entity.getBonusAction() == BonusActionEnum.NEW_USER) {
                    getBonus = activeBonusRule.getBonus();
                } else {
                    var memberBonusRule = activeBonusRule.getMccRuleList() != null ? activeBonusRule.getMccRuleList().stream().filter(t -> t.getMccId() == member.getMemberCardConfigId()).findFirst().orElse(null) : null;
                    if (memberBonusRule != null) {
                        getBonus = activeBonusRule.getBonus().multiply(memberBonusRule.getMultiple());
                    } else {
                        getBonus = activeBonusRule.getBonus();
                    }
                }
            } else {
                return new BizResult(BonusBizCodeEnum.NO_BONUS_TACTIC.getCode(), BonusBizCodeEnum.NO_BONUS_TACTIC.getDesc());
            }

        } else {
            getBonus = entity.getBonus();
        }
        //判断操作是否重复提交
        var bonushistory = bonusHistoryUserRepository.getByUserIDAndRefIDAndBonusAction(entity.getProjectID(), entity.getUserID(), entity.getRefId(), entity.getBonusAction());
        if (bonushistory != null) {
            return new BizResult(BizCodeEnum.REPEAT_SUBMIT.getCode(), BizCodeEnum.REPEAT_SUBMIT.getDesc());
        }
        //判断积分上限
        StringBuilder aboveLimitMsg = new StringBuilder();
        var historyLimit = BonusHistoryLimitCheck(entity, aboveLimitMsg, null);
//        if (!historyLimit) {
//            res.bizCode = BonusBizCodeEnum.ABOVE_LIMIT.getCode();
//            res.msg = BonusBizCodeEnum.ABOVE_LIMIT.getDesc();
//            if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
//
//            } else {
//                res.bizCode=BonusBizCodeEnum.ABOVE_LIMIT_REJECTED.getCode();
//                res.msg = BonusBizCodeEnum.ABOVE_LIMIT_REJECTED.getDesc();
//                return res;
//            }
//        }
        //region 风控规则处理
        BigDecimal riskBonus = entity.getBonus();
        BigDecimal updateBonus = entity.getBonus();
        Integer userAction = RiskUserActionTypeEnum.USE_BONUS.getCode();
        if (entity.getBonus().compareTo(BigDecimal.ZERO) >= 0) {
            userAction = RiskUserActionTypeEnum.ADD_BONUS.getCode();
        }
        RiskCheckRequest riskcheckRequest = new RiskCheckRequest();
        riskcheckRequest.setActionTime(LocalDateTime.now());
        riskcheckRequest.setAmount(entity.getCost());
        riskcheckRequest.setBonus(entity.getBonus());
        riskcheckRequest.setGroupId(entity.getGroupID());
        riskcheckRequest.setBonusLimit(!historyLimit);
        riskcheckRequest.setProjectId(entity.getProjectID());
        riskcheckRequest.setShopId(entity.getShopID());
        riskcheckRequest.setUserAction(userAction);
        riskcheckRequest.setUserId(entity.getUserID());
        riskcheckRequest.setBonusAction(entity.getBonusAction().getCode());
        riskcheckRequest.setMobile(member.getMobile());

        RiskCheckResult riskRes = super.BasicRiskCheck(riskcheckRequest);
        if (riskRes == null) {
            res.bizCode = BizCodeEnum.FAIL.getCode();
            res.msg = "风控接口异常";
            return res;
        } else if (!riskRes.getUserActionPassed()) {
            res.bizCode = RiskCodeEnum.RISK_ERROR.getCode();
            res.msg = riskRes.getDesc();
//            res.msg = riskCodeEnum.getDesc();
//            if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
//                String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
//                res.msg += ":" + join;
//            }
            return res;
        } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.REJECT.getCode()) {
            res.bizCode = RiskCodeEnum.RISK_ERROR.getCode();
            res.msg = "失败原因：" + riskRes.getDesc();
//            res.msg = RiskCodeEnum.RISK_REJECT.getDesc();
//            if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
//                String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
//                res.msg += ":" + join;
//            }
            return res;
        } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode()) {
            updateBonus = BigDecimal.ZERO;
            riskBonus = entity.getBonus();
            res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
            res.msg = "风控异常需要审核";//RiskCodeEnum.RISK_WAIT_VERIFY_LIST.getDesc();
        }
        //endregion
        var project = projectRepository.selectById(entity.getProjectID());
        var desc = StringUtils.isEmpty(entity.getReason()) ? entity.getBonusAction().getDesc() : entity.getReason();
        //更改积分
        BonusUpdateEntity result = new BonusUpdateEntity();
        var model = new BonusHistoryUser();
        model.setProjectId(entity.getProjectID());
        model.setMemberPoolId(member.getMemberPoolId());
        model.setPjName(project.getPjName());
        model.setBonusPoolId(project.getBonusPoolId());
        model.setGroupId(project.getGroupId());
        model.setUserId(entity.getUserID());
        model.setRefid(entity.getRefId());
        model.setBonusAction(entity.getBonusAction().getCode());
        model.setActionName(entity.getBonusAction().getDesc());
        model.setBonus(getBonus);
        model.setRealBonus(getBonus);
        model.setDesiredBonus(getBonus);
        model.setBhuDesc(desc);
        model.setBonusTime(entity.getBonusTime());
        model.setBonusTime(LocalDateTime.now());
        model.setCreaterId(entity.getCreatorID());
        model.setCreater(entity.getCreator());
        model.setUpdaterId(entity.getCreatorID());
        model.setUpdater(entity.getCreator());
        model.setCalculateTime(entity.getBonusTime() != null ? entity.getBonusTime() : model.getUpdateTime());
        model.setChannel1(entity.getChannel1());
        model.setChannel2(entity.getChannel2());
        model.setChannel3(entity.getChannel3());
        model.setBusinessSourceId(entity.getBusinessSourceID());
        model.setBusinessSourceData(entity.getBusinessSourceData());
        model.setCardTypeId(entity.getCardTypeId());

        if (getBonus.compareTo(BigDecimal.ZERO) == 1 && entity.getBonusClearTime() != null) {
            BonusActivityRuleInfo bonusActivityRuleInfo = new BonusActivityRuleInfo();
            bonusActivityRuleInfo.setMultiple(new BigDecimal("1"));
            bonusActivityRuleInfo.setBonus(getBonus);
            bonusActivityRuleInfo.setmBonusActivityRuleId(0L);
            bonusActivityRuleInfo.setRuleName("指定积分清零时间");
            bonusActivityRuleInfo.setEnjoyAlone(false);
            bonusActivityRuleInfo.setActivityClearTimeType(ActivityClearTimeTypeEnum.FIXATIONTIMECLEAR.getCode());
            bonusActivityRuleInfo.setBonusClearTime(entity.getBonusClearTime());
            bonusActivityRuleInfo.setBonusType(1);
            bonusActivityRuleInfo.setBasicsBonus(BigDecimal.ZERO);
            bonusActivityRuleInfo.setAdditionalBonus(BigDecimal.ZERO);
            bonusActivityRuleInfo.setAdditionalGiveBonusMax(BigDecimal.ZERO);

            List<BonusActivityRuleInfo> bonusActivityRuleInfoList = new ArrayList<>();
            bonusActivityRuleInfoList.add(bonusActivityRuleInfo);
            model.setBonusActivityRuleInfoList(bonusActivityRuleInfoList);
        }

        //region 风控规则处理
        if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode()) {
            model.setAuditStatus(AuditStatusEnum.UNAUDIT.getCode());
            String riskReason = aboveLimitMsg.toString();
            if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
                String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
                riskReason = join;
            }
            model.setExceedLimitReason(riskReason);
        } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.AUDITED.getCode()) {
            var autoInc=autoIncrementBiz.getBonusHistoryAuditIndex(model.getBonusPoolId());
            model.setAuditIndex(autoInc);
            model.setAuditStatus(AuditStatusEnum.VERIFIED.getCode());
            model.setAuditRemark(riskRes.getDesc());
        }
        //endregion
        //result = bonusBiz.UpdateBonus(entity.getUserID(), project.getId(), res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : entity.getBonus(), desc, entity.getRefId(), BigDecimal.ZERO, entity.getOther(), "", false);
        result = bonusBiz.UpdateBonus(entity.getUserID(), project.getId(), updateBonus, desc, entity.getRefId(), BigDecimal.ZERO, entity.getOther(), "", false, entity.getBusinessSourceID(), entity.getBusinessSourceData(), entity.getCardTypeId(), model.getBonusAction());
        if (result.getdStatus() == 1) {
            model.setUseableBonus(result.getBonus());
            model.setMemberId(result.getMemberID());
            model.setCardNo(result.getCardNo());
            model.setMobile(result.getMobile());

            bonusHistoryUserRepository.insert(model);
            res.data.getBonus = getBonus;
            res.data.bonus = result.getBonus();
            res.data.totalBonus = result.getTotalBonus();
            //积分上限历史
            //UpdateBonusHistoryLimit(entity);
            //updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : entity.getBonus(), entity.getBonusTime(), entity.getShopID());
            updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(),riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() ? BigDecimal.ZERO : riskBonus, entity.getBonusTime(), entity.getShopID(),false,false);
            if (activeBonusRule != null) {
                //活跃积分规则匹配log
                ActiveBonusRuleHistory activeBonusRuleHistory = new ActiveBonusRuleHistory();
                activeBonusRuleHistory.setProjectId(project.getId());
                activeBonusRuleHistory.setUserId(entity.getUserID());
                activeBonusRuleHistory.setRefId(entity.getRefId());
                activeBonusRuleHistory.setBonus(activeBonusRule.getBonus());
                activeBonusRuleHistory.setActiveBonusRuleId(activeBonusRule.getId());
                activeBonusRuleHistory.setRuleName(activeBonusRule.getRuleName());
                activeBonusRuleHistory.setGroupId(project.getGroupId());
                activeBonusRuleHistory.setBonusPoolId(project.getBonusPoolId());
                activeBonusRuleHistoryRepository.insert(activeBonusRuleHistory);
            }
        } else {
            res.bizCode = result.getdStatus();
            res.msg = result.getMessage();
        }

        return res;
    }


}
