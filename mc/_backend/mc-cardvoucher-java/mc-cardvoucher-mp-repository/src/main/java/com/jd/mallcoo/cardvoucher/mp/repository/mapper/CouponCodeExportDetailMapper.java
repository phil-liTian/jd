package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券码导出任务明细 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponCodeExportDetailMapper extends BaseMapper<CouponCodeExportDetail> {
}
