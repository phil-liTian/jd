package com.jd.mallcoo.cardvoucher.clientapp.service.objmapping;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model.GetDonationInfoByNoDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.GetDonationInfoByNoModel;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CouponDonationMapping {
    CouponDonationMapping INSTANCE = getMapper(CouponDonationMapping.class);

    GetDonationInfoByNoDTO toGetDonationInfoByNoDTO(GetDonationInfoByNoModel model);
}
