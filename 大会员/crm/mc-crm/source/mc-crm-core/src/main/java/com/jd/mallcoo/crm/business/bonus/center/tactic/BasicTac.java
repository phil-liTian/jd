package com.jd.mallcoo.crm.business.bonus.center.tactic;

import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.crm.business.BonusBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.client.vo.RiskCheckResult;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.BonusUpdateEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.openapi.contract.RiskCheckRequest;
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
import java.util.List;


@Component
@Scope("prototype")
public class BasicTac extends BonusTacticSuper {
    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private BonusActionStatRepository bonusActionStatRepo;
    @Autowired
    private BonusBiz bonusBiz;
    @Autowired
    private AutoIncrementBiz autoIncrementBiz;

    @Override
    @BizLock(nameTemplate = {"entity.projectID", "entity.userID", "entity.refId", "entity.BonusAction"})
    public BizResult<ModifyMemberBonusDTO> Handling(BonusCenterEntity entity) {

        BizResult<ModifyMemberBonusDTO> res = new BizResult<>();
        res.data = new ModifyMemberBonusDTO();
        res.data.cardTypeId = entity.getCardTypeId();
        var bonusConfig = bonusConfigRepository.GetBonusConfig(entity.getBonusPoolID());
        var member = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());

        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        var memberBonus = bonusRepository.getBonus(entity.getGroupID(), entity.getBonusPoolID(), entity.getUserID());
        res.data.cardNO = member.getCardNo();
        res.data.mobile = member.getMobile();
        //判断操作是否重复提交
        var bonushistory = bonusHistoryUserRepository.getByUserIDAndRefIDAndBonusAction(entity.getProjectID(), entity.getUserID(), entity.getRefId(), entity.getBonusAction());
        if (bonushistory != null) {
            //重复提交返回正确消息，但不走后续逻辑
            res.bizCode = -2;
            res.msg = "重复提交";
            res.data.getBonus = bonushistory.getBonus();
            res.data.bonus = memberBonus != null ? memberBonus.getBonus() : BigDecimal.ZERO;
            res.data.totalBonus = memberBonus != null ? memberBonus.getTotalBonus() : BigDecimal.ZERO;
            return res;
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
            res.msg = "操作失败，" + riskRes.getDesc();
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
            res.msg = "操作成功，风控异常需要审核";//RiskCodeEnum.RISK_WAIT_VERIFY_LIST.getDesc();
        }
        //endregion

        var project = projectRepository.selectById(entity.getProjectID());
        var desc = StringUtils.isEmpty(entity.getReason()) ? entity.getBonusAction().getDesc() : entity.getReason();
        //更改积分
        BigDecimal getBonus = entity.getBonus();
        BonusUpdateEntity result = new BonusUpdateEntity();
        var model = new BonusHistoryUser();
        model.setMemberPoolId(member.getMemberPoolId());
        model.setProjectId(entity.getProjectID());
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
        model.setUpdateTime(LocalDateTime.now());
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
            //updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : entity.getBonus(), entity.getBonusTime(), entity.getShopID());
            updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() ? BigDecimal.ZERO : riskBonus, entity.getBonusTime(), entity.getShopID(),false,false);
        }
        else {
            res.bizCode = result.getdStatus();
            res.msg = result.getMessage();
        }
//        res.bizCode = result.getdStatus();
//        res.msg = result.getMessage();
        return res;
    }
}
