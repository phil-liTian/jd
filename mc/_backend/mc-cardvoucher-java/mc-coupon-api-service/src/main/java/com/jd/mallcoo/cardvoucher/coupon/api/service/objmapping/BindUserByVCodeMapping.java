package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.BindUserByVCodeModel;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface BindUserByVCodeMapping {

    BindUserByVCodeMapping INSTANCE = getMapper(BindUserByVCodeMapping.class);

    /**
     * CardVoucherInfoV2 → BindUserByVCodeModel
     * <p>
     * couponID ← id，sendNodeID ← sendNodeId
     */
    @Mapping(target = "couponID", source = "id")
    @Mapping(target = "sendNodeID", source = "sendNodeId")
    BindUserByVCodeModel toModel(CardVoucherInfoV2 info);
}
