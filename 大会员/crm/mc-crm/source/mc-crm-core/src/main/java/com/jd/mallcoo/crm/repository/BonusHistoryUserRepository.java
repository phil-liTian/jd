package com.jd.mallcoo.crm.repository;

import cn.hutool.core.collection.ListUtil;
import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.DiscardStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.dao.BonusHistoryUserMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 会员积分变更历史
 */
@Service
public class BonusHistoryUserRepository extends ServiceImpl<BonusHistoryUserMapper, BonusHistoryUser> {
    public static final String BHU_DESC = "初始化积分-积分对账";
    @Resource
    private BonusHistoryUserMapper mapper;
    @Resource
    private ProjectRepository projectRepository;

    public IPage<BonusHistoryUser> selectBonusHistoryList(Long bonusPoolId, Long userId, LocalDateTime bonusTimeStart, LocalDateTime bonusTimeEnd, Integer auditStatus, Integer pageIndex, Integer pageSize) {
        Page<BonusHistoryUser> page = new Page<>(pageIndex, pageSize);
        LambdaQueryWrapper<BonusHistoryUser> lambdaQueryWrapper = new QueryWrapper<BonusHistoryUser>().lambda()
                .eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .eq(BonusHistoryUser::getUserId, userId)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode());

        if (bonusTimeStart != null) {
            lambdaQueryWrapper.ge(BonusHistoryUser::getBonusTime, bonusTimeStart);
        }
        if (bonusTimeEnd != null) {
            lambdaQueryWrapper.le(BonusHistoryUser::getBonusTime, bonusTimeEnd);
        }
        //1或者不传|仅审核通过或者不需要审核的有效积分;2|所有积分(包含待审核的积分)
        if (auditStatus == null || auditStatus == 1) {
            lambdaQueryWrapper.in(BonusHistoryUser::getAuditStatus, ListUtil.of(AuditStatusEnum.NONE.getCode(), AuditStatusEnum.VERIFIED.getCode()));
        }

        lambdaQueryWrapper.ne(BonusHistoryUser::getBonus, 0)
                .and(t -> t.not(p -> p.eq(BonusHistoryUser::getBonusAction, BonusActionEnum.OTHERS.getCode())
                        .eq(BonusHistoryUser::getBhuDesc, BHU_DESC)))
                .orderByDesc(BonusHistoryUser::getCreateTime);

