package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券附属模板V2 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponAffiliateV2Mapper extends BaseMapper<CouponAffiliateV2> {
}
