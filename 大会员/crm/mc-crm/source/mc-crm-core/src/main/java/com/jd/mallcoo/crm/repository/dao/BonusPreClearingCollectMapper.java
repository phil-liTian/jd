package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusPreClearingCollect;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 积分清零预计算统计  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2021-01-20
 */
public interface BonusPreClearingCollectMapper extends BaseMapper<BonusPreClearingCollect> {

    boolean updateBatchByReportId(@Param("reportId") Long reportId, @Param("bizStatus") int bizStatus);
}
