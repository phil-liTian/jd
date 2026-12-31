package com.jd.mallcoo.cardvoucher.clientapp.service.objmapping;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetDetailByIDModel;
import com.jd.mallcoo.cardvoucher.coupon.model.GetCVIDetailByIDAndUserModel;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CouponMapping {
    CouponMapping INSTANCE = getMapper(CouponMapping.class);

    GetDetailByIDModel toModel(GetCVIDetailByIDAndUserModel m);
}
