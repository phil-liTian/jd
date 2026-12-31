package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.MakeCouponUserTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 制券用户任务 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface MakeCouponUserTaskMapper extends BaseMapper<MakeCouponUserTask> {
}
