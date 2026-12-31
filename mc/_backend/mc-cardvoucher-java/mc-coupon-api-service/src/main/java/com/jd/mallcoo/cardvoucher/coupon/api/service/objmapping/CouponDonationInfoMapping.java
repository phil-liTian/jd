package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.GetDonationInfoByNoModel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CouponDonationInfoMapping {

    CouponDonationInfoMapping INSTANCE = getMapper(CouponDonationInfoMapping.class);

    /**
     * CouponDonationInfo → GetDonationInfoByNoModel
     * <p>
     * ignore 字段由 service 层手动装配：
     * - NodeID / NodeName：来自请求入参 + CardVoucherRuleOrg
     */
    @Mapping(target = "nodeID", ignore = true)
    @Mapping(target = "nodeName", ignore = true)
    @Mapping(target = "bestowLogo", ignore = true)
    @Mapping(target = "donationCouponInfo", ignore = true)
    GetDonationInfoByNoModel toModel(CouponDonationInfo info);

    CouponDonationInfo toInfo(CardVoucherInfo info);

    /**
     * CardVoucherInfoV2 → CouponDonationInfo
     * <p>
     * 仅 type 等同名字段自动映射，其余字段（cviid/cvrid/bestowUserID/bestowName/bestowMobile）
     * 由调用方手动赋值
     */
    CouponDonationInfo toInfo(CardVoucherInfoV2 info);
}
