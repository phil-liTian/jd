package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import com.jd.mallcoo.crm.pojo.Consume;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 消费积分记录 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface ConsBonusHistoryMapper extends BaseMapper<ConsBonusHistory> {

    List<ConsBonusHistoryWrapper> selectWrapperList(ConsBonusHistoryPageQueryParam param);

    long selectWrapperCount(ConsBonusHistoryPageQueryParam param);

    ConsBonusHistory selectOneByTradeId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("tradeId") String tradeId);
}