        return mapper.selectPage(page, lambdaQueryWrapper);
    }

    public int insertReturnId(BonusHistoryUser bonusHistoryUser) {
        String myBonusActivityRuleInfoList = null;
        if (!CollectionUtils.isEmpty(bonusHistoryUser.getBonusActivityRuleInfoList())) {
            myBonusActivityRuleInfoList = JSON.toJSONString(bonusHistoryUser.getBonusActivityRuleInfoList());
        }
        return mapper.insertReturnId(bonusHistoryUser, myBonusActivityRuleInfoList);
    }

    //region 升级获取列表

    /**
     * 升级获取列表
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<BonusHistoryUser> getUpgradeBonusHistoryList(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getMemberPoolId, memberPoolId)


                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getIsReturnBonus, false)
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .gt(BonusHistoryUser::getRealBonus, 0)
                .eq(BonusHistoryUser::getUserId, userId)
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
//        if (!isRecalculate) {
//            queryWrapper .ge(BonusHistoryUser::getCreateTime, startTime)
//                    .le(BonusHistoryUser::getCreateTime, endTime);
//        } else {
        queryWrapper.ge(BonusHistoryUser::getCalculateTime, startTime)
                .le(BonusHistoryUser::getCalculateTime, endTime);
//        }

        queryWrapper.select(BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getMemberId,
                BonusHistoryUser::getBonusId,
                BonusHistoryUser::getMobile,
                BonusHistoryUser::getBonusAction,
                BonusHistoryUser::getRealBonus,
                BonusHistoryUser::getDesiredBonus,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getBonusPoolId,
                BonusHistoryUser::getMemberPoolId,
                BonusHistoryUser::getProjectId,
                BonusHistoryUser::getCreateTime,
                BonusHistoryUser::getUpdateTime,
                BonusHistoryUser::getBonusTime,
                BonusHistoryUser::getRefid,
                BonusHistoryUser::getCalculateTime);

        var list = mapper.selectList(queryWrapper);
        return list;
    }
    //endregion

    //region 升级获取列表

    /**
     * 升级获取列表（降级预计算使用）
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<BonusHistoryUser> getDegradeBonusHistoryList(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getMemberPoolId, memberPoolId)
                .ge(BonusHistoryUser::getCalculateTime, startTime)
                .le(BonusHistoryUser::getCalculateTime, endTime)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getIsReturnBonus, false)
                .gt(BonusHistoryUser::getRealBonus, 0)
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .eq(BonusHistoryUser::getUserId, userId)
                .ne(BonusHistoryUser::getIsReturnBonus, true)
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));

        queryWrapper.select(BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getMemberId,
                BonusHistoryUser::getBonusId,
                BonusHistoryUser::getMobile,
                BonusHistoryUser::getBonusAction,
                BonusHistoryUser::getRealBonus,
                BonusHistoryUser::getDesiredBonus,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getBonusPoolId,
                BonusHistoryUser::getMemberPoolId,
                BonusHistoryUser::getProjectId,
                BonusHistoryUser::getCreateTime,
                BonusHistoryUser::getUpdateTime,
                BonusHistoryUser::getBonusTime,
                BonusHistoryUser::getRefid,
                BonusHistoryUser::getCalculateTime);

        var list = mapper.selectList(queryWrapper);
        return list;
    }
    //endregion

    public BonusHistoryUser getByUserIDAndRefIDAndBonusAction(long projectID, long userID, String refid, BonusActionEnum bonusActionEnum) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getUserId, userID)
                .eq(BonusHistoryUser::getProjectId, projectID)
                .eq(BonusHistoryUser::getRefid, refid)
                .eq(BonusHistoryUser::getBonusAction, bonusActionEnum.getCode())
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()))
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public BonusHistoryUser getByUserIDAndRefIDAndBonusActionAndAuditStatus(long projectID, long userID, String refid, BonusActionEnum bonusActionEnum) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getUserId, userID)
                .eq(BonusHistoryUser::getRefid, refid)
                .eq(BonusHistoryUser::getBonusAction, bonusActionEnum.getCode())
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()))
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public BonusHistoryUser getUserMemberIdOne(long memberPoolId, long userId) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getUserId, userId)
                .eq(BonusHistoryUser::getMemberPoolId, memberPoolId)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .ge(BonusHistoryUser::getBonus, 0)
                .last("limit 1");
        queryWrapper.orderByAsc(BonusHistoryUser::getCalculateTime);
        List<BonusHistoryUser> bonusHistoryUsers = mapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(bonusHistoryUsers)) {
            return bonusHistoryUsers.get(0);
        }
        return null;
    }


    //region 升级获取列表(会员降级重算使用)

    /**
     * 升级获取列表(会员降级重算使用)
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @return
     */
    public BonusHistoryUser getDeBackrollBonusHistoryOne(long memberPoolId, long userId, LocalDateTime startTime) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper
                //.eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .eq(BonusHistoryUser::getMemberPoolId, memberPoolId)
                .gt(BonusHistoryUser::getCalculateTime, startTime)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .ge(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getUserId, userId)
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()))
                .last("limit 1");

        queryWrapper.select(BonusHistoryUser::getId,
                BonusHistoryUser::getBonusAction,
                BonusHistoryUser::getRealBonus,
                BonusHistoryUser::getMobile,
                BonusHistoryUser::getDesiredBonus,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getMemberId,
                BonusHistoryUser::getBonusPoolId,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getProjectId,
                BonusHistoryUser::getCreateTime,
                BonusHistoryUser::getUpdateTime,
                BonusHistoryUser::getBonusTime,
                BonusHistoryUser::getMemberPoolId,
                BonusHistoryUser::getBonusId,
                BonusHistoryUser::getCalculateTime);

        var obj = mapper.selectOne(queryWrapper);
        return obj;
    }
    //endregion


    //region 升级获取列表(会员降级重算使用)

    /**
     * 升级获取列表(会员降级重算使用)
     *
     * @param bonusPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<BonusHistoryUser> getDeBackrollBonusHistoryList(long bonusPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .ge(BonusHistoryUser::getCalculateTime, startTime)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .ge(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getUserId, userId)
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
        if (endTime != null) {
            queryWrapper.le(BonusHistoryUser::getCalculateTime, endTime);
        }

        queryWrapper.select(BonusHistoryUser::getId,
                BonusHistoryUser::getBonusAction,
                BonusHistoryUser::getRealBonus,
                BonusHistoryUser::getMobile,
                BonusHistoryUser::getDesiredBonus,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getMemberId,
                BonusHistoryUser::getBonusPoolId,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getProjectId,
                BonusHistoryUser::getCreateTime,
                BonusHistoryUser::getUpdateTime,
                BonusHistoryUser::getBonusTime,
                BonusHistoryUser::getMemberPoolId,
                BonusHistoryUser::getBonusId,
                BonusHistoryUser::getCalculateTime);

        var list = mapper.selectList(queryWrapper);
        return list;
    }
    //endregion


    //region 升级获取列表(会员降级重算使用)-根据会员池查询

    /**
     * 升级获取列表(会员降级重算使用)-根据会员池查询
     *
     * @param memberPoolId
     * @param userId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<BonusHistoryUser> getDeBackrollBonusHistoryList_MemberPoolId(long memberPoolId, long userId, LocalDateTime startTime, LocalDateTime endTime) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getMemberPoolId, memberPoolId)
                .ge(BonusHistoryUser::getCalculateTime, startTime)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .ge(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getUserId, userId)
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));
        if (endTime != null) {
            queryWrapper.lt(BonusHistoryUser::getCalculateTime, endTime);
        }

        queryWrapper.select(BonusHistoryUser::getId,
                BonusHistoryUser::getBonusAction,
                BonusHistoryUser::getRealBonus,
                BonusHistoryUser::getMobile,
                BonusHistoryUser::getDesiredBonus,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getMemberId,
                BonusHistoryUser::getBonusPoolId,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getProjectId,
                BonusHistoryUser::getCreateTime,
                BonusHistoryUser::getUpdateTime,
                BonusHistoryUser::getBonusTime,
                BonusHistoryUser::getMemberPoolId,
                BonusHistoryUser::getBonusId,
                BonusHistoryUser::getCalculateTime);

        var list = mapper.selectList(queryWrapper);
        return list;
    }
    //endregion

    public boolean insert(BonusHistoryUser model) {
        return mapper.insert(model) == 1;
    }

    public int insert2(BonusHistoryUser model) {
        return mapper.insert(model);
    }

    public BonusHistoryUser getByBonusActionAndRefID(long projectID, BonusActionEnum bonusAction, String refid) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getProjectId, projectID)
                .eq(BonusHistoryUser::getRefid, refid)
                .eq(BonusHistoryUser::getBonusAction, bonusAction.getCode())
                .eq(BonusHistoryUser::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()))
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return mapper.selectOne(queryWrapper);
    }

    public BonusHistoryUser selectByRefIdAndBonusAction(Long projectId, Long userId, String refId, BonusActionEnum bonusAction) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getProjectId, projectId)
                .eq(BonusHistoryUser::getUserId, userId)
                .eq(BonusHistoryUser::getRefid, refId)
                .eq(BonusHistoryUser::getBonusAction, bonusAction.getCode())
                .last("limit 1");
        BonusHistoryUser one = mapper.selectOne(queryWrapper);
        return one;
    }

    public int updateRealBonus(Long id, BigDecimal realBonus) {
        BonusHistoryUser entity = new BonusHistoryUser();
        entity.setId(id);
        entity.setRealBonus(realBonus);
        return mapper.updateById(entity);
    }

    public int updateRealBonusAndIsReturnAccAndDesc(Long id, BigDecimal realBonus, Integer isReturnAccomplish, String desc) {
        BonusHistoryUser entity = new BonusHistoryUser();
        entity.setId(id);
        entity.setRealBonus(realBonus);
        entity.setIsReturnAccomplish(isReturnAccomplish);
        entity.setBhuDesc(desc);
        entity.setUpdateTime(LocalDateTime.now());
        return mapper.updateById(entity);
    }

    //region 查询行数

    /**
     * 查询行数
     *
     * @param projectId
     * @param userId
     * @param bonusHistoryUserId
     * @param historyMaxBonusHistoryUserId
     * @return
     */
    public Integer getCount(long projectId, long userId, long bonusHistoryUserId, long historyMaxBonusHistoryUserId) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusHistoryUser::getProjectId, projectId)
                .gt(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getUserId, userId)
        //.eq(BonusHistoryUser::getMemberId, memberId)
        ;
        if (bonusHistoryUserId > historyMaxBonusHistoryUserId) {
            queryWrapper.lt(BonusHistoryUser::getId, bonusHistoryUserId);
        } else {
            queryWrapper.lt(BonusHistoryUser::getId, historyMaxBonusHistoryUserId);
        }
        return mapper.selectCount(queryWrapper);
    }

    /**
     * 查询行数
     *
     * @param bonusPoolId
     * @param projectId
     * @param status
     * @param auditStatus
     * @return
     */
    public Integer getUnauditCount(long bonusPoolId, long projectId, BizStatusEnum status, AuditStatusEnum auditStatus) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .eq(BonusHistoryUser::getProjectId, projectId)
                .eq(BonusHistoryUser::getBizStatus, status.getCode())
                .eq(BonusHistoryUser::getAuditStatus, auditStatus.getCode());
        return mapper.selectCount(queryWrapper);
    }
    //endregion

    //region 根据会员Id等查询列表-积分订单化使用

    /**
     * 根据会员Id等查询列表-积分订单化使用
     *
     * @param lastExecId
     * @param bonusPoolId
     * @param projectId
     * @param userId
     * @param memberId
     * @param bonusTime
     * @param createTime
     * @return
     */
    public List<BonusHistoryUser> getBonusOrderMemberList(long lastExecId, long bonusPoolId, long projectId, long userId, long memberId,
                                                          LocalDateTime bonusTime, LocalDateTime createTime, long bonusHistoryUserId,
                                                          LocalDateTime startClearEndTime) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.gt(BonusHistoryUser::getId, lastExecId)
                .eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .eq(BonusHistoryUser::getUserId, userId)
                .eq(BonusHistoryUser::getProjectId, projectId)
                .eq(BonusHistoryUser::getMemberId, memberId)
                .lt(BonusHistoryUser::getBonusTime, bonusTime)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()).lt(BonusHistoryUser::getAuditTime, createTime));

        if (startClearEndTime != null) {
            queryWrapper.ge(BonusHistoryUser::getBonusTime, startClearEndTime);
        }

        if (bonusHistoryUserId == 0) {
            queryWrapper.lt(BonusHistoryUser::getCreateTime, createTime);
        } else {
            queryWrapper.lt(BonusHistoryUser::getId, bonusHistoryUserId);
        }
        queryWrapper.select(BonusHistoryUser::getId, BonusHistoryUser::getBonus, BonusHistoryUser::getReturnBonusHistoryUserId, BonusHistoryUser::getIsReturnBonus, BonusHistoryUser::getBonusActivityRuleInfoList);

        List<BonusHistoryUser> list = mapper.selectList(queryWrapper);
        return list;
    }

    //endregion

    public BonusHistoryUser getById(long id) {
        return mapper.selectById(id);
    }

    //region 积分订单化，将历史记录积分变更记录加到BonusOrderTask表中，返回的集合

    /**
     * 积分订单化，将历史记录积分变更记录加到BonusOrderTask表中，返回的集合
     *
     * @param lastExecId
     * @param bonusPoolId
     * @param userId
     * @param memberId
     * @param maxId
     * @return
     */
    public List<BonusHistoryUser> getBonuserOrderSaveHistoryTaskList(long lastExecId, long bonusPoolId, Long userId, Long memberId, Long maxId, Long gtBonus, Long ltBonus) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.gt(BonusHistoryUser::getId, lastExecId)
                .eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .ne(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()).or().eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()));
        if (maxId != null) {
            queryWrapper.le(BonusHistoryUser::getId, maxId);
        }
        if (userId != null) {
            queryWrapper.eq(BonusHistoryUser::getUserId, userId);
        } else {
            queryWrapper.ne(BonusHistoryUser::getUserId, 0L);
        }
        if (memberId != null) {
            queryWrapper.eq(BonusHistoryUser::getMemberId, memberId);
        }
        if (gtBonus != null) {
            queryWrapper.gt(BonusHistoryUser::getBonus, gtBonus);
        }
        if (ltBonus != null) {
            queryWrapper.lt(BonusHistoryUser::getBonus, ltBonus);
        }
        queryWrapper.orderByAsc(BonusHistoryUser::getId);
        queryWrapper.select(
                BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getBonus
//                BonusHistoryUser::getGroupId,
//                BonusHistoryUser::getBonusPoolId,
//                BonusHistoryUser::getMemberPoolId,
//                BonusHistoryUser::getProjectId,
//                //BonusHistoryUser::getPjName,
//                //BonusHistoryUser::getBusinessSourceId,
//                //BonusHistoryUser::getBusinessSourceData,
//                //BonusHistoryUser::getShopId,
//                BonusHistoryUser::getMemberId,
//                BonusHistoryUser::getBonusId,
//                BonusHistoryUser::getCardNo,
//                BonusHistoryUser::getMobile,
//                BonusHistoryUser::getBonusTime,
//                BonusHistoryUser::getRefid,
//                BonusHistoryUser::getBonusAction,
//                BonusHistoryUser::getActionName,
//                BonusHistoryUser::getDesiredBonus,
//                BonusHistoryUser::getUseableBonus,
//                BonusHistoryUser::getRealBonus,
//                BonusHistoryUser::getIsReturnBonus,
//                BonusHistoryUser::getBhuDesc,
//                //BonusHistoryUser::getOther,
//                BonusHistoryUser::getCalculateTime,
//                BonusHistoryUser::getAuditStatus,
//                //BonusHistoryUser::getAuditor,
//                //BonusHistoryUser::getAuditorId,
//                BonusHistoryUser::getAuditTime,
//                //BonusHistoryUser::getAuditRemark,
//                //BonusHistoryUser::getExceedLimitReason,
//                BonusHistoryUser::getAuditIndex,
//                //BonusHistoryUser::getDeviceType,
//                //BonusHistoryUser::getChannel1,
//                //BonusHistoryUser::getChannel2,
//                //BonusHistoryUser::getChannel3,
//                //BonusHistoryUser::getExpand,
//                BonusHistoryUser::getBonusActivityRuleInfoList,
//                BonusHistoryUser::getReturnBonusHistoryUserId,
//                BonusHistoryUser::getIsReturnAccomplish,
//                //BonusHistoryUser::getCreaterId,
//                //BonusHistoryUser::getCreater,
//                BonusHistoryUser::getCreateTime,
//                //BonusHistoryUser::getUpdaterId,
//                //BonusHistoryUser::getUpdater,
//                BonusHistoryUser::getUpdateTime
                //BonusHistoryUser::getBizStatus,
                //BonusHistoryUser::getIsDelete
        );
        queryWrapper.last("limit 1000");
        List<BonusHistoryUser> bonusHistoryUsers = mapper.selectList(queryWrapper);
        //Page<BonusHistoryUser> page = new Page<>(1, 600);

        // .last("limit 1");
        //Page<BonusHistoryUser> bonusHistoryUserPage = mapper.selectPage(page, queryWrapper);
        return bonusHistoryUsers;//bonusHistoryUserPage.getRecords();
    }
    //endregion


    //region 积分订单化，将积分变更记录加到BonusOrderTask表中，返回的集合

    /**
     * 积分订单化，将积分变更记录加到BonusOrderTask表中，返回的集合
     *
     * @param ids
     * @return
     */
    public List<BonusHistoryUser> getBonuserOrderSaveTaskByIdList(List<Long> ids) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.in(BonusHistoryUser::getId, ids)
        //.eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
        //.ne(BonusHistoryUser::getBonus, 0)
        //.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode())
        //.eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
        //.and(t -> t.ne(BonusHistoryUser::getBonusAction, BonusActionEnum.BONUS_CLEAR_REDU.getCode()).or().eq(BonusHistoryUser::getBonusAction, BonusActionEnum.BONUS_CLEAR_REDU.getCode()).ne(BonusHistoryUser::getOther, "BonusOrderClear"))
        ;

        //queryWrapper.orderByAsc(BonusHistoryUser::getId);
        queryWrapper.select(
                BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getGroupId,
                BonusHistoryUser::getBonusPoolId,
                BonusHistoryUser::getMemberPoolId,
                BonusHistoryUser::getProjectId,
                //BonusHistoryUser::getPjName,
                //BonusHistoryUser::getBusinessSourceId,
                //BonusHistoryUser::getBusinessSourceData,
                //BonusHistoryUser::getShopId,
                BonusHistoryUser::getMemberId,
                BonusHistoryUser::getBonusId,
                BonusHistoryUser::getCardNo,
                BonusHistoryUser::getMobile,
                BonusHistoryUser::getBonusTime,
                BonusHistoryUser::getRefid,
                BonusHistoryUser::getBonusAction,
                //BonusHistoryUser::getActionName,
                BonusHistoryUser::getDesiredBonus,
                BonusHistoryUser::getUseableBonus,
                BonusHistoryUser::getRealBonus,
                BonusHistoryUser::getIsReturnBonus,
                //BonusHistoryUser::getBhuDesc,
                //BonusHistoryUser::getOther,
                BonusHistoryUser::getCalculateTime,
                //BonusHistoryUser::getAuditStatus,
                //BonusHistoryUser::getAuditor,
                //BonusHistoryUser::getAuditorId,
                //BonusHistoryUser::getAuditTime,
                //BonusHistoryUser::getAuditRemark,
                //BonusHistoryUser::getExceedLimitReason,
                //BonusHistoryUser::getAuditIndex,
                //BonusHistoryUser::getDeviceType,
                //BonusHistoryUser::getChannel1,
                //BonusHistoryUser::getChannel2,
                //BonusHistoryUser::getChannel3,
                //BonusHistoryUser::getExpand,
                BonusHistoryUser::getBonusActivityRuleInfoList,
                BonusHistoryUser::getReturnBonusHistoryUserId,
                BonusHistoryUser::getIsReturnAccomplish,
                //BonusHistoryUser::getCreaterId,
                //BonusHistoryUser::getCreater,
                BonusHistoryUser::getCreateTime,
                //BonusHistoryUser::getUpdaterId,
                //BonusHistoryUser::getUpdater,
                BonusHistoryUser::getUpdateTime
                //BonusHistoryUser::getBizStatus,
                //BonusHistoryUser::getIsDelete
        );
        queryWrapper.last("limit 1000");
        List<BonusHistoryUser> bonusHistoryUsers = mapper.selectList(queryWrapper);
        return bonusHistoryUsers;
