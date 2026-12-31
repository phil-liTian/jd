package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.domain.PointStatementInfo;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.dao.BonusOrderMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class BonusOrderRepository {
    @Resource
    private BonusOrderMapper bonusOrderMapper;

    /**
     * 查询用户所在某商场的使用
     *
     * @param lastExecId
     * @param bonusPoolId
     * @param projectId
     * @param userId
     * @param memberId
     * @param createTime
     * @param produceBonusType
     * @return
     */
    public List<BonusOrder> getMemberIdList(long lastExecId, long bonusPoolId, long projectId, long userId, long memberId, LocalDateTime createTime, Integer produceBonusType) {
        LambdaQueryWrapper<BonusOrder> queryWrapper = new QueryWrapper<BonusOrder>().lambda();
        queryWrapper.gt(BonusOrder::getId, lastExecId)
                .eq(BonusOrder::getBonusPoolId, bonusPoolId)
                .eq(BonusOrder::getUserId, userId)
                //.eq(BonusOrder::getMemberId, memberId)
                .eq(BonusOrder::getProduceProjectId, projectId)
                .lt(BonusOrder::getCreateTime, createTime)
                .ne(BonusOrder::getProduceBonus, 0)
                .ne(BonusOrder::getBizStatus, BizStatusEnum.DELETED.getCode())
                .eq(BonusOrder::getProduceBonusType, produceBonusType);

        queryWrapper.select(BonusOrder::getId, BonusOrder::getProduceBonus);
        List<BonusOrder> bonusOrderslist = bonusOrderMapper.selectList(queryWrapper);
        return bonusOrderslist;
    }

    public List<BonusOrder> getMemberIdReturnBonusList(long bonusPoolId, long userId, long memberId, long bonusHistoryUserId) {
        LambdaQueryWrapper<BonusOrder> queryWrapper = new QueryWrapper<BonusOrder>().lambda();
        queryWrapper.eq(BonusOrder::getBonusPoolId, bonusPoolId)
                .eq(BonusOrder::getUserId, userId)
                //.eq(BonusOrder::getMemberId, memberId)
                .ne(BonusOrder::getProduceBonus, 0)
                .eq(BonusOrder::getBonusHistoryUserId, bonusHistoryUserId)
                .eq(BonusOrder::getBizStatus, BizStatusEnum.NORMAL.getCode());
        queryWrapper.select(BonusOrder::getId,
                BonusOrder::getProduceBonus,
                BonusOrder::getProduceProjectId,
                BonusOrder::getConsumeProjectId,
                BonusOrder::getConsumeBonus,
                BonusOrder::getUserId,
                BonusOrder::getExpireTime,
                BonusOrder::getClearEndTime,
                BonusOrder::getActiveProduceBonusTime,
                BonusOrder::getBonusClearRuleVersion,
                BonusOrder::getProductBonusHistoryUserId,
                BonusOrder::getConsumeBonusAction,
                BonusOrder::getBonusClearRuleId,
                BonusOrder::getProduceBonusType);
        List<BonusOrder> bonusOrderslist = bonusOrderMapper.selectList(queryWrapper);
        return bonusOrderslist;
    }

    public void logDeleteManyAsync(long bonusPoolId, long userId) {
        bonusOrderMapper.updateBizStatusUserIDMemberId(bonusPoolId, userId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void logDeleteListAsync(Long bonusPoolId, List<Long> userIds) {
        LambdaUpdateWrapper<BonusOrder> updateWrapper = new LambdaUpdateWrapper<BonusOrder>()
                .eq(BonusOrder::getBonusPoolId, bonusPoolId)
                .in(BonusOrder::getUserId, userIds)
                .ne(BonusOrder::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(BonusOrder::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(BonusOrder::getUpdateTime, LocalDateTime.now());
        bonusOrderMapper.update(null, updateWrapper);
        //bonusOrderMapper.updateBizStatusUserIDMemberId(bonusPoolId, userId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

//    public void userOrderRemove(long bonusPoolId, long userId) {
//        String bonusOrderMemberTaskId = bonusPoolId + "_" + userId;
//        String bonusOrderLockTaskId = "BonsOrderLock_" + bonusPoolId + "_" + userId + "_0";
//        bonusOrderMapper.userOrderRemove(bonusPoolId, userId, bonusOrderMemberTaskId, bonusOrderLockTaskId, LocalDateTime.now());
//    }

    public void updateMany(List<Long> ids, Integer bizStatus, LocalDateTime updateTime, String bizDesc) {
        bonusOrderMapper.updateOneMany(ids, bizStatus, updateTime, bizDesc);
        //bonusOrderMapper.update()
    }

    public void deleteMany(long bonusPoolId, long userId, long memberId) {
        LambdaQueryWrapper<BonusOrder> queryWrapper = new QueryWrapper<BonusOrder>().lambda();
        queryWrapper.eq(BonusOrder::getBonusPoolId, bonusPoolId)
                .eq(BonusOrder::getUserId, userId);
        //.eq(BonusOrder::getMemberId, memberId);
        bonusOrderMapper.delete(queryWrapper);

    }

    public void insert(BonusOrderTask obj, LocalDateTime currentTime, ProjectExpireBonus bonuse, long projectId) {
        BonusOrder bonusOrder = new BonusOrder();
        bonusOrder.setUserId(obj.getUserId());
        bonusOrder.setCardNo(obj.getCardNo());
        bonusOrder.setUseTime(obj.getBonusTime());
        bonusOrder.setCreateTime(currentTime);
        bonusOrder.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bonusOrder.setGroupId(obj.getGroupId());
        //bonusOrder.setGroupName (obj.GroupName);
        bonusOrder.setBonusPoolId(obj.getBonusPoolId());
        //bonusOrder.setSubGroupName (obj.SubGroupName);
        bonusOrder.setMobile(obj.getMobile());
        bonusOrder.setUpdateTime(currentTime);
        bonusOrder.setProduceProjectId(projectId);
        //bonusOrder.setProduceMallName (myMall?.Name ?? "");
        bonusOrder.setProduceBonus(bonuse.getSurplusBonus());
        bonusOrder.setMemberPoolId(0L);
        bonusOrder.setProjectId(projectId);
        bonusOrder.setProduceBonusType(1);
        bonusOrder.setConsumeBonusAction(obj.getBonusAction());
        bonusOrder.setConsumeActionName(obj.getActionName());
        bonusOrder.setConsumeBonus(obj.getBonus());
        bonusOrder.setConsumeProjectId(obj.getProjectId());
        //bonusOrder.setConsumeProjectName (obj.MallName);
        bonusOrder.setBonusHistoryUserId(obj.getBonusHistoryUserId());
        bonusOrder.setMemberId(0L);
        bonusOrder.setBizDesc(obj.getBizDesc());
        bonusOrder.setBonusClearRuleVersion(bonuse.getBonusClearRuleVersion());
        bonusOrder.setBonusClearRuleId(bonuse.getBonusClearRuleId());
        bonusOrder.setExpireTime(bonuse.getExpireTime());
        bonusOrder.setClearEndTime(bonuse.getClearEndTime());
        bonusOrder.setCreaterId(0L);
        bonusOrder.setUpdaterId(0L);
        try {
            bonusOrderMapper.insert(bonusOrder);

        } catch (Exception ex) {
            String em = ex.getMessage();
        }
    }

    public void insert(BonusOrderTask obj, LocalDateTime currentTime, ActiveProduceBonus bonuse, long projectId) {
        BonusOrder bonusOrder = new BonusOrder();
        bonusOrder.setUserId(obj.getUserId());
        bonusOrder.setCardNo(obj.getCardNo());
        bonusOrder.setUseTime(obj.getBonusTime());
        bonusOrder.setCreateTime(currentTime);
        bonusOrder.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bonusOrder.setGroupId(obj.getGroupId());
        bonusOrder.setMemberPoolId(0L);
        //bonusOrder.setGroupName ( obj.GroupName);
        bonusOrder.setBonusPoolId(obj.getBonusPoolId());
        //bonusOrder.setSubGroupName ( obj.SubGroupName);
        bonusOrder.setMobile(obj.getMobile());
        bonusOrder.setUpdateTime(currentTime);
        bonusOrder.setProjectId(projectId);
        //bonusOrder.setProduceMallName ( myMall?.Name ?? "");
        bonusOrder.setProduceBonus(bonuse.getSurplusBonus());
        bonusOrder.setProduceProjectId(projectId);
        bonusOrder.setProductBonusHistoryUserId(bonuse.getBonusHistoryUserId());
        bonusOrder.setProduceBonusType(2);
        bonusOrder.setConsumeBonusAction(obj.getBonusAction());
        bonusOrder.setConsumeActionName(obj.getActionName());
        bonusOrder.setConsumeBonus(obj.getBonus());
        bonusOrder.setConsumeProjectId(obj.getProjectId());
        //bonusOrder.setConsumepro ( obj.MallName);
        bonusOrder.setBonusHistoryUserId(obj.getBonusHistoryUserId());
        bonusOrder.setMemberId(0L);
        bonusOrder.setBizDesc(obj.getBizDesc());
        bonusOrder.setActiveProduceBonusTime(bonuse.getBonusTime());
        bonusOrder.setExpireTime(bonuse.getExpireTime());
        bonusOrder.setProduceBonusAction(bonuse.getBonusAction());
        bonusOrderMapper.insert(bonusOrder);
    }

    public void insertBonusClear(BonusOrderTask obj, LocalDateTime currentTime, int produceBonusType) {
        BonusOrder bonusOrder = new BonusOrder();
        bonusOrder.setUserId(obj.getUserId());
        bonusOrder.setCardNo(obj.getCardNo());
        bonusOrder.setUseTime(obj.getBonusTime());
        bonusOrder.setCreateTime(currentTime);
        bonusOrder.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bonusOrder.setGroupId(obj.getGroupId());
        //bonusOrder.setGroupName (obj.GroupName);
        bonusOrder.setBonusPoolId(obj.getBonusPoolId());
        //bonusOrder.setbo (obj.SubGroupName);
        bonusOrder.setMobile(obj.getMobile());
        bonusOrder.setUpdateTime(currentTime);
        //bonusOrder.setProducePro (obj.MallName);
        bonusOrder.setProduceBonus(obj.getBonus());
        bonusOrder.setProduceProjectId(obj.getProjectId());
        bonusOrder.setProduceBonusType(produceBonusType);
        bonusOrder.setConsumeBonusAction(obj.getBonusAction());
        bonusOrder.setConsumeActionName(obj.getActionName());
        bonusOrder.setConsumeBonus(obj.getBonus());
        bonusOrder.setConsumeProjectId(obj.getProjectId());
        bonusOrder.setMemberPoolId(0L);
        //bonusOrder.setConsumeMallName (obj.MallName);
        bonusOrder.setBonusHistoryUserId(obj.getBonusHistoryUserId());
        bonusOrder.setMemberId(0L);
        bonusOrder.setBizDesc(obj.getBizDesc());
        bonusOrder.setProjectId(0L);
        bonusOrderMapper.insert(bonusOrder);
    }


    public List<PointStatementInfo> selectBasicExportList(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return bonusOrderMapper.selectBasicExportList(bonusPoolId, beginTime, endTime);
    }

    public List<PointCollectInfo> selectActiveBonusList(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return bonusOrderMapper.selectActiveBonusList(bonusPoolId, beginTime, endTime);
    }

    public List<PointCollectInfo> selectUsedAndClearingBonusList(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return bonusOrderMapper.selectUsedAndClearingBonusList(bonusPoolId, beginTime, endTime);
    }
}
