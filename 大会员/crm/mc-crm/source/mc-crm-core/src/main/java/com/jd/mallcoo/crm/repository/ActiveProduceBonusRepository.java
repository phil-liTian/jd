package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.common.utils.tuple.TupleUtil;
import com.jd.mallcoo.crm.common.utils.tuple.center.TwoTuple;
import com.jd.mallcoo.crm.domain.ExpiryBonus;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.domain.SurplusBonus;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.dao.ActiveProduceBonusMapper;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class ActiveProduceBonusRepository {
    @Resource
    private ActiveProduceBonusMapper activeProduceBonusMapper;

    public ActiveProduceBonus getOneByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId) {
        QueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                //.eq(ActiveProduceBonus::getMemberId, memberId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ActiveProduceBonus::getExpireTime)
                .select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getExpireTime)
                .last("limit 1");
        return activeProduceBonusMapper.selectOne(queryWrapper);
    }

    public List<ActiveProduceBonus> getListByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId, LocalDateTime myActiveExpireTime) {
        QueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                //.eq(ActiveProduceBonus::getMemberId, memberId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getExpireTime, myActiveExpireTime)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ActiveProduceBonus::getExpireTime)
                .select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getExpireTime);
        return activeProduceBonusMapper.selectList(queryWrapper);
    }

    /**
     * 积分订单化使用，查询个人的活动积分
     *
     * @param lastExecId
     * @param bonusPoolId
     * @param projectId
     * @param userId
     * @param memberId
     * @return
     */
    public List<ActiveProduceBonus> getMemberIdList(long lastExecId, long bonusPoolId, long projectId, long userId, long memberId) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.gt(ActiveProduceBonus::getId, lastExecId)
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getProjectId, projectId)
                //.eq(ActiveProduceBonus::getMemberId, memberId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .lt(ActiveProduceBonus::getBonus, 0);


        queryWrapper.select(ActiveProduceBonus::getId, ActiveProduceBonus::getSurplusBonus);

        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }

    public ActiveProduceBonus getMemberIdOne(long bonusPoolId, long projectId, long userId, LocalDateTime expireTime, BigDecimal surplusBonus) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getProjectId, projectId)
                //.eq(ActiveProduceBonus::getMemberId, memberId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ActiveProduceBonus::getSurplusBonus, surplusBonus)
                .eq(ActiveProduceBonus::getExpireTime, expireTime);

        queryWrapper.select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getId).last("limit 1");

        ActiveProduceBonus obj = activeProduceBonusMapper.selectOne(queryWrapper);
        return obj;
    }


    public List<ActiveProduceBonus> getMemberPageList(int pageIndex, int pageSize, Long bonusPoolId, Long userId, LocalDateTime startTime,
                                                      LocalDateTime endTime, boolean isEq, long bonusHistoryId, boolean isEqProjectId, long projectID) {
        Page<ActiveProduceBonus> page = new Page<>(pageIndex, pageSize);
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                //.eq(ActiveProduceBonus::getMemberId, memberId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId);
        if (startTime != null) {
            queryWrapper.gt(ActiveProduceBonus::getExpireTime, startTime);
        }
        if (endTime != null) {
            queryWrapper.le(ActiveProduceBonus::getExpireTime, endTime);
        }
        if (bonusHistoryId != 0) {
            if (isEq) {
                queryWrapper.eq(ActiveProduceBonus::getBonusHistoryUserId, bonusHistoryId);
            } else {
                queryWrapper.ne(ActiveProduceBonus::getBonusHistoryUserId, bonusHistoryId);
            }
        }
        if (projectID != 0) {
            if (isEqProjectId) {
                queryWrapper.eq(ActiveProduceBonus::getProjectId, projectID);
            } else {
                queryWrapper.ne(ActiveProduceBonus::getProjectId, projectID);
            }
        }

        queryWrapper.orderByAsc(ActiveProduceBonus::getExpireTime);
        var listpage = activeProduceBonusMapper.selectPage(page, queryWrapper);
        List<ActiveProduceBonus> list = listpage.getRecords();
        return list;
    }

    public void updateById(Long id, BigDecimal surplusBonus, LocalDateTime currentTime) {
        ActiveProduceBonus update = new ActiveProduceBonus();
        update.setId(id);
        update.setSurplusBonus(surplusBonus);
        update.setUpdateTime(currentTime);
        activeProduceBonusMapper.updateById(update);
    }

    /**
     * 查询会员清零积分列表
     *
     * @param bonusPoolId
     * @param userId
     * @param expireTime
     * @return
     */
    public List<ActiveProduceBonus> getMemberClearList(long bonusPoolId, long userId, LocalDateTime expireTime) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                //.eq(ActiveProduceBonus::getMemberId, memberId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .le(ActiveProduceBonus::getExpireTime, expireTime);
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }

    public void deleteManyAsync(List<Long> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        activeProduceBonusMapper.deleteBatchIds(ids);
    }

    public void logDeleteManyAsync(List<Long> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        activeProduceBonusMapper.updateBizStatusIds(ids, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void deleteById(long id) {
        activeProduceBonusMapper.deleteById(id);
    }

    public void logDeleteById(long id) {
        activeProduceBonusMapper.updateBizStatusId(id, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void deleteManyAsync(long bonusPoolId, long userId, long memberId) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getMemberId, memberId);
        activeProduceBonusMapper.delete(queryWrapper);
    }

    public void logDeleteManyAsync(long bonusPoolId, long userId) {
        activeProduceBonusMapper.updateBizStatusUserIDMemberId(bonusPoolId, userId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }
    public void logDeleteListAsync(Long bonusPoolId, List<Long> userIds) {
        if (CollectionUtils.isEmpty(userIds)) {
            return;
        }
        LambdaUpdateWrapper<ActiveProduceBonus> updateWrapper = new LambdaUpdateWrapper<ActiveProduceBonus>()
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .in(ActiveProduceBonus::getUserId, userIds)
                .ne(ActiveProduceBonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(ActiveProduceBonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(ActiveProduceBonus::getUpdateTime, LocalDateTime.now());
        activeProduceBonusMapper.update(null, updateWrapper);
        //bonusOrderMapper.updateBizStatusUserIDMemberId(bonusPoolId, userId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());

    }

    public void insert(BonusOrder bonusOrder, BonusOrderTask obj, LocalDateTime currentTime) {
        ActiveProduceBonus insertpb = new ActiveProduceBonus();
        insertpb.setBonus(bonusOrder.getProduceBonus());
        insertpb.setSurplusBonus(bonusOrder.getProduceBonus());
        insertpb.setBizStatus(BizStatusEnum.NORMAL.getCode());
        insertpb.setBonusAction(bonusOrder.getProduceBonusAction());
        insertpb.setActionName("消费积分");
        insertpb.setBonusTime(bonusOrder.getActiveProduceBonusTime() == null ? LocalDateTime.now() : bonusOrder.getActiveProduceBonusTime());
        insertpb.setExpireTime(bonusOrder.getExpireTime() == null ? LocalDateTime.now() : bonusOrder.getExpireTime());
        insertpb.setBonusHistoryUserId(bonusOrder.getProductBonusHistoryUserId());
        insertpb.setCardNo(obj.getCardNo());
        insertpb.setCreateTime(currentTime);
        insertpb.setUserId(obj.getUserId());
        insertpb.setMemberId(obj.getMemberId());

        insertpb.setGroupId(obj.getGroupId());
        insertpb.setBonusPoolId(obj.getBonusPoolId());

        insertpb.setProjectId(bonusOrder.getProduceProjectId());

        insertpb.setMobile(obj.getMobile());
        insertpb.setBizDesc(obj.getBizDesc());
        insertpb.setUpdateTime(currentTime);
        activeProduceBonusMapper.insert(insertpb);
    }

    public void insert(BonusOrderTask obj, LocalDateTime currentTime) {
        ActiveProduceBonus activeProduceBonus = new ActiveProduceBonus();
        activeProduceBonus.setBonus(obj.getBonus());
        activeProduceBonus.setSurplusBonus(obj.getBonus());
        activeProduceBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
        activeProduceBonus.setBonusAction(obj.getBonusAction());
        activeProduceBonus.setActionName(obj.getActionName());
        activeProduceBonus.setBonusPoolName("");
        activeProduceBonus.setGroupName("");
        activeProduceBonus.setProjectName("");
        activeProduceBonus.setBonusTime(obj.getBonusTime());
        activeProduceBonus.setExpireTime(obj.getBonusExpireTime());
        activeProduceBonus.setBonusHistoryUserId(obj.getBonusHistoryUserId());
        activeProduceBonus.setCardNo(obj.getCardNo());
        activeProduceBonus.setCreateTime(currentTime);
        activeProduceBonus.setUserId(obj.getUserId());
        activeProduceBonus.setMemberId(obj.getMemberId());
        activeProduceBonus.setGroupId(obj.getGroupId());
        activeProduceBonus.setBonusPoolId(obj.getBonusPoolId());
        activeProduceBonus.setProjectId(obj.getProjectId());
        activeProduceBonus.setMobile(obj.getMobile());
        activeProduceBonus.setBizDesc(obj.getBizDesc());
        activeProduceBonus.setUpdateTime(currentTime);
        activeProduceBonusMapper.insert(activeProduceBonus);
    }

    public Long minId(Long bonusPoolId) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.gt(ActiveProduceBonus::getId, 0);
        if (bonusPoolId != null) {
            queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId);
        }
        queryWrapper.orderByAsc(ActiveProduceBonus::getId);
//        Page<ActiveProduceBonus> page = new Page<>(1, 1);
//        Page<ActiveProduceBonus> memberPreDePage = activeProduceBonusMapper.selectPage(page, queryWrapper);
//        List<ActiveProduceBonus> records = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<ActiveProduceBonus> records = activeProduceBonusMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(records)) {
            return Long.valueOf(0);
        }
        return records.get(0).getId();
    }

    public Long maxId(Long bonusPoolId) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.gt(ActiveProduceBonus::getId, 0);
        if (bonusPoolId != null) {
            queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId);
        }
        queryWrapper.orderByDesc(ActiveProduceBonus::getId);
//        Page<ActiveProduceBonus> page = new Page<>(1, 1);
//        Page<ActiveProduceBonus> memberPreDePage = activeProduceBonusMapper.selectPage(page, queryWrapper);
//        List<ActiveProduceBonus> records = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<ActiveProduceBonus> records = activeProduceBonusMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(records)) {
            return Long.valueOf(0);
        }
        return records.get(0).getId();
    }

    public Long minId() {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.gt(ActiveProduceBonus::getId, 0);
        queryWrapper.orderByAsc(ActiveProduceBonus::getId);
//        Page<ActiveProduceBonus> page = new Page<>(1, 1);
//        Page<ActiveProduceBonus> memberPreDePage = activeProduceBonusMapper.selectPage(page, queryWrapper);
//        List<ActiveProduceBonus> records = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return Long.valueOf(0);
        }
        return list.get(0).getId();
    }

    public Long maxId() {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.gt(ActiveProduceBonus::getId, 0);
        queryWrapper.orderByDesc(ActiveProduceBonus::getId);
//        Page<ActiveProduceBonus> page = new Page<>(1, 1);
//        Page<ActiveProduceBonus> memberPreDePage = activeProduceBonusMapper.selectPage(page, queryWrapper);
//        List<ActiveProduceBonus> records = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return Long.valueOf(0);
        }
        return list.get(0).getId();
    }

    public List<ActiveProduceBonus> getActiveProduceBonusRemoveListIds(long minId, long maxId) {
        LocalDateTime updateTime = LocalDateTime.now();
        updateTime = updateTime.plusDays(-30);
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .le(ActiveProduceBonus::getUpdateTime, updateTime)
                .gt(ActiveProduceBonus::getId, minId)
                .le(ActiveProduceBonus::getId, maxId);
        queryWrapper.select(ActiveProduceBonus::getId);
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }


    public List<ActiveProduceBonus> getActiveProduceBonusList(long bonusPoolId, long minId, long maxId, LocalDateTime expireTime) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .gt(ActiveProduceBonus::getId, minId)
                .le(ActiveProduceBonus::getId, maxId)
                .gt(ActiveProduceBonus::getSurplusBonus, 0)
                .le(ActiveProduceBonus::getExpireTime, expireTime)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<ActiveProduceBonus> getActiveProduceBonusClearRemindList(long bonusPoolId, long minId, long maxId, LocalDateTime expireTime) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .gt(ActiveProduceBonus::getId, minId)
                .le(ActiveProduceBonus::getId, maxId)
                .ge(ActiveProduceBonus::getExpireTime, expireTime)
                .lt(ActiveProduceBonus::getExpireTime, expireTime.plusDays(1))
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<ActiveProduceBonus> getListActiveProduceOne(Long bonusPoolId, List<Long> projectIds, LocalDateTime dateTime) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .le(ActiveProduceBonus::getExpireTime, dateTime)
                .in(ActiveProduceBonus::getProjectId, projectIds)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
