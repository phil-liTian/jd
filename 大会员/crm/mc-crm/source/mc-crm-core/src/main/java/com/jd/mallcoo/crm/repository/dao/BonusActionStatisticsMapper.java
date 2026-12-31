package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusActionStatistics;
import org.apache.ibatis.annotations.Param;

import java.math.BigDecimal;

/**
 * @author zzc
 */
public interface BonusActionStatisticsMapper extends BaseMapper<BonusActionStatistics> {
    /**
     * 更新积分和累计次数
     *
     * @param id
     * @param bonus
     * @return
     */
    int updateBonusAndCount(@Param("id") Long id, @Param("bonus") BigDecimal bonus);

    int updateBonusAndIncCount(@Param("id") Long id, @Param("bonus") BigDecimal bonus, @Param("count") Integer count);

    int incBonusAndIncCount(@Param("id") Long id, @Param("bonus") BigDecimal incBonus, @Param("count") Integer incCount);
}