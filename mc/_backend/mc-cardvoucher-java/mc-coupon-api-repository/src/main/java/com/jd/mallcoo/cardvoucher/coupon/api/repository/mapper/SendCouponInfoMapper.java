package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.SendCouponInfo;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 发券信息 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface SendCouponInfoMapper extends BaseMapper<SendCouponInfo> {
}
