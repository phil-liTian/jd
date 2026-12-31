package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.domain.ProjectBasicTotalBonusUpdateParam;
import com.jd.mallcoo.crm.domain.SurplusBonus;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.ProjectBasicTotalBonus;
import com.jd.mallcoo.crm.repository.dao.ProjectBasicTotalBonusMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class ProjectBasicTotalBonusRepository {
    @Resource
    private ProjectBasicTotalBonusMapper projectBasicTotalBonusMapper;

    /**
     * 查询会员某项目上的基础积分
     *
     * @param projectId
     * @param userId
     * @return
     */
    public ProjectBasicTotalBonus getMember(long projectId, long userId) {
        LambdaQueryWrapper<ProjectBasicTotalBonus> queryWrapper = new QueryWrapper<ProjectBasicTotalBonus>().lambda();
        queryWrapper.eq(ProjectBasicTotalBonus::getUserId, userId)
                //.eq(ProjectBasicTotalBonus::getMemberId, memberId)
                .eq(ProjectBasicTotalBonus::getProjectId, projectId)
                .eq(ProjectBasicTotalBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        //queryWrapper.select(ProjectBasicTotalBonus::getProduceBonus);
        ProjectBasicTotalBonus bonusOrders = projectBasicTotalBonusMapper.selectOne(queryWrapper);
        return bonusOrders;
    }

    public void updateMany(Long bonusPoolId, Long projectId, Long userId, Long memberId, BigDecimal surplusBonus, LocalDateTime currentTime, Long isInc) {
        ProjectBasicTotalBonusUpdateParam updateParam = new ProjectBasicTotalBonusUpdateParam();
        updateParam.setBusinessPoolId(bonusPoolId);
        updateParam.setMemberId(memberId);
        updateParam.setMemberId(null);
        updateParam.setId(null);
        updateParam.setUpdateTime(currentTime);
        updateParam.setUserId(userId);
        updateParam.setSurplusBonus(surplusBonus);
        updateParam.setProjectId(projectId);
        updateParam.setIsInc(isInc);
        projectBasicTotalBonusMapper.updateOneMany(updateParam);
    }

    public void insert(ProjectBasicTotalBonus obj) {
        projectBasicTotalBonusMapper.insert(obj);
    }

    public void updateone(Long id, BigDecimal surplusBonus, LocalDateTime currentTime, Long isInc) {
        ProjectBasicTotalBonusUpdateParam updateParam = new ProjectBasicTotalBonusUpdateParam();
        updateParam.setBusinessPoolId(null);
        updateParam.setMemberId(null);
        updateParam.setId(id);
        updateParam.setUpdateTime(currentTime);
        updateParam.setUserId(null);
        updateParam.setSurplusBonus(surplusBonus);
        updateParam.setIsInc(isInc);
        projectBasicTotalBonusMapper.updateOneMany(updateParam);
    }

    public void updateone(ProjectBasicTotalBonus update) {
        projectBasicTotalBonusMapper.updateById(update);
    }

    public void deleteManyAsync(long bonusPoolId, long userId) {
        LambdaQueryWrapper<ProjectBasicTotalBonus> queryWrapper = new QueryWrapper<ProjectBasicTotalBonus>().lambda();
        queryWrapper.eq(ProjectBasicTotalBonus::getBusinessPoolId, bonusPoolId)
                .eq(ProjectBasicTotalBonus::getUserId, userId);
        //.eq(ProjectBasicTotalBonus::getMemberId, memberId);
        projectBasicTotalBonusMapper.delete(queryWrapper);
    }

    public void deleteListAsync(Long bonusPoolId, List<Long> userIds) {
        LambdaQueryWrapper<ProjectBasicTotalBonus> queryWrapper = new QueryWrapper<ProjectBasicTotalBonus>().lambda();
        queryWrapper.eq(ProjectBasicTotalBonus::getBusinessPoolId, bonusPoolId)
                .in(ProjectBasicTotalBonus::getUserId, userIds);
        projectBasicTotalBonusMapper.delete(queryWrapper);
    }

    public List<SurplusBonus> selectTotalSurplusBonus(Long bonusPoolId) {
        return projectBasicTotalBonusMapper.selectTotalSurplusBonus(bonusPoolId);
    }
}
