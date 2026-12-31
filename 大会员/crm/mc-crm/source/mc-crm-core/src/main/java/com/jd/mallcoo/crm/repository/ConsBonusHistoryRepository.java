package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.domain.ConsBonusHistoryUserDayCountEntity;
import com.jd.mallcoo.crm.domain.ConsBonusUpdateByTradeIdParam;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ConsRefundTypeEnum;
import com.jd.mallcoo.crm.enums.DiscardStatusEnum;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import com.jd.mallcoo.crm.repository.dao.ConsBonusHistoryMapper;
import org.apache.commons.lang3.StringUtils;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ConsBonusHistoryRepository extends ServiceImpl<ConsBonusHistoryMapper, ConsBonusHistory> {
    @Resource
    private ConsBonusHistoryMapper mapper;


    public List<ConsBonusHistory> getListByTradeIds(Long pid, List<String> consumerefidlist) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, pid)
                .in(ConsBonusHistory::getTradeId, consumerefidlist)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ConsBonusHistory> list = mapper.selectList(queryWrapper);
        return list;
    }

    //region 根据积分池查询会员的消费记录（升级查询使用）

    /**
     * 根据积分池查询会员的消费记录（升级查询使用）
     *
     * @param memberPoolId
     * @param userId
     * @param calculateTime
     * @return
     */
    public ConsBonusHistory getUpGradeConsBonusHistory(long memberPoolId, long userId, LocalDateTime calculateTime) {

        //Page<ConsBonusHistory> page = new Page<>(1, 1);
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .eq(ConsBonusHistory::getMemberPoolId, memberPoolId)
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .gt(ConsBonusHistory::getTradeTime, calculateTime)
                .and(t -> t.eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()))
                .orderByDesc(ConsBonusHistory::getTradeTime);

//        var listpage = mapper.selectPage(page, queryWrapper);
//        List<ConsBonusHistory> list = listpage.getRecords();
        queryWrapper.last("limit 1");
        List<ConsBonusHistory> list = mapper.selectList(queryWrapper);

        return list.stream().findFirst().orElse(null);
    }
    //endregion


    //region 根据积分池查询会员的消费记录（升级查询使用）

    /**
     * 根据积分池查询会员的消费记录（升级查询使用）
     *
     * @param memberPoolId
     * @param userId
     * @return
     */
    public ConsBonusHistory getUpGradeMinConsBonusHistory(long memberPoolId, long userId) {

        //Page<ConsBonusHistory> page = new Page<>(1, 1);
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .eq(ConsBonusHistory::getMemberPoolId, memberPoolId)
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .and(t -> t.eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()))
                .orderByAsc(ConsBonusHistory::getTradeTime);

