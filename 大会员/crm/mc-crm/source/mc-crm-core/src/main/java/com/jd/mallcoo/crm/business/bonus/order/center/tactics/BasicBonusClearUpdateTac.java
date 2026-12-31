package com.jd.mallcoo.crm.business.bonus.order.center.tactics;

import com.jd.mallcoo.crm.business.bonus.order.center.AbstractBonusOrderTacticSuper;
import com.jd.mallcoo.crm.domain.UserProjectEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class BasicBonusClearUpdateTac extends AbstractBonusOrderTacticSuper {
    @Override
    public BizResult handling(BonusOrderTask obj,long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        BizResult res = new BizResult();

        //region 参数判断

        if (obj.getTaskType() != BonusOrderTaskTypeEnum.BASICBONUSCLEARUPDATE.getCode()) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;
        }

        //endregion

        BusinessPool businessPool = businessPoolRepository.SelectOne(obj.getBonusPoolId());
        if (businessPool == null) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;
        }

        var myMallList = projectRepository.getProjectList(obj.getBonusPoolId());
        if (CollectionUtils.isEmpty(myMallList)) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;
        }

        removeProjectExpireBonus(obj.getBonusPoolId());
        //重新生成基础清零积分
        try {
            useMallCardBonus(obj.getBonusPoolId(), businessPool.getGroupId());
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
        //清除基础积分清理计划更改是否需要重算清零积分任务
        bonusOrderLockBusiness.removeBonusClearUpdateTas(obj.getBonusPoolId().toString());
        return res;
    }

    //region 重新生成基础清零积分

    /**
     * 重新生成基础清零积分
     */
    private void useMallCardBonus(long bonusPoolId, Long groupId) throws InterruptedException {
        long lastExecId = userRepository.minId(groupId);
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = userRepository.maxId(groupId);
        while (true) {
            //List<MemberProjectEntity> listMallCard = memberRepository.getMemberProjectJoin(lastExecId, bonusPoolId);
            List<UserProjectEntity> listMallCard = userRepository.getUserProjectJoin(lastExecId, (lastExecId + 1000), bonusPoolId);
//            if (listMallCard == null || listMallCard.size() == 0 || bonusOrderLockBusiness.isOrderTaskStop()) {
//                break;
//            }
            if (!CollectionUtils.isEmpty(listMallCard)) {
                List<BonusOrderUserBackroll> listBonusOrderUserBackroll = new ArrayList<>();
                for (var mallcard : listMallCard) {
                    BonusOrderUserBackroll bonusOrderUserBackroll = new BonusOrderUserBackroll();
                    bonusOrderUserBackroll.setProjectId(mallcard.getProjectId());
                    bonusOrderUserBackroll.setGroupId(mallcard.getGroupId());
                    bonusOrderUserBackroll.setBonusPoolId(mallcard.getBonusPoolId());
                    bonusOrderUserBackroll.setUserId(mallcard.getId());
                    bonusOrderUserBackroll.setMemberId(0L);
                    bonusOrderUserBackroll.setMemberPoolId(mallcard.getMemberPoolId());
                    bonusOrderUserBackroll.setPjName("");
                    bonusOrderUserBackroll.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    //bonusOrderUserBackrollRepository.insert(bonusOrderUserBackroll);
                    listBonusOrderUserBackroll.add(bonusOrderUserBackroll);
                }
                bonusOrderUserBackrollRepository.saveBatch(listBonusOrderUserBackroll);
                Thread.sleep(100);
            }

            //lastExecId = listMallCard.get(listMallCard.size() - 1).getId();
            lastExecId = lastExecId + 1000;
            if (lastExecId >= maxExecId + 3000) {
                break;
            }
        }
    }

    //endregion


    private void removeProjectExpireBonus(long bonusPoolId) {
        try {
            long lastExecId = projectExpireBonusRepository.minId(bonusPoolId);
            if (lastExecId > 0) {
                lastExecId = lastExecId - 1;
            }
            long maxExecId = projectExpireBonusRepository.maxId(bonusPoolId);

            while (true) {
//                var mallCardList = projectExpireBonusRepository.getProjectExpireBonusListIds(bonusPoolId, lastExecId, lastExecId + 1000);
//                if (!CollectionUtils.isEmpty(mallCardList)) {
//                    List<Long> ids = mallCardList.stream().map(m -> m.getId()).collect(Collectors.toList());
//                    projectExpireBonusRepository.logDeleteManyAsync(ids);
//                }
                projectExpireBonusRepository.logDeleteStartIdEndId(bonusPoolId, lastExecId, (lastExecId + 1000));
                Thread.sleep(100);
                lastExecId = lastExecId + 1000;
                if (lastExecId >= maxExecId) {
                    break;
                }
            }
        } catch (Exception ex) {

        }
    }
}