//        Page<BonusHistoryUser> page = new Page<>(1, 600);
//        Page<BonusHistoryUser> bonusHistoryUserPage = mapper.selectPage(page, queryWrapper);
//        return bonusHistoryUserPage.getRecords();
    }
    //endregion


    //region 积分订单化，将积分变更记录加到BonusOrderTask表中，返回的集合

    /**
     * 积分订单化，将积分变更记录加到BonusOrderTask表中，返回的集合
     *
     * @param lastExecId
     * @param bonusPoolId
     * @param userId
     * @param memberId
     * @return
     */
    public List<BonusHistoryUser> getBonuserOrderSaveTaskList(long lastExecId, long bonusPoolId, Long userId, Long memberId) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.gt(BonusHistoryUser::getId, lastExecId)
                .eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .ne(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode())
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.ne(BonusHistoryUser::getBonusAction, BonusActionEnum.BONUS_CLEAR_REDU.getCode()).or().eq(BonusHistoryUser::getBonusAction, BonusActionEnum.BONUS_CLEAR_REDU.getCode()).ne(BonusHistoryUser::getOther, "BonusOrderClear"));

        if (userId != null) {
            queryWrapper.eq(BonusHistoryUser::getUserId, userId);
        }
        if (memberId != null) {
            queryWrapper.eq(BonusHistoryUser::getMemberId, memberId);
        }

        queryWrapper.orderByAsc(BonusHistoryUser::getId);
        queryWrapper.select(
                BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getBonus
//                BonusHistoryUser::getGroupId,
//                BonusHistoryUser::getBonusPoolId,
//                BonusHistoryUser::getMemberPoolId,
//                BonusHistoryUser::getProjectId,
//                //BonusHistoryUser::getPjName,
//                //BonusHistoryUser::getBusinessSourceId,
//                //BonusHistoryUser::getBusinessSourceData,
//                //BonusHistoryUser::getShopId,
//                BonusHistoryUser::getMemberId,
//                BonusHistoryUser::getBonusId,
//                BonusHistoryUser::getCardNo,
//                BonusHistoryUser::getMobile,
//                BonusHistoryUser::getBonusTime,
//                BonusHistoryUser::getRefid,
//                BonusHistoryUser::getBonusAction,
//                BonusHistoryUser::getActionName,
//                BonusHistoryUser::getDesiredBonus,
//                BonusHistoryUser::getUseableBonus,
//                BonusHistoryUser::getRealBonus,
//                BonusHistoryUser::getIsReturnBonus,
//                BonusHistoryUser::getBhuDesc,
//                //BonusHistoryUser::getOther,
//                BonusHistoryUser::getCalculateTime,
//                BonusHistoryUser::getAuditStatus,
//                //BonusHistoryUser::getAuditor,
//                //BonusHistoryUser::getAuditorId,
//                BonusHistoryUser::getAuditTime,
//                //BonusHistoryUser::getAuditRemark,
//                //BonusHistoryUser::getExceedLimitReason,
//                BonusHistoryUser::getAuditIndex,
//                //BonusHistoryUser::getDeviceType,
//                //BonusHistoryUser::getChannel1,
//                //BonusHistoryUser::getChannel2,
//                //BonusHistoryUser::getChannel3,
//                //BonusHistoryUser::getExpand,
//                BonusHistoryUser::getBonusActivityRuleInfoList,
//                BonusHistoryUser::getReturnBonusHistoryUserId,
//                BonusHistoryUser::getIsReturnAccomplish,
//                //BonusHistoryUser::getCreaterId,
//                //BonusHistoryUser::getCreater,
//                BonusHistoryUser::getCreateTime,
//                //BonusHistoryUser::getUpdaterId,
//                //BonusHistoryUser::getUpdater,
//                BonusHistoryUser::getUpdateTime
//                //BonusHistoryUser::getBizStatus,
//                //BonusHistoryUser::getIsDelete
        );
        queryWrapper.last("limit 1000");
        List<BonusHistoryUser> bonusHistoryUsers = mapper.selectList(queryWrapper);
        return bonusHistoryUsers;
