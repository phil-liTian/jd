package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.DonationCouponInfoModel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CouponAffiliateMapping {

    CouponAffiliateMapping INSTANCE = getMapper(CouponAffiliateMapping.class);

    DonationCouponInfoModel toModel(CouponAffiliateV2 info);

}
