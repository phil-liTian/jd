package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;


import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.PutInEntity;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface PutInCouponManageMapping {

    PutInCouponManageMapping INSTANCE = getMapper(PutInCouponManageMapping.class);

    PutInEntity toPutInEntity(PutInCouponManage putInCouponManage);

    @Mapping(target = "thirdPartyID", expression = "java(entity.getThirdPartyID() != null ? String.valueOf(entity.getThirdPartyID()) : null)")
    @Mapping(target = "thirdPartyItemID", expression = "java(entity.getThirdPartyItemID() != null ? String.valueOf(entity.getThirdPartyItemID()) : null)")
    PutInCouponManage toPutInCouponManage(PutInCouponEntity entity);
}
