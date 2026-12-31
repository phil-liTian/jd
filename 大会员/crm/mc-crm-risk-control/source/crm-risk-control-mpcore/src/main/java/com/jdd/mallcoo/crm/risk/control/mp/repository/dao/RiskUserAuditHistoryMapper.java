package com.jdd.mallcoo.crm.risk.control.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserAuditHistoryPageParam;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 异常用户审核历史  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
public interface RiskUserAuditHistoryMapper extends BaseMapper<RiskUserAuditHistory> {

    long countData(RiskUserAuditHistoryPageParam param);

    List<RiskUserAuditHistory> listData(RiskUserAuditHistoryPageParam param);

    long getAuditCount(@Param("groupId") Long groupId, @Param("projectId") Long projectId);
}
