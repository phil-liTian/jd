package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券转赠信息 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponDonationInfoMapper extends BaseMapper<CouponDonationInfo> {
}
