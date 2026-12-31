package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.ConsBonusStatistics;
import org.apache.ibatis.annotations.Param;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.util.List;

/**
 * <p>
 * 消费积分上限统计 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2024-05-09
 */
public interface ConsBonusStatisticsMapper extends BaseMapper<ConsBonusStatistics> {

    /**
     * 查出用户所有统计记录
     */
    List<ConsBonusStatistics> GetConsBonusStatisticsList(@Param("userId") Long userId,
                                                         @Param("projectId") Long projectId,
                                                         @Param("categoryId") Long categoryId,
                                                         @Param("shopId") Long shopId,
                                                         @Param("statDateYear") LocalDate statDateYear,
                                                         @Param("statDateMonth") LocalDate statDateMonth,
                                                         @Param("statDateDay") LocalDate statDateDay);

    /**
     * 查询是否存在
     */
    boolean isExistConsBonusStatistics(@Param("userId") Long userId,
                                       @Param("bizId") Long bizId,
                                       @Param("statDate") LocalDate statDate,
                                       @Param("statisticType") Integer statisticType,
                                       @Param("ruleType") Integer ruleType
    );

    int consBonusStatisticsInc(@Param("id") Long id, @Param("statBonus") BigDecimal statBonus, @Param("statAmount") BigDecimal statAmount, @Param("statCount") BigDecimal statCount);

    int consBonusStatisticsInc2(@Param("projectId") Long projectId,
                                @Param("userId") Long userId,
                                @Param("bizId") Long bizId,
                                @Param("statDate") LocalDate statDate,
                                @Param("statisticType") Integer statisticType,
                                @Param("ruleType") Integer ruleType, @Param("statBonus") BigDecimal statBonus, @Param("statAmount") BigDecimal statAmount, @Param("statCount") BigDecimal statCount
    );
}

