package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.ProjectExpireBonusMapper;
import com.jd.mallcoo.crm.pojo.ProjectExpireBonus;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ProjectExpireBonusRepository extends ServiceImpl<ProjectExpireBonusMapper, ProjectExpireBonus> {
    @Resource
    private ProjectExpireBonusMapper projectExpireBonusMapper;

    public ProjectExpireBonus getOneByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId) {
        QueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ProjectExpireBonus::getExpireTime)
                .select(ProjectExpireBonus::getSurplusBonus, ProjectExpireBonus::getExpireTime)
                .last("limit 1");
        return projectExpireBonusMapper.selectOne(queryWrapper);
    }

    public List<ProjectExpireBonus> getListByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId, LocalDateTime expirTime) {
        QueryWrapper<ProjectExpireBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ProjectExpireBonus::getBonusPoolId, bonusPoolId)
                .eq(ProjectExpireBonus::getUserId, userId)
                .eq(ProjectExpireBonus::getExpireTime, expirTime)
                .eq(ProjectExpireBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ProjectExpireBonus::getExpireTime)
                .select(ProjectExpireBonus::getSurplusBonus, ProjectExpireBonus::getExpireTime);
        return projectExpireBonusMapper.selectList(queryWrapper);
    }

}
