package com.jd.mallcoo.crm.business;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.domain.BonusUpdateEntity;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.crm.pojo.BonusConfig;
import com.jd.mallcoo.crm.repository.BonusConfigRepository;
import com.jd.mallcoo.crm.repository.BonusRepository;
import com.jd.mallcoo.crm.repository.MemberRepository;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Service
public class BonusBiz {
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private MessageKeeperContext messageKeeperContext;
    @Autowired
    private BonusBiz self;
    @Autowired
    private BonusConfigRepository bonusConfigRepository;

    public BonusUpdateEntity UpdateBonus(long userId, long projectId, BigDecimal bonus, String reason, String refId,
                                         BigDecimal cost, String other, String shopName, Boolean isRollback,
                                         String businessSourceId, String businessSourceData, Long cardTypeId, int bonusAction) {
        BonusUpdateEntity entity = new BonusUpdateEntity();
        var project = projectRepository.selectById(projectId);
        if (project == null) {
            entity.setdStatus(BizCodeEnum.PROJECT_NOT_NORMAL.getCode());
            entity.setMessage(BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
            return entity;
        }
        var userBonus = bonusRepository.getUserBonus(project.getBonusPoolId(), userId);
        if (userBonus == null) {
            userBonus = new Bonus();
            userBonus.setGroupId(project.getGroupId());
            userBonus.setBonusPoolId(project.getBonusPoolId());
            userBonus.setUserId(userId);
            userBonus.setBonus(BigDecimal.ZERO);
            bonusRepository.addOne(userBonus);
        }
        var member = memberRepository.selectByMemberPoolIdAndUserId(project.getMemberPoolId(), userId);
        if (member == null) {
            entity.setdStatus(MemberCodeEnum.MEMBER_NOT_EXIST.getCode());
            entity.setMessage(MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
            return entity;
        }
        entity.setMemberID(member.getId());
        entity.setCardNo(member.getCardNo());
        entity.setMobile(member.getMobile());
        entity.setBonus(userBonus.getBonus());

        int m = bonus.compareTo(BigDecimal.ZERO);
        //等于0
        if (m == 0) {
            return entity;
        }
        Bonus resUpdate = null;
        boolean isTotalBonus;
        //大于0
        if (m > 0) {
            //退还积分不统计总积分
            isTotalBonus = !isRollback;
            //if (isRollback) {
            //    resUpdate = self.updateBonusEntity(userBonus.getId(), bonus, false);
            //} else {
            //    resUpdate = self.updateBonusEntity(userBonus.getId(), bonus, true);
            //}
            //if (resUpdate != null) {
            //    entity.setBonus(resUpdate.getBonus());
            //    entity.setTotalBonus(resUpdate.getTotalBonus());
            //
            //    //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(member);
            //    messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_UPDATE_EVENT)
            //            .save(MessageBuilder.buildBonusChangeEvent(project.getGroupId(), projectId, userId, refId,
            //                    BonusActionEnum.OTHERS, LocalDateTime.now(), reason, bonus, resUpdate.getBonus(),
            //                    businessSourceId, businessSourceData, cardTypeId));
            //}
        }
        //小于0
        else {
            isTotalBonus = isRollback;
            //if (isRollback) {
            //    resUpdate = self.updateBonusEntity(userBonus.getId(), bonus, true);
            //} else {
            //    resUpdate = self.updateBonusEntity(userBonus.getId(), bonus, false);
            //}
            //if (resUpdate != null) {
            //    entity.setBonus(resUpdate.getBonus());
            //    entity.setTotalBonus(resUpdate.getTotalBonus());
            //
            //    //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(member);
            //    messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_UPDATE_EVENT)
            //            .save(MessageBuilder.buildBonusChangeEvent(project.getGroupId(), projectId, userId, refId,
            //                    BonusActionEnum.OTHERS, LocalDateTime.now(), reason, bonus, resUpdate.getBonus(),
            //                    businessSourceId, businessSourceData, cardTypeId));
            //}
        }

        resUpdate = self.updateBonusEntity(userBonus.getId(), bonus, isTotalBonus, project.getBonusPoolId());
        if (resUpdate != null) {
            entity.setBonus(resUpdate.getBonus());
            entity.setTotalBonus(resUpdate.getTotalBonus());

            //非消费积分操作，才发送该事件
            if (bonusAction != BonusActionEnum.COST.getCode()) {
                messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_EVENT)
                        .save(MessageBuilder.buildBonusChangeEvent(project.getGroupId(), projectId, userId, refId,
                                bonusAction, LocalDateTime.now(), reason, bonus, resUpdate.getBonus(),
                                businessSourceId, businessSourceData, cardTypeId));
            }
        } else {
            entity.setdStatus(BonusBizCodeEnum.BONUS_LESS_ERROR.getCode());
            entity.setMessage(BonusBizCodeEnum.BONUS_LESS_ERROR.getDesc());
            return entity;
        }
        return entity;
    }

    public Bonus updateBonusEntity(long bonusId, BigDecimal bonus, boolean isTotalBonus, long bonusPoolId) {
        var bonusEntity = bonusRepository.getBonusById(bonusId);
        var oldBonus = bonusEntity.getBonus();

        BigDecimal lowerLimit = BigDecimal.ZERO;
        if (bonus.compareTo(BigDecimal.ZERO) < 0) {
            BonusConfig bonusConfig = bonusConfigRepository.GetBonusConfig(bonusPoolId);
            if (bonusConfig != null && bonusConfig.isBonusLowerLimitSwitch()) {
                lowerLimit = BigDecimal.valueOf(bonusConfig.getBonusLowerLimit());
            }
            if (oldBonus.add(bonus).compareTo(lowerLimit) == -1) {
                return null;
            }
        }

        var newBonus = oldBonus.add(bonus);
        bonusEntity.setBonus(newBonus);
        bonusEntity.setUpdateTime(LocalDateTime.now());
        int res = 0;
        if (isTotalBonus) {
            var oldTotalBonus = bonusEntity.getTotalBonus();
            var newTotalBonus = oldTotalBonus.add(bonus);
            bonusEntity.setTotalBonus(newTotalBonus);
            res = bonusRepository.updateBonusAndTotalBonus(bonusId, bonus, bonus,lowerLimit);
        } else {
            res = bonusRepository.updateBonus(bonusId, bonus,lowerLimit);
        }
        //var res = bonusRepository.updateBonusById(bonusEntity);

        if(res==0)
        {
            return null;
        }

        return bonusEntity;
    }
}
