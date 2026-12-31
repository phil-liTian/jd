package com.jd.mallcoo.cardvoucher.ts.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;

@DS(DynamicDsConst.COUPON_EXT)
public interface CouponCodeExportTaskMapper extends BaseMapper<CouponCodeExportTask> {
}
