package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusStatementCollect;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 积分对账单统计  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2021-01-13
 */
public interface BonusStatementCollectMapper extends BaseMapper<BonusStatementCollect> {

    boolean updateBatchByReportId(@Param("reportId") Long reportId, @Param("bizStatus") int bizStatus);
}