//        Page<ActiveProduceBonus> page = new Page<>(1, 1);
//        Page<ActiveProduceBonus> memberPreDePage = activeProduceBonusMapper.selectPage(page, queryWrapper);
//        List<ActiveProduceBonus> list = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<ActiveProduceBonus> getBonusPoolIdMemberIdList(long bonusPoolId, long userId) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        queryWrapper.select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getExpireTime, ActiveProduceBonus::getUserId, ActiveProduceBonus::getProjectId);
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        return list;
    }

    public TwoTuple<BigDecimal, List<Long>> curExpireScoreActive(long bonusPoolId, long userId, Long memberId, LocalDateTime expireTime, boolean isExpireTimeGte) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .lt(ActiveProduceBonus::getExpireTime, expireTime.plusDays(1))
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (memberId != null) {
            queryWrapper.eq(ActiveProduceBonus::getMemberId, memberId);
        }
        if (isExpireTimeGte) {
            queryWrapper.ge(ActiveProduceBonus::getExpireTime, expireTime);
        }
        queryWrapper.select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getId, ActiveProduceBonus::getProjectId);
        List<ActiveProduceBonus> list = activeProduceBonusMapper.selectList(queryWrapper);
        BigDecimal sumSurplusBonus = new BigDecimal(BigInteger.ZERO);
        List<Long> listproject = new ArrayList<>();
        if (!CollectionUtils.isEmpty(list)) {
            sumSurplusBonus = list.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            listproject = list.stream().map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
            //return sumSurplusBonus;
        }
        return TupleUtil.tuple(sumSurplusBonus, listproject);
        //return new BigDecimal("0");
    }

    public List<PointCollectInfo> selectBasicList(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return activeProduceBonusMapper.selectBasicList(bonusPoolId, beginTime, endTime);
    }

    public ActiveProduceBonus selectOneByBonusPoolId(Long bonusPoolId) {
        LambdaQueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<ActiveProduceBonus>().lambda();
        queryWrapper.eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(ActiveProduceBonus::getExpireTime)
                .last("limit 1");
        return activeProduceBonusMapper.selectOne(queryWrapper);
    }

    public List<SurplusBonus> selectTotalSurplusBonus(Long bonusPoolId) {
        return activeProduceBonusMapper.selectTotalSurplusBonus(bonusPoolId);
    }

    public List<ExpiryBonus> selectExpiryRangeBonus(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return activeProduceBonusMapper.selectExpiryRangeBonus(bonusPoolId, beginTime, endTime);
    }
}
