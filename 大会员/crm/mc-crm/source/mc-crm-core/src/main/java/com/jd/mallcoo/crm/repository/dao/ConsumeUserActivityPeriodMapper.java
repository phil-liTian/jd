package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.ConsumeUserActivityPeriod;
import org.apache.ibatis.annotations.Param;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * <p>
 * 消费活动规则-参与次数限制记录 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-18
 */
public interface ConsumeUserActivityPeriodMapper extends BaseMapper<ConsumeUserActivityPeriod> {
//    ConsumeUserActivityPeriod selectOneByQuery(@Param("groupId") Long groupId, @Param("bonusPoolId") Long bonusPoolId, @Param("userId") Long userId, @Param("limitNumType") Integer limitNumType, @Param("time") LocalDate time, @Param("activityRuleId") Long activityRuleId);
    int updateBonusAndIncLimitCount(@Param("id") Long id, @Param("bonus") BigDecimal bonus);
    int updateBonusAndIncLimitCount2(@Param("id") Long id, @Param("bonus") BigDecimal bonus,@Param("userAdditionalBonus") BigDecimal userAdditionalBonus);
}
