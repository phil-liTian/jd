package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpireTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 卡券过期任务 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponExpireTaskMapper extends BaseMapper<CouponExpireTask> {
}
