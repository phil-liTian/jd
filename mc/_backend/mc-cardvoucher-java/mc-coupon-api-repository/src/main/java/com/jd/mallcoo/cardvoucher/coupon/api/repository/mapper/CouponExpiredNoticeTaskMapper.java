package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券过期通知任务 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponExpiredNoticeTaskMapper extends BaseMapper<CouponExpiredNoticeTask> {
}
