package com.jd.mallcoo.crm.business.bonus.clear.center;

import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.BonusClearDetails;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.UUID;

@Component
public abstract class BonusClearTacticSuper {

    //region 仓储
    @Resource
    protected ProjectRepository projectRepository;
    @Resource
    protected MemberRepository memberRepository;
    @Resource
    protected BonusOrderLockBusiness bonusOrderLockBusiness;
    @Resource
    protected ProjectExpireBonusRepository projectExpireBonusRepository;
    @Resource
    protected ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    protected BonusRepository bonusRepository;
    @Resource
    protected BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    protected BonusOrderTaskRepository bonusOrderTaskRepository;
    @Resource
    protected BonusOrderMemberTaskRepository bonusOrderMemberTaskRepository;
    @Resource
    protected MessageKeeperContext messageKeeperContext;
    @Resource
    protected BonusClearDetailsRepository bonusClearDetailsRepository;

    //endregion

    //region 执行清零任务

    /**
     * 执行清零任务
     *
     * @param obj
     * @param bonusClearInform
     * @return
     */
    public abstract BizResult handling(BonusOrderTask obj, BonusClearRemindInform bonusClearInform);

    //endregion

    //region setBonusHistoryUser
    protected BonusHistoryUser setBonusHistoryUser(BonusOrderTask obj, BigDecimal bonusClear, LocalDateTime currentTime, MemberEntity mallCard,String bhuDesc) {
        var bonusHistoryUserInsert = new BonusHistoryUser();
        bonusHistoryUserInsert.setMemberPoolId(mallCard.getMemberPoolId());
        bonusHistoryUserInsert.setActionName("积分清零");
        bonusHistoryUserInsert.setBonusAction(BonusActionEnum.BONUS_CLEAR_REDU.getCode());
        bonusHistoryUserInsert.setBonusTime(obj.getCalculateTime());
        bonusHistoryUserInsert.setBonus(new BigDecimal("-" + bonusClear.toString()));
        bonusHistoryUserInsert.setDesiredBonus(bonusHistoryUserInsert.getBonus());
        bonusHistoryUserInsert.setCalculateTime(obj.getCalculateTime());
        bonusHistoryUserInsert.setCardNo(mallCard.getCardNo());
        bonusHistoryUserInsert.setCreateTime(currentTime);
        bonusHistoryUserInsert.setUpdateTime(currentTime);
        bonusHistoryUserInsert.setUserId(mallCard.getUserId());
        bonusHistoryUserInsert.setUseableBonus(mallCard.getBonus().subtract(bonusClear));
        bonusHistoryUserInsert.setMemberId(mallCard.getId());
        bonusHistoryUserInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bonusHistoryUserInsert.setGroupId(obj.getGroupId());

        bonusHistoryUserInsert.setBonusPoolId(obj.getBonusPoolId());
        bonusHistoryUserInsert.setProjectId(0L);
        bonusHistoryUserInsert.setOther("BonusOrderClear");
        bonusHistoryUserInsert.setMobile(mallCard.getMobile());
        bonusHistoryUserInsert.setRealBonus(new BigDecimal("-" + bonusClear.toString()));
        bonusHistoryUserInsert.setIsReturnBonus(0);
        bonusHistoryUserInsert.setBhuDesc(bhuDesc);
        bonusHistoryUserInsert.setRefid("BonusClear_" + UUID.randomUUID().toString().replace("-", ""));
        bonusHistoryUserInsert.setCardTypeId(mallCard.getMemberCardConfigId());

        return bonusHistoryUserInsert;
    }
    //endregion

