package com.jd.mallcoo.cardvoucher.clientapp.service.objmapping;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.bind.model.BindUserByVCodeModel;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CouponBindUserMapping {
    CouponBindUserMapping INSTANCE = getMapper(CouponBindUserMapping.class);

    BindUserByVCodeModel toBindUserByVCodeModel(
            com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.BindUserByVCodeModel model);
}
