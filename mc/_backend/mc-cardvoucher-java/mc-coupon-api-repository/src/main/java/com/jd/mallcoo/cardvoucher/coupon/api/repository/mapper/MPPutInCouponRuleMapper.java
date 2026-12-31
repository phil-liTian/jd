package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * MP投放券规则 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON)
public interface MPPutInCouponRuleMapper extends BaseMapper<MPPutInCouponRule> {
}