//        Page<BonusHistoryUser> page = new Page<>(1, 600);
//        Page<BonusHistoryUser> bonusHistoryUserPage = mapper.selectPage(page, queryWrapper);
//        return bonusHistoryUserPage.getRecords();
    }
    //endregion

    //region 积分变更记录进入BonusOrderTask审核通过的

    /**
     * 积分变更记录进入BonusOrderTask审核通过的
     */
    public List<BonusHistoryUser> getBonuserOrderAuditStatusSaveTaskList(Long bonusPoolId, long bonusHistoryUserId, long maxAuditStatusIndex) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.gt(BonusHistoryUser::getId, bonusHistoryUserId)
                .gt(BonusHistoryUser::getAuditIndex, maxAuditStatusIndex)
                .ne(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode())
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode());

        if (bonusPoolId != null) {
            queryWrapper.eq(BonusHistoryUser::getBonusPoolId, bonusPoolId);
        }

        queryWrapper.orderByAsc(BonusHistoryUser::getAuditIndex);
        queryWrapper.select(
                BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getBonus,
                BonusHistoryUser::getAuditIndex
//                BonusHistoryUser::getGroupId,
//                BonusHistoryUser::getBonusPoolId,
//                BonusHistoryUser::getMemberPoolId,
//                BonusHistoryUser::getProjectId,
//                //BonusHistoryUser::getPjName,
//
//                //BonusHistoryUser::getBusinessSourceId,
//                //BonusHistoryUser::getBusinessSourceData,
//                //BonusHistoryUser::getShopId,
//                BonusHistoryUser::getMemberId,
//                BonusHistoryUser::getBonusId
//                BonusHistoryUser::getCardNo,
//                BonusHistoryUser::getMobile,
//                BonusHistoryUser::getBonusTime,
//                BonusHistoryUser::getRefid,
//                BonusHistoryUser::getBonusAction,
//                BonusHistoryUser::getActionName,
//                BonusHistoryUser::getDesiredBonus,

//                BonusHistoryUser::getUseableBonus,
//                BonusHistoryUser::getRealBonus,
//                BonusHistoryUser::getIsReturnBonus,
//                BonusHistoryUser::getBhuDesc,
//                //BonusHistoryUser::getOther,
//                BonusHistoryUser::getCalculateTime,
//                BonusHistoryUser::getAuditStatus,
//                //BonusHistoryUser::getAuditor,
//                //BonusHistoryUser::getAuditorId,
//                BonusHistoryUser::getAuditTime,
//                //BonusHistoryUser::getAuditRemark,
//                //BonusHistoryUser::getExceedLimitReason,
//                BonusHistoryUser::getAuditIndex,
//                //BonusHistoryUser::getDeviceType,
//                //BonusHistoryUser::getChannel1,
//                //BonusHistoryUser::getChannel2,
//                //BonusHistoryUser::getChannel3,
//                //BonusHistoryUser::getExpand,
//                BonusHistoryUser::getBonusActivityRuleInfoList,
//                BonusHistoryUser::getReturnBonusHistoryUserId,
//                BonusHistoryUser::getIsReturnAccomplish,
//                //BonusHistoryUser::getCreaterId,
//                //BonusHistoryUser::getCreater,
//                BonusHistoryUser::getCreateTime,
//                //BonusHistoryUser::getUpdaterId,
//                //BonusHistoryUser::getUpdater,
//                BonusHistoryUser::getUpdateTime
//                //BonusHistoryUser::getBizStatus,
//                //BonusHistoryUser::getIsDelete
        );
        queryWrapper.last("limit 1000");
        List<BonusHistoryUser> bonusHistoryUsers = mapper.selectList(queryWrapper);
        return bonusHistoryUsers;

