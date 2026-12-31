package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.ConsumeUserActivityPeriod;
import com.jd.mallcoo.crm.repository.dao.ConsumeUserActivityPeriodMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ConsumeUserActivityPeriodRepo {
    @Resource
    private ConsumeUserActivityPeriodMapper mapper;

    public ConsumeUserActivityPeriod GetOneByLimitType(long projectID, LocalDate localDate, int code, long userID, Long activityRuleID) {
        LambdaQueryWrapper<ConsumeUserActivityPeriod> queryWrapper = new QueryWrapper<ConsumeUserActivityPeriod>().lambda();
        queryWrapper.eq(ConsumeUserActivityPeriod::getProjectId, projectID)
                .eq(ConsumeUserActivityPeriod::getLimiteType, code)
                .eq(ConsumeUserActivityPeriod::getBonusActivityRuleId, activityRuleID)
                .eq(ConsumeUserActivityPeriod::getUserId, userID)
                .eq(ConsumeUserActivityPeriod::getBizStatus, BizStatusEnum.NORMAL.getCode());

        if (localDate != null) {
            queryWrapper.eq(ConsumeUserActivityPeriod::getStatDate, localDate);
        }
        return mapper.selectOne(queryWrapper.last("limit 1"));
    }

    public ConsumeUserActivityPeriod selectOneByQuery(Long groupId, Long bonusPoolId, Long userId, int limiteType, LocalDate time, Long activityRuleId) {
        LambdaQueryWrapper<ConsumeUserActivityPeriod> queryWrapper = new QueryWrapper<ConsumeUserActivityPeriod>().lambda();
        queryWrapper.eq(ConsumeUserActivityPeriod::getGroupId, groupId);
        queryWrapper.eq(ConsumeUserActivityPeriod::getBonusPoolId, bonusPoolId);
        queryWrapper.eq(ConsumeUserActivityPeriod::getUserId, userId);
        queryWrapper.eq(ConsumeUserActivityPeriod::getLimiteType, limiteType);
        if (time == null) {
            queryWrapper.isNull(ConsumeUserActivityPeriod::getStatDate);
        } else {
            queryWrapper.eq(ConsumeUserActivityPeriod::getStatDate, time);
        }
        queryWrapper.eq(ConsumeUserActivityPeriod::getBonusActivityRuleId, activityRuleId);
        queryWrapper.eq(ConsumeUserActivityPeriod::getBizStatus, BizStatusEnum.NORMAL.getCode());

        return mapper.selectOne(queryWrapper.last("limit 1"));
    }

    public int updateById(ConsumeUserActivityPeriod updateModel) {
        return mapper.updateById(updateModel);
    }

    public int updateBonusAndIncLimitCount(Long id, BigDecimal bonus) {
        return mapper.updateBonusAndIncLimitCount(id, bonus);
    }
    public int updateBonusAndIncLimitCount2(Long id, BigDecimal bonus, BigDecimal userAdditionalBonus) {
        return mapper.updateBonusAndIncLimitCount2(id, bonus, userAdditionalBonus);
    }

    public int insert(ConsumeUserActivityPeriod model) {
        return mapper.insert(model);
    }

}