//        var listpage = mapper.selectPage(page, queryWrapper);
//        List<ConsBonusHistory> list = listpage.getRecords();
        queryWrapper.last("limit 1");
        List<ConsBonusHistory> list = mapper.selectList(queryWrapper);
        return list.stream().findFirst().orElse(null);
    }
    //endregion

    /**
     * 升级获取列表
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<ConsBonusHistory> getUpgradeBonusHistoryList(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime, Long realBonus, Long realAmount) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getMemberPoolId, memberPoolId)

                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .and(t -> t.eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
//        if (!isRecalculate) {
//            queryWrapper.ge(ConsBonusHistory::getCreateTime, startTime)
//                    .le(ConsBonusHistory::getCreateTime, endTime);
//        } else {
        queryWrapper.ge(ConsBonusHistory::getTradeTime, startTime)
                .le(ConsBonusHistory::getTradeTime, endTime);
//        }
        if (realBonus != null) {
            queryWrapper.gt(ConsBonusHistory::getRealBonus, realBonus);
        }
        if (realAmount != null) {
            queryWrapper.gt(ConsBonusHistory::getRealAmount, realAmount);
        }

        var list = mapper.selectList(queryWrapper);
        return list;
    }


    /**
     * 升级获取列表
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<ConsBonusHistory> getMemberMemberPoolBonusHistoryList(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getMemberPoolId, memberPoolId)
                .ge(ConsBonusHistory::getTradeTime, startTime)
                .lt(ConsBonusHistory::getTradeTime, endTime)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .and(t -> t.eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
        queryWrapper.select(ConsBonusHistory::getId,
                ConsBonusHistory::getBonus,
                ConsBonusHistory::getTradeTime,
                ConsBonusHistory::getAmount,
                ConsBonusHistory::getRealBonus,
                ConsBonusHistory::getRealAmount,
                ConsBonusHistory::getCreateTime,
                ConsBonusHistory::getProjectId);

        var list = mapper.selectList(queryWrapper);
        return list;
    }


    /**
     * 获取这次消费以及这次消费以后的所有消费信息
     *
     * @param bonusPoolId
     * @param userId
     * @param createTime
     * @return
     */
    public List<ConsBonusHistory> getReturnSalesReturnBonus(long bonusPoolId, long userId, LocalDateTime createTime) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getBonusPoolId, bonusPoolId)
                .ge(ConsBonusHistory::getCreateTime, createTime)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .orderByAsc(ConsBonusHistory::getCreateTime);
        List<ConsBonusHistory> list = mapper.selectList(queryWrapper);
        return list;
    }

    /**
     * 查出行数(预降级使用)
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @param realBonus
     * @param realAmount
     * @return
     */
    public Integer getDeConsBonusHistoryCount(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime, Long realBonus, Long realAmount, List<Long> shopList) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getMemberPoolId, memberPoolId)
                .ge(ConsBonusHistory::getTradeTime, startTime)
                .le(ConsBonusHistory::getTradeTime, endTime)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .and(t -> t.eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
        if (realBonus != null) {
            queryWrapper.gt(ConsBonusHistory::getRealBonus, realBonus);
        }
        if (realAmount != null) {
            queryWrapper.gt(ConsBonusHistory::getRealAmount, realAmount);
        }
        if (!CollectionUtils.isEmpty(shopList)) {
            queryWrapper.in(ConsBonusHistory::getShopId, shopList);
        }
        Integer count = mapper.selectCount(queryWrapper);
        return count;
    }

    /**
     * 预降级获取列表（降级预计算）
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<ConsBonusHistory> getDegradeBonusHistoryList(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime, Long realBonus, Long realAmount) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getMemberPoolId, memberPoolId)
                .ge(ConsBonusHistory::getTradeTime, startTime)
                .le(ConsBonusHistory::getTradeTime, endTime)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .eq(ConsBonusHistory::getUserId, userId)
                .and(t -> t.eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(ConsBonusHistory::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
        if (realBonus != null) {
            queryWrapper.gt(ConsBonusHistory::getRealBonus, realBonus);
        }
        if (realAmount != null) {
            queryWrapper.gt(ConsBonusHistory::getRealAmount, realAmount);
        }
//        if (!CollectionUtils.isEmpty(shopList)) {
//            queryWrapper.in(ConsBonusHistory::getShopId, shopList);
//        }
        queryWrapper.select(ConsBonusHistory::getId,
                ConsBonusHistory::getUserId,
                ConsBonusHistory::getAmount,
                ConsBonusHistory::getRealAmount,
                ConsBonusHistory::getBonus,
                ConsBonusHistory::getRealBonus,
                ConsBonusHistory::getBonusPoolId,
                ConsBonusHistory::getProjectId,
                ConsBonusHistory::getReturnBonus,
                ConsBonusHistory::getReturnAmount,
                ConsBonusHistory::getShopId,
                ConsBonusHistory::getCommericalTypeId
        );

        var list = mapper.selectList(queryWrapper);
        return list;
    }

    public ConsBonusHistoryUserDayCountEntity getConsBonusHistoryUserDayCount(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime,
                                                                              List<Long> shopIds, List<Long> projectIds, List<Long> notShopIds, List<Long> notProjectIds) {
        ConsBonusHistoryUserDayCountEntity consBonusHistoryUserDayCount = mapper.getConsBonusHistoryUserDayCount(memberPoolId, userId, startTime, endTime, shopIds, projectIds, notShopIds, notProjectIds);
        return consBonusHistoryUserDayCount;
    }


    public ConsBonusHistory getByProjectAndUserIdAndId(Long projectId, Long userId, Long consumeBonusHistoryId) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, projectId)
                .eq(ConsBonusHistory::getUserId, userId)
                .eq(ConsBonusHistory::getId, consumeBonusHistoryId)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    /**
     * @param queryParam
     * @param updateParam
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public ConsBonusHistory lockAndGet(ConsBonusHistory queryParam, ConsBonusHistory updateParam) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, queryParam.getProjectId())
                .eq(ConsBonusHistory::getUserId, queryParam.getUserId())
                .eq(ConsBonusHistory::getId, queryParam.getId())
                .eq(ConsBonusHistory::getReturnLock, 0);
        ConsBonusHistory entity = new ConsBonusHistory();
        entity.setReturnLock(1);
        entity.setCurrentReturnId(updateParam.getCurrentReturnId());
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdaterId(updateParam.getUpdaterId());
        entity.setUpdater(updateParam.getUpdater());
        entity.setConsRefundType(ConsRefundTypeEnum.Refunding.getCode());
        int rows = mapper.update(entity, queryWrapper);
        if (rows == 0) {
            return null;
        }
        ConsBonusHistory history = mapper.selectById(queryParam.getId());
        return history;
    }

    public int update(ConsBonusHistory entity) {
        return mapper.updateById(entity);
    }

    public LambdaQueryWrapper<ConsBonusHistory> buildQueryWrapper(Long projectId, Long shopId, String shopCode) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, projectId);
        if (shopId != null) {
            queryWrapper.eq(ConsBonusHistory::getShopId, shopId);
        } else {
            queryWrapper.eq(ConsBonusHistory::getShopCode, shopCode);
        }
        return queryWrapper;
    }

    public LambdaQueryWrapper<ConsBonusHistory> buildQueryWrapper(Long projectId, Long shopId, String shopCode, BigDecimal amount, LocalDateTime tradeTime) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = buildQueryWrapper(projectId, shopId, shopCode);
        queryWrapper.eq(ConsBonusHistory::getAmount, amount)
                .eq(ConsBonusHistory::getTradeTime, tradeTime)
                .in(ConsBonusHistory::getAuditStatus, AuditStatusEnum.NONE.getCode(), AuditStatusEnum.VERIFIED.getCode())
                .in(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.NONE.getCode(), DiscardStatusEnum.UN_DISCARD.getCode());
        return queryWrapper;
    }

    public ConsBonusHistory selectConsBonusHistory(Long projectId, Long shopId, String shopCode, String tradeNo) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = buildQueryWrapper(projectId, shopId, shopCode);
        queryWrapper.eq(ConsBonusHistory::getTradeNo, tradeNo)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        ConsBonusHistory one = mapper.selectOne(queryWrapper);
        return one;
    }

    public ConsBonusHistory selectConsBonusHistory(Long projectId, Long shopId, String shopCode, BigDecimal amount, LocalDateTime tradeTime) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = buildQueryWrapper(projectId, shopId, shopCode, amount, tradeTime);
        queryWrapper.eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());
        ConsBonusHistory one = mapper.selectOne(queryWrapper.last("limit 1"));
        return one;
    }

    public ConsBonusHistory selectConsBonusHistory(Long projectId, Long shopId, String shopCode, BigDecimal amount, LocalDateTime tradeTime, String deviceId) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = buildQueryWrapper(projectId, shopId, shopCode, amount, tradeTime);
        queryWrapper.eq(ConsBonusHistory::getDeviceId, deviceId).eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode()).last("limit 1");
        ConsBonusHistory one = mapper.selectOne(queryWrapper);
        return one;
    }

    public ConsBonusHistory selectByTradeSerialNo(Long projectId, Long shopId, String shopCode,
                                                  BigDecimal amount, LocalDateTime tradeTime, String tradeSerialNo) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = buildQueryWrapper(projectId, shopId, shopCode, amount, tradeTime);
        queryWrapper.eq(ConsBonusHistory::getTradeSerialNo, tradeSerialNo).eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode()).last("limit 1");
        ConsBonusHistory one = mapper.selectOne(queryWrapper);
        return one;
    }

    public ConsBonusHistory GetByShopIdOrShopCodeAndAmountAndTradeTime(Long projectId, Long shopId, String shopCode,
                                                                       BigDecimal amount, LocalDateTime tradeTime, String deviceId, String tradeSerialNo) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, projectId)
                .eq(ConsBonusHistory::getAmount, amount)
                .eq(ConsBonusHistory::getTradeTime, tradeTime)
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .ne(ConsBonusHistory::getAuditStatus, AuditStatusEnum.CLOSED.getCode())
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (StringUtils.isNotEmpty(tradeSerialNo) || StringUtils.isNotEmpty(deviceId)) {
            if (!shopId.equals(0)) {
                queryWrapper.eq(ConsBonusHistory::getShopId, shopId);
            } else if (StringUtils.isNotEmpty(shopCode)) {
                queryWrapper.eq(ConsBonusHistory::getShopCode, shopCode);
            }
        } else {
            queryWrapper.eq(ConsBonusHistory::getShopId, shopId);
        }
        queryWrapper.last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public boolean insertOne(ConsBonusHistory model) {
        return mapper.insert(model) == 1;
    }

    public int updateByTradeId(ConsBonusUpdateByTradeIdParam param) {
        return mapper.updateByTradeId(param);
    }

    public ConsBonusHistory selectOnByTradeId(Long groupId, String refid) {
        return mapper.selectOnByTradeId(groupId, refid);
    }

    public ConsBonusHistory getByProjectIdUserIdTradeId(Long projectId, Long userId, String tradeId) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, projectId)
                .eq(ConsBonusHistory::getUserId, userId)
                .eq(ConsBonusHistory::getTradeId, tradeId)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public ConsBonusHistory selectById(Long consBonusHistoryId) {
        return mapper.selectById(consBonusHistoryId);
    }

    public List<ConsBonusHistory> getReturnLockList(LocalDateTime updateTime) {
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getReturnLock, true)
                .le(ConsBonusHistory::getUpdateTime, updateTime)
                .last("limit 1000");
        return mapper.selectList(queryWrapper);
    }
}
