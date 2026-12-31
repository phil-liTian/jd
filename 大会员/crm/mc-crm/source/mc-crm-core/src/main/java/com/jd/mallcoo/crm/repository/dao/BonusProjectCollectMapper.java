package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusProjectCollect;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 商场积分统计  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2021-01-13
 */
public interface BonusProjectCollectMapper extends BaseMapper<BonusProjectCollect> {

    boolean updateBatchByReportId(@Param("reportId") Long reportId, @Param("bizStatus") int bizStatus);
}
