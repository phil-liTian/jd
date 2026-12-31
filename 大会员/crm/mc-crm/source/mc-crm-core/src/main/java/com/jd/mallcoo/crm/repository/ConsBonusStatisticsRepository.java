package com.jd.mallcoo.crm.repository;

import java.time.LocalDateTime;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.StatisticRuleTypeEnum;
import com.jd.mallcoo.crm.enums.StatisticTypeEnum;
import com.jd.mallcoo.crm.pojo.ConsBonusStatistics;
import com.jd.mallcoo.crm.repository.dao.ConsBonusStatisticsMapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.util.List;

@Repository
public class ConsBonusStatisticsRepository extends ServiceImpl<ConsBonusStatisticsMapper, ConsBonusStatistics> {
    @Resource
    private ConsBonusStatisticsMapper consBonusStatisticsMapper;

    /**
     * 查出用户所有统计记录
     */
    public List<ConsBonusStatistics> GetConsBonusStatisticsList(Long userId, Long projectId, Long categoryId, Long shopId, LocalDate statDateYear, LocalDate statDateMonth, LocalDate statDateDay) {
        List<ConsBonusStatistics> consBonusStatistics = consBonusStatisticsMapper.GetConsBonusStatisticsList(userId, projectId, categoryId, shopId, statDateYear, statDateMonth, statDateDay);
        return consBonusStatistics;
    }

    /**
     * 查询是否存在
     */
    public boolean isExistConsBonusStatistics(Long userId, Long bizId, LocalDate statDate, Integer statisticType, Integer ruleType) {
        boolean existConsBonusStatistics = consBonusStatisticsMapper.isExistConsBonusStatistics(userId, bizId, statDate, statisticType, ruleType);
        return existConsBonusStatistics;
    }

    public void UpdateConsBonusStatistics(long groupId, long bonusPoolId, long projectId, long userId, long bizId, LocalDate statDate, StatisticTypeEnum statisticTypeEnum, StatisticRuleTypeEnum ruleTypeEnum,
                                          BigDecimal bonus, BigDecimal amount) {
        LambdaQueryWrapper<ConsBonusStatistics> queryWrapper = new QueryWrapper<ConsBonusStatistics>().lambda();
        queryWrapper.eq(ConsBonusStatistics::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusStatistics::getStatisticType, statisticTypeEnum.getCode())
                .eq(ConsBonusStatistics::getProjectId, projectId)
                .eq(ConsBonusStatistics::getBizId, bizId)
                .eq(ConsBonusStatistics::getUserId, userId)
                .eq(ConsBonusStatistics::getRuleType, ruleTypeEnum.getCode())
                .eq(ConsBonusStatistics::getStatDate, statDate)
                .last("limit 1");

        ConsBonusStatistics myGrowthValueStatistics = consBonusStatisticsMapper.selectOne(queryWrapper);
        if (myGrowthValueStatistics == null) {
            //region consBonusStatistics 赋值
            var consBonusStatistics = new ConsBonusStatistics();
            //consBonusStatistics.setId(0L);
            consBonusStatistics.setGroupId(groupId);
            consBonusStatistics.setBonusPoolId(bonusPoolId);
            consBonusStatistics.setProjectId(projectId);
            consBonusStatistics.setCreaterId(0L);
            consBonusStatistics.setCreater("");
            consBonusStatistics.setCreateTime(LocalDateTime.now());
            consBonusStatistics.setUpdaterId(0L);
            consBonusStatistics.setUpdater("");
            consBonusStatistics.setUpdateTime(LocalDateTime.now());
            consBonusStatistics.setLatestTime(LocalDateTime.now());
            consBonusStatistics.setBizStatus(BizStatusEnum.NORMAL.getCode());
            consBonusStatistics.setIsDelete(0);
            consBonusStatistics.setUserId(userId);
            consBonusStatistics.setStatDate(statDate);
            consBonusStatistics.setStatisticType(statisticTypeEnum.getCode());
            consBonusStatistics.setRuleType(ruleTypeEnum.getCode());
            consBonusStatistics.setBizId(bizId);
            consBonusStatistics.setStatBonus(bonus);
            consBonusStatistics.setStatCount(new BigDecimal("1"));
            consBonusStatistics.setStatAmount(amount);
            consBonusStatisticsMapper.insert(consBonusStatistics);
            //endregion
        } else {
            consBonusStatisticsMapper.consBonusStatisticsInc(myGrowthValueStatistics.getId(), bonus, amount, new BigDecimal(1));
        }
    }

    public void consBonusStatisticsInc2(Long projectId, Long userId, Long bizId, LocalDate statDate, Integer statisticType, Integer ruleType, BigDecimal statBonus, BigDecimal statAmount, BigDecimal statCount) {
        consBonusStatisticsMapper.consBonusStatisticsInc2(projectId, userId, bizId, statDate, statisticType, ruleType, statBonus, statAmount, statCount);
    }

}
