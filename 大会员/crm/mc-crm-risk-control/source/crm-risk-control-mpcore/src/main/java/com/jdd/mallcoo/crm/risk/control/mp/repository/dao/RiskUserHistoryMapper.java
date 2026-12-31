package com.jdd.mallcoo.crm.risk.control.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserHistoryPageParam;

import java.util.List;

/**
 * <p>
 * 用户黑白名单标记历史  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
public interface RiskUserHistoryMapper extends BaseMapper<RiskUserHistory> {

    long selectPageCount(RiskUserHistoryPageParam param);

    List<RiskUserHistory> selectPageList(RiskUserHistoryPageParam param);
}
