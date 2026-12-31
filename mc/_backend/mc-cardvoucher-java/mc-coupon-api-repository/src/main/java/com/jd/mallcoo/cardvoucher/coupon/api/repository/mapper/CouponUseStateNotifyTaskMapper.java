package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券使用状态通知任务 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponUseStateNotifyTaskMapper extends BaseMapper<CouponUseStateNotifyTask> {
}
