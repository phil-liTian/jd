package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetTPVCodeInfoListModel;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ThirdPartyVCodeMapping {
    ThirdPartyVCodeMapping INSTANCE = getMapper(ThirdPartyVCodeMapping.class);

    List<GetTPVCodeInfoListModel> toGetTPVCodeInfoListModel(List<ThirdPartyVCode> list);
}