    //region setBonusOrderTask
    protected BonusOrderTask setBonusOrderTask(BonusOrderTask obj, BigDecimal bonus, long projectId,long memberId, BonusHistoryUser bonusHistoryUserInsert, BonusOrderTaskTypeEnum taskType, LocalDateTime bonusExpireTime) {

        BonusOrderTask bonusOrderTaskObj = new BonusOrderTask();
        bonusOrderTaskObj.setBonusPoolId(bonusHistoryUserInsert.getBonusPoolId());
        //bonusOrderTaskObj.setProjectId (mallExpireBonuse.getProjectId());
        bonusOrderTaskObj.setProjectId(projectId);
        bonusOrderTaskObj.setBonusTime(bonusHistoryUserInsert.getBonusTime());
        bonusOrderTaskObj.setBonus(bonus);
        //(new BigDecimal("-"+mallExpireBonuse.getSurplusBonus().toString()));
        //bonusOrderTaskObj.setTaskType (BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode());
        bonusOrderTaskObj.setTaskType(taskType.getCode());
        bonusOrderTaskObj.setUserId(bonusHistoryUserInsert.getUserId());
        bonusOrderTaskObj.setBonusAction(bonusHistoryUserInsert.getBonusAction());
        bonusOrderTaskObj.setActionName("");//(bonusHistoryUserInsert.getActionName());
        bonusOrderTaskObj.setBonusHistoryUserId(bonusHistoryUserInsert.getId());
        bonusOrderTaskObj.setUsableBonus(bonusHistoryUserInsert.getUseableBonus());
        bonusOrderTaskObj.setMobile(bonusHistoryUserInsert.getMobile());
        bonusOrderTaskObj.setCardNo(bonusHistoryUserInsert.getCardNo());
        bonusOrderTaskObj.setBizDesc("");//(bonusHistoryUserInsert.getBhuDesc());
        bonusOrderTaskObj.setGroupId(bonusHistoryUserInsert.getGroupId());
        bonusOrderTaskObj.setMemberId(memberId);
        bonusOrderTaskObj.setCreateTime(bonusHistoryUserInsert.getCreateTime());
        bonusOrderTaskObj.setCalculateTime(bonusHistoryUserInsert.getCalculateTime());
        bonusOrderTaskObj.setUpdateTime(LocalDateTime.now());
        bonusOrderTaskObj.setIsUserBackroll(0);
        bonusOrderTaskObj.setReturnBonusHistoryUserId(0L);
        bonusOrderTaskObj.setIsReturnAccomplish(0);
        bonusOrderTaskObj.setIsReturnBonus(0);

        if (taskType == BonusOrderTaskTypeEnum.BASICBONUSCLEAR) {
            bonusOrderTaskObj.setBonusClearRuleId(obj.getBonusClearRuleId());
        }

        bonusOrderTaskObj.setBonusExpireTime(bonusExpireTime);
        return bonusOrderTaskObj;
    }
    //endregion


    //@Transactional(rollbackFor = Exception.class)
    protected void SaveBonusHistoryUser(BonusHistoryUser bonusHistoryUserInsert, Map<Long, BigDecimal> projectClearDetail) {
        bonusHistoryUserRepository.insert(bonusHistoryUserInsert);

        if (projectClearDetail.size() > 0) {

            List<BonusClearDetails> bonusClearDetailsList = new ArrayList<>();
            for (var keyValue : projectClearDetail.entrySet()) {
                BonusClearDetails bonusClearDetails = new BonusClearDetails();
                bonusClearDetails.setBhuId(bonusHistoryUserInsert.getId());
                bonusClearDetails.setGroupId(bonusHistoryUserInsert.getGroupId());
                bonusClearDetails.setBonusPoolId(bonusHistoryUserInsert.getBonusPoolId());
                bonusClearDetails.setProjectId(keyValue.getKey());
                bonusClearDetails.setClearBonus(new BigDecimal("-" + keyValue.getValue().toString()));
                bonusClearDetails.setUserId(bonusHistoryUserInsert.getUserId());
                bonusClearDetails.setBonusTime(bonusHistoryUserInsert.getBonusTime());
                bonusClearDetails.setRefId(bonusHistoryUserInsert.getRefid());
                //bonusClearDetails.setCreaterId(bonusHistoryUserInsert.getCreaterId());
                //bonusClearDetails.setCreater(bonusHistoryUserInsert.getCreater());
                bonusClearDetails.setCreateTime(bonusClearDetails.getCreateTime());
                //bonusClearDetails.setUpdaterId();
                //bonusClearDetails.setUpdater();
                bonusClearDetails.setUpdateTime(bonusClearDetails.getUpdateTime());
                bonusClearDetails.setBizStatus(BizStatusEnum.NORMAL.getCode());
                //bonusClearDetails.setIsDelete();
                //bonusClearDetails.setBizLogTraceId();
                //bonusClearDetails.setImportId("");
                bonusClearDetailsList.add(bonusClearDetails);
            }
            bonusClearDetailsRepository.saveBatch(bonusClearDetailsList);
        }
    }

}
