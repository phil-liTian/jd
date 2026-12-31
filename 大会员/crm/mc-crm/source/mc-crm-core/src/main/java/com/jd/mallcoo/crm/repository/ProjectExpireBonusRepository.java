package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.common.utils.tuple.TupleUtil;
import com.jd.mallcoo.crm.common.utils.tuple.center.TwoTuple;
import com.jd.mallcoo.crm.domain.ExpiryBonus;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.domain.UserClearStatistics;
import com.jd.mallcoo.crm.domain.UserClearTypeStatistics;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusOrder;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.pojo.MemberPreDe;
import com.jd.mallcoo.crm.pojo.ProjectExpireBonus;
import com.jd.mallcoo.crm.repository.dao.ProjectExpireBonusMapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class ProjectExpireBonusRepository {
    @Resource
    private ProjectExpireBonusMapper projectExpireBonusMapper;

    public ProjectExpireBonus getOneByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId) {
        QueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                //.eq(ProjectExpireBonus::getMemberId, memberId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ProjectExpireBonus::getExpireTime)
                .select(ProjectExpireBonus::getSurplusBonus, ProjectExpireBonus::getExpireTime, ProjectExpireBonus::getProjectId)
                .last("limit 1");
        return projectExpireBonusMapper.selectOne(queryWrapper);
    }

    public List<UserClearStatistics> queryUserClearStatistics(Long bonusPoolId, Long userId) {
        return projectExpireBonusMapper.queryUserClearStatistics(bonusPoolId, userId, 20);
    }

    public List<UserClearTypeStatistics> queryUserClearTypeStatistics(Long bonusPoolId,
                                                                      Long userId,
                                                                      Integer clearPlanType,
                                                                      LocalDateTime endTime) {
        if (clearPlanType == null || clearPlanType < 0 || clearPlanType > 2) {
            clearPlanType = 0;
        }
        return projectExpireBonusMapper.queryUserClearTypeStatistics(bonusPoolId, userId, 20, clearPlanType, endTime);
    }

    public List<UserClearStatistics> queryUserClearStatistics(Long bonusPoolId, Long userId, Integer count) {
        if (count == null) {
            count = 20;
        } else {
            count = Math.min(count, 100);
        }
        return projectExpireBonusMapper.queryUserClearStatistics(bonusPoolId, userId, count);
    }

    public List<ProjectExpireBonus> getListByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId, LocalDateTime expirTime) {
        QueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                //.eq(ProjectExpireBonus::getMemberId, memberId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getExpireTime, expirTime)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ProjectExpireBonus::getExpireTime)
                .select(ProjectExpireBonus::getSurplusBonus, ProjectExpireBonus::getExpireTime);
        return projectExpireBonusMapper.selectList(queryWrapper);
    }

    //region 根据ProjectId 和会员ID查询 项目过期表数据

    /**
     * 根据ProjectId 和会员ID查询 项目过期表数据
     *
     * @param projectId
     * @param userId
     * @return
     */
    public List<ProjectExpireBonus> getProjectIdMemberIdList(long projectId, long userId) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getProjectId, projectId)
                //.eq(ProjectExpireBonus::getMemberId, memberId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }
    //endregion


    /**
     * 根据会员池ID和MemberId查询
     *
     * @param bonusPoolId
     * @param userId
     * @param memberId
     * @return
     */
    public List<ProjectExpireBonus> getBonusPoolIdMemberIdList(long bonusPoolId, long userId, Long memberId) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (memberId != null) {
            queryWrapper.eq(ProjectExpireBonus::getMemberId, memberId);
        }
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<ProjectExpireBonus> getBonusPoolIdMemberIdList(long bonusPoolId, long userId) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        queryWrapper.select(ProjectExpireBonus::getSurplusBonus, ProjectExpireBonus::getExpireTime, ProjectExpireBonus::getUserId, ProjectExpireBonus::getProjectId);
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<ProjectExpireBonus> getBonusPoolIdList(long lastExecId, long bonusPoolId) {
        Page<ProjectExpireBonus> page = new Page<>(1, 1000);
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .gt(ProjectExpireBonus::getId, lastExecId);
        queryWrapper.orderByAsc(ProjectExpireBonus::getId);
        queryWrapper.select(ProjectExpireBonus::getId);
        Page<ProjectExpireBonus> projectExpireBonusPage = projectExpireBonusMapper.selectPage(page, queryWrapper);
        List<ProjectExpireBonus> list = projectExpireBonusPage.getRecords();
        return list;
    }

    /**
     * 查询会员清零积分列表
     *
     * @param bonusPoolId
     * @param userId
     * @param expireTime
     * @return
     */
    public List<ProjectExpireBonus> getMemberClearList(long bonusPoolId, long userId, LocalDateTime expireTime) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                //.eq(ProjectExpireBonus::getMemberId, memberId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .le(ProjectExpireBonus::getExpireTime, expireTime);
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }

    public ProjectExpireBonus getBonusPoolIdMemberIdOne(long bonusPoolId, long projectId, long userId, long memberId, LocalDateTime expireTime, BigDecimal surplusBonus) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getProjectId, projectId)
                //.eq(ProjectExpireBonus::getMemberId, memberId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getExpireTime, expireTime)
                .eq(ProjectExpireBonus::getSurplusBonus, surplusBonus)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(ProjectExpireBonus::getSurplusBonus)
                .last("limit 1");
        ProjectExpireBonus obj = projectExpireBonusMapper.selectOne(queryWrapper);
        return obj;
    }

    //region 根据MemberId删除

    /**
     * 根据MemberId删除
     *
     * @param bonusPoolId
     * @param userId
     * @param memberId
     */
    public void deleteManyAsync(long bonusPoolId, long userId, long memberId) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getMemberId, memberId);
        projectExpireBonusMapper.delete(queryWrapper);
    }

    public void logDeleteManyAsync(long bonusPoolId, long userId) {
        projectExpireBonusMapper.updateBizStatusUserIDMemberId(bonusPoolId, userId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void logDeleteListAsync(Long bonusPoolId, List<Long> userIds) {
        if (CollectionUtils.isEmpty(userIds)) {
            return;
        }
        LambdaUpdateWrapper<ProjectExpireBonus> updateWrapper = new LambdaUpdateWrapper<ProjectExpireBonus>()
                .eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .in(ProjectExpireBonus::getUserId, userIds)
                .ne(ProjectExpireBonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(ProjectExpireBonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(ProjectExpireBonus::getUpdateTime, LocalDateTime.now());
        projectExpireBonusMapper.update(null, updateWrapper);
        //bonusOrderMapper.updateBizStatusUserIDMemberId(bonusPoolId, userId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());

    }

    public void deleteManyAsync(LocalDateTime clearEndTime, LocalDateTime expireTime, long projectId, long userId, long memberId) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getProjectId, projectId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getMemberId, memberId)
                .eq(ProjectExpireBonus::getClearEndTime, clearEndTime)
                .eq(ProjectExpireBonus::getExpireTime, expireTime);
        projectExpireBonusMapper.delete(queryWrapper);
    }

    public void logDeleteManyAsync(LocalDateTime clearEndTime, LocalDateTime expireTime, long projectId, long userId) {
        projectExpireBonusMapper.updateManyAsyncBizStatus(projectId, userId, clearEndTime, expireTime, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void logDeleteStartIdEndId(Long bonusPoolId, Long startId, Long endId) {
        projectExpireBonusMapper.updateBizStatusBegIdEndId(bonusPoolId, startId, endId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void deleteManyAsync(List<Long> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.in(ProjectExpireBonus::getId, ids);
        projectExpireBonusMapper.delete(queryWrapper);
    }

    public void logDeleteManyAsync(List<Long> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        projectExpireBonusMapper.updateBizStatusIds(ids, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void deleteOne(long id) {
        projectExpireBonusMapper.deleteById(id);
    }

    public void logDeleteOne(long id) {
        projectExpireBonusMapper.updateBizStatusId(id, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }


    //endregion

    //@Transactional(rollbackFor = Exception.class)
    public void insertUpdate_r(ProjectExpireBonus projectExpireBonus) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getProjectId, projectExpireBonus.getProjectId())
                .eq(ProjectExpireBonus::getUserId, projectExpireBonus.getUserId())
                //.eq(ProjectExpireBonus::getMemberId, projectExpireBonus.getMemberId())
                .eq(ProjectExpireBonus::getClearEndTime, projectExpireBonus.getClearEndTime())
                .eq(ProjectExpireBonus::getExpireTime, projectExpireBonus.getExpireTime())
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        ProjectExpireBonus selectOne = projectExpireBonusMapper.selectOne(queryWrapper);
        if (selectOne != null) {
            var mySurplusBonus = selectOne.getSurplusBonus().add(projectExpireBonus.getSurplusBonus());
            projectExpireBonus.setId(selectOne.getId());
            projectExpireBonus.setSurplusBonus(mySurplusBonus);
            projectExpireBonusMapper.updateById(projectExpireBonus);
        } else {
            projectExpireBonusMapper.insert(projectExpireBonus);
        }
    }

    public void insertUpdate(ProjectExpireBonus projectExpireBonus) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getProjectId, projectExpireBonus.getProjectId())
                .eq(ProjectExpireBonus::getUserId, projectExpireBonus.getUserId())
                //.eq(ProjectExpireBonus::getMemberId, projectExpireBonus.getMemberId())
                .eq(ProjectExpireBonus::getClearEndTime, projectExpireBonus.getClearEndTime())
                .eq(ProjectExpireBonus::getExpireTime, projectExpireBonus.getExpireTime())
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        ProjectExpireBonus selectOne = projectExpireBonusMapper.selectOne(queryWrapper);
        if (selectOne != null) {
            projectExpireBonus.setId(selectOne.getId());
            projectExpireBonusMapper.updateById(projectExpireBonus);
        } else {
            projectExpireBonusMapper.insert(projectExpireBonus);
        }
    }

    public void updateById(long id, BigDecimal surplusBonus, LocalDateTime updateTime) {
        ProjectExpireBonus update = new ProjectExpireBonus();
        update.setId(id);
        update.setSurplusBonus(surplusBonus);
        update.setUpdateTime(updateTime);
        projectExpireBonusMapper.updateById(update);
    }

    public void updateIncurplusBonusById(long id, BigDecimal surplusBonus, LocalDateTime updateTime) {
        ProjectExpireBonus selectById = projectExpireBonusMapper.selectById(id);
        if (selectById == null) {
            return;
        }
        ProjectExpireBonus update = new ProjectExpireBonus();
        update.setId(id);
        update.setSurplusBonus(selectById.getSurplusBonus().add(surplusBonus));
        update.setUpdateTime(updateTime);
        projectExpireBonusMapper.updateById(update);
    }

    //@Transactional(rollbackFor = Exception.class)
    public void updateByQuery(long bonusPoolId, ProjectExpireBonus expireBonus, LocalDateTime currentTime, BonusOrderTask obj, BigDecimal surplusBonus) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getProjectId, expireBonus.getProjectId())
                .eq(ProjectExpireBonus::getUserId, expireBonus.getProjectId())
                //.eq(ProjectExpireBonus::getMemberId, expireBonus.getMemberId())
                .eq(ProjectExpireBonus::getClearEndTime, expireBonus.getClearEndTime())
                .eq(ProjectExpireBonus::getExpireTime, expireBonus.getExpireTime())
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        ProjectExpireBonus selectOne = projectExpireBonusMapper.selectOne(queryWrapper);
        ProjectExpireBonus update = new ProjectExpireBonus();
        update.setBonusPoolId(bonusPoolId);
        update.setProjectId(expireBonus.getProjectId());
        update.setUserId(expireBonus.getUserId());
        update.setMemberId(expireBonus.getMemberId());
        update.setClearEndTime(expireBonus.getClearEndTime());
        update.setExpireTime(expireBonus.getExpireTime());
        update.setBizStatus(BizStatusEnum.NORMAL.getCode());
        update.setMobile(obj.getMobile());
        update.setCardNo(obj.getCardNo());
        update.setCreateTime(currentTime);
        update.setSurplusBonus(surplusBonus);
        update.setUpdateTime(currentTime);
        update.setBonusClearRuleVersion(expireBonus.getBonusClearRuleVersion());
        update.setBonusClearRuleId(expireBonus.getBonusClearRuleId());
        update.setGroupId(expireBonus.getGroupId());
        if (selectOne != null) {
            update.setId(selectOne.getId());
            projectExpireBonusMapper.updateById(update);
        } else {

            projectExpireBonusMapper.insert(update);
        }
    }

    public Long minId(Long bonusPoolId) {
        Long minId = projectExpireBonusMapper.selectMinId(bonusPoolId);
        if (minId == null) {
            return 0L;
        }
        return minId;
//        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
//        queryWrapper.gt(ProjectExpireBonus::getId, 0);
//        if (bonusPoolId != null) {
//            queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId);
//        }
//        queryWrapper.orderByAsc(ProjectExpireBonus::getId);
//        queryWrapper.last("limit 1");
//        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(list)) {
//            return Long.valueOf(0);
//        }
//        return list.get(0).getId();
    }

    public Long maxId(Long bonusPoolId) {
//        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
//        queryWrapper.gt(ProjectExpireBonus::getId, 0);
//        if (bonusPoolId != null) {
//            queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId);
//        }
//        queryWrapper.orderByDesc(ProjectExpireBonus::getId);
//
//        queryWrapper.last("limit 1");
//        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(list)) {
//            return Long.valueOf(0);
//        }
//        return list.get(0).getId();
        Long minId = projectExpireBonusMapper.selectMaxId(bonusPoolId);
        if (minId == null) {
            return 0L;
        }
        return minId;
    }


    public Long minId() {
//        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
//        queryWrapper.gt(ProjectExpireBonus::getId, 0);
//        queryWrapper.orderByAsc(ProjectExpireBonus::getId);
////        Page<ProjectExpireBonus> page = new Page<>(1, 1);
////        Page<ProjectExpireBonus> memberPreDePage = projectExpireBonusMapper.selectPage(page, queryWrapper);
////        List<ProjectExpireBonus> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(list)) {
//            return Long.valueOf(0);
//        }
//        return list.get(0).getId();
        Long minId = projectExpireBonusMapper.selectMinId(null);
        if (minId == null) {
            return 0L;
        }
        return minId;
    }

    public Long maxId() {
//        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
//        queryWrapper.gt(ProjectExpireBonus::getId, 0);
//        queryWrapper.orderByDesc(ProjectExpireBonus::getId);
////        Page<ProjectExpireBonus> page = new Page<>(1, 1);
////        Page<ProjectExpireBonus> memberPreDePage = projectExpireBonusMapper.selectPage(page, queryWrapper);
////        List<ProjectExpireBonus> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(list)) {
//            return Long.valueOf(0);
//        }
//        return list.get(0).getId();
        Long minId = projectExpireBonusMapper.selectMaxId(null);
        if (minId == null) {
            return 0L;
        }
        return minId;
    }

    public List<ProjectExpireBonus> getProjectExpireBonusRemoveListIds(long minId, long maxId) {
        LocalDateTime updateTime = LocalDateTime.now();
        updateTime = updateTime.plusDays(-30);
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .le(ProjectExpireBonus::getUpdateTime, updateTime)
                .gt(ProjectExpireBonus::getId, minId)
                .le(ProjectExpireBonus::getId, maxId);
        queryWrapper.select(ProjectExpireBonus::getId);
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }


    public List<ProjectExpireBonus> getProjectExpireBonusList(long bonusPoolId, long minId, long maxId, LocalDateTime expireTime) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .gt(ProjectExpireBonus::getId, minId)
                .le(ProjectExpireBonus::getId, maxId)
                .le(ProjectExpireBonus::getExpireTime, expireTime)
                .isNotNull(ProjectExpireBonus::getExpireTime)
                //.ne(ProjectExpireBonus::getExpireTime, null)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }


    public List<ProjectExpireBonus> getProjectExpireBonusListIds(long bonusPoolId, long minId, long maxId) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .gt(ProjectExpireBonus::getId, minId)
                .le(ProjectExpireBonus::getId, maxId);
        queryWrapper.select(ProjectExpireBonus::getId);
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<ProjectExpireBonus> getListBasicClearOne(Long bonusPoolId, List<Long> projectIds, LocalDateTime dateTime) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .le(ProjectExpireBonus::getExpireTime, dateTime)
                .in(ProjectExpireBonus::getProjectId, projectIds)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .isNotNull(ProjectExpireBonus::getExpireTime);
//        Page<ProjectExpireBonus> page = new Page<>(1, 1);
//        Page<ProjectExpireBonus> memberPreDePage = projectExpireBonusMapper.selectPage(page, queryWrapper);
//        List<ProjectExpireBonus> list = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }


    public List<ProjectExpireBonus> getProjectExpireBonusClearRemindList(long bonusPoolId, long minId, long maxId, LocalDateTime expireTime) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .gt(ProjectExpireBonus::getId, minId)
                .le(ProjectExpireBonus::getId, maxId)
                .ge(ProjectExpireBonus::getExpireTime, expireTime)
                .lt(ProjectExpireBonus::getExpireTime, expireTime.plusDays(1))
                .gt(ProjectExpireBonus::getSurplusBonus, 0)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        return list;
    }

    public TwoTuple<BigDecimal, List<Long>> curExpireScoreBasic(long bonusPoolId, long userId, Long memberId, LocalDateTime expireTime, boolean isExpireTimeGte) {
        LambdaQueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<ProjectExpireBonus>().lambda();
        queryWrapper.eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .lt(ProjectExpireBonus::getExpireTime, expireTime.plusDays(1))
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (memberId != null) {
            queryWrapper.eq(ProjectExpireBonus::getMemberId, memberId);
        }
        if (isExpireTimeGte) {
            queryWrapper.ge(ProjectExpireBonus::getExpireTime, expireTime);
        }
        queryWrapper.select(ProjectExpireBonus::getSurplusBonus, ProjectExpireBonus::getId, ProjectExpireBonus::getProjectId);
        List<ProjectExpireBonus> list = projectExpireBonusMapper.selectList(queryWrapper);
        List<Long> listproject = new ArrayList<>();
        BigDecimal sumSurplusBonus = new BigDecimal(BigInteger.ZERO);
        if (!CollectionUtils.isEmpty(list)) {
            sumSurplusBonus = list.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            listproject = list.stream().map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
            //return sumSurplusBonus;
        }
        return TupleUtil.tuple(sumSurplusBonus, listproject);
        //return new BigDecimal("0");
    }

    public List<ExpiryBonus> selectExpiryBonus(Long bonusPoolId) {
        return projectExpireBonusMapper.selectExpiryBonus(bonusPoolId);
    }

    public List<ExpiryBonus> selectExpiryBonus(Long bonusPoolId, LocalDateTime beginTime, LocalDateTime endTime) {
        return projectExpireBonusMapper.selectExpiryBonusRange(bonusPoolId, beginTime, endTime);
    }
}
