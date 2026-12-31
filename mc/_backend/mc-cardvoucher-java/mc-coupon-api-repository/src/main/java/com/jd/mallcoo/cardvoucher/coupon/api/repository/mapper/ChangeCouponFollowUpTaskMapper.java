package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 变更券后续任务 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface ChangeCouponFollowUpTaskMapper extends BaseMapper<ChangeCouponFollowUpTask> {
}
