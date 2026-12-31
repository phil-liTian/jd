package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.ConsBonusHistoryUserDayCountEntity;
import com.jd.mallcoo.crm.domain.ConsBonusUpdateByTradeIdParam;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

public interface ConsBonusHistoryMapper extends BaseMapper<ConsBonusHistory> {
    int updateByTradeId(ConsBonusUpdateByTradeIdParam param);

    ConsBonusHistory selectOnByTradeId(@Param("groupId") Long groupId, @Param("refId") String refId);

    ConsBonusHistory selectOneByTradeIds(@Param("projectId") Long projectID, @Param("tradeIds") List<String> tradeIds);
    ConsBonusHistoryUserDayCountEntity getConsBonusHistoryUserDayCount(@Param("memberPoolId")long memberPoolId,
                                                                       @Param("userId")long userId,
                                                                       @Param("startTime")LocalDateTime startTime,
                                                                       @Param("endTime")LocalDateTime endTime,
                                                                       @Param("shopIds")List<Long> shopIds,
                                                                       @Param("projectIds")List<Long> projectIds,
                                                                       @Param("notShopIds")List<Long> notShopIds,
                                                                       @Param("notProjectIds")List<Long> notProjectIds);
}