//        Page<BonusHistoryUser> page = new Page<>(1, 600);
//        Page<BonusHistoryUser> bonusHistoryUserPage = mapper.selectPage(page, queryWrapper);
//        return bonusHistoryUserPage.getRecords();
    }
    //endregion

    //region 用户重算进入 BonusOrderTask

    /**
     * 用户重算进入 BonusOrderTask
     */
    public List<BonusHistoryUser> getBonuserOrderUserBackrollList(long lastExecId, long bonusPoolId, long userId, long memberId, long importMaxId, long maxAuditStatusIndex) {
        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
        queryWrapper.gt(BonusHistoryUser::getId, lastExecId)
                .eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .ne(BonusHistoryUser::getBonus, 0)
                .eq(BonusHistoryUser::getUserId, userId)
                //.eq(BonusHistoryUser::getMemberId, memberId)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.le(BonusHistoryUser::getId, importMaxId).eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.NONE.getCode()).or().le(BonusHistoryUser::getAuditIndex, maxAuditStatusIndex).eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.VERIFIED.getCode()));

        queryWrapper.orderByAsc(BonusHistoryUser::getId);
        queryWrapper.select(
                BonusHistoryUser::getId,
                BonusHistoryUser::getUserId,
                BonusHistoryUser::getBonus
//                BonusHistoryUser::getGroupId,
//                BonusHistoryUser::getBonusPoolId,
//                BonusHistoryUser::getMemberPoolId,
//                BonusHistoryUser::getProjectId,
//                //BonusHistoryUser::getPjName,
//                //BonusHistoryUser::getBusinessSourceId,
//                //BonusHistoryUser::getBusinessSourceData,
//                //BonusHistoryUser::getShopId,
//                BonusHistoryUser::getMemberId,
//                BonusHistoryUser::getBonusId,
//                BonusHistoryUser::getCardNo,
//                BonusHistoryUser::getMobile,
//                BonusHistoryUser::getBonusTime,
//                BonusHistoryUser::getRefid,
//                BonusHistoryUser::getBonusAction,
//                BonusHistoryUser::getActionName,
//                BonusHistoryUser::getDesiredBonus,
//                BonusHistoryUser::getUseableBonus,
//                BonusHistoryUser::getRealBonus,
//                BonusHistoryUser::getIsReturnBonus,
//                BonusHistoryUser::getBhuDesc,
//                //BonusHistoryUser::getOther,
//                BonusHistoryUser::getCalculateTime,
//                BonusHistoryUser::getAuditStatus,
//                //BonusHistoryUser::getAuditor,
//                //BonusHistoryUser::getAuditorId,
//                BonusHistoryUser::getAuditTime,
//                //BonusHistoryUser::getAuditRemark,
//                //BonusHistoryUser::getExceedLimitReason,
//                BonusHistoryUser::getAuditIndex,
//                //BonusHistoryUser::getDeviceType,
//                //BonusHistoryUser::getChannel1,
//                //BonusHistoryUser::getChannel2,
//                //BonusHistoryUser::getChannel3,
//                //BonusHistoryUser::getExpand,
//                BonusHistoryUser::getBonusActivityRuleInfoList,
//                BonusHistoryUser::getReturnBonusHistoryUserId,
//                BonusHistoryUser::getIsReturnAccomplish,
//                //BonusHistoryUser::getCreaterId,
//                //BonusHistoryUser::getCreater,
//                BonusHistoryUser::getCreateTime,
//                //BonusHistoryUser::getUpdaterId,
//                //BonusHistoryUser::getUpdater,
//                BonusHistoryUser::getUpdateTime
//                //BonusHistoryUser::getBizStatus,
//                //BonusHistoryUser::getIsDelete
        );
        queryWrapper.last("limit 1000");
        List<BonusHistoryUser> bonusHistoryUsers = mapper.selectList(queryWrapper);
        return bonusHistoryUsers;

//        Page<BonusHistoryUser> page = new Page<>(1, 600);
//        Page<BonusHistoryUser> bonusHistoryUserPage = mapper.selectPage(page, queryWrapper);
//        return bonusHistoryUserPage.getRecords();
//        List<BonusHistoryUser> list = mapper.getBonuserOrderUserBackrollList(lastExecId, bonusPoolId, userId, importMaxId, maxAuditStatusIndex);
//        return list;
    }
    //endregion

    public long getMaxId() {
//        LambdaQueryWrapper<BonusHistoryUser> queryWrapper = new QueryWrapper<BonusHistoryUser>().lambda();
//        queryWrapper.gt(BonusHistoryUser::getId, 0);
//        queryWrapper.orderByDesc(BonusHistoryUser::getId);
//        queryWrapper.select(BonusHistoryUser::getId);
//        Page<BonusHistoryUser> page = new Page<>(1, 1);
//        Page<BonusHistoryUser> bonusHistoryUserPage = mapper.selectPage(page, queryWrapper);
//        if (!CollectionUtils.isEmpty(bonusHistoryUserPage.getRecords())) {
//            return bonusHistoryUserPage.getRecords().get(0).getId();
//        }
//        return (long) 0;
        BonusHistoryUser bonusHistoryUser = mapper.QueryMaxId();
        if (bonusHistoryUser == null) {
            return 0;
        }
        return bonusHistoryUser.getId();
    }

    //public int updateById(BonusHistoryUser bonusHistoryUser) {
    //    return mapper.updateById(bonusHistoryUser);
    //}
    //region 异常积分待审核数量（风控中心调用）

    /**
     * 异常积分待审核数量（风控中心调用）
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public long getUnAuditBonusCount(Long groupId, Long projectId) {
        if (groupId == null) groupId = 0L;
        if (projectId == null) projectId = 0L;
        if (groupId <= 0 && projectId <= 0) {
            return 0;
        }
        LambdaQueryWrapper<BonusHistoryUser> query = new LambdaQueryWrapper<>();
        if (projectId > 0) {
            Project projectItem = projectRepository.getById(projectId);
            if (projectItem == null) {
                return 0;
            }
            query.eq(BonusHistoryUser::getGroupId, projectItem.getGroupId());
            query.eq(BonusHistoryUser::getProjectId, projectId);
        } else {
            List<Project> projectGroupIdListNormal = projectRepository.getProjectGroupIdListNormal(groupId);
            if (CollectionUtils.isEmpty(projectGroupIdListNormal)) {
                return 0;
            }
            List<Long> projectIds = projectGroupIdListNormal.stream().map(m -> m.getId()).collect(Collectors.toList());
            query.eq(BonusHistoryUser::getGroupId, groupId);
            query.in(BonusHistoryUser::getProjectId, projectIds);
        }

        query.eq(BonusHistoryUser::getAuditStatus, AuditStatusEnum.UNAUDIT.getCode())
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode());

        return mapper.selectCount(query);
    }
    //endregion

    public List<PointCollectInfo> selectBasicExportList(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return mapper.selectBasicExportList(bonusPoolId, beginTime, endTime);
    }

    public BonusHistoryUser selectOneByRefId(Long projectId, String tradeId) {
        LambdaQueryWrapper<BonusHistoryUser> query = new LambdaQueryWrapper<BonusHistoryUser>()
                .eq(BonusHistoryUser::getProjectId, projectId)
                .eq(BonusHistoryUser::getRefid, tradeId)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        return mapper.selectOne(query);
    }


    public BonusHistoryUser selectUserOneBonusClear(Long bonusPoolId, Long userId, LocalDateTime beginTime, LocalDateTime endTime) {
        LambdaQueryWrapper<BonusHistoryUser> query = new LambdaQueryWrapper<BonusHistoryUser>()
                .eq(BonusHistoryUser::getBonusPoolId, bonusPoolId)
                .eq(BonusHistoryUser::getUserId, userId)
                .eq(BonusHistoryUser::getBonusAction, BonusActionEnum.BONUS_CLEAR_REDU.getCode())
                .ge(BonusHistoryUser::getBonusTime, beginTime)
                .eq(BonusHistoryUser::getOther, "BonusOrderClear")
                .le(BonusHistoryUser::getBonusTime, endTime)
                .eq(BonusHistoryUser::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(query);
    }
}
