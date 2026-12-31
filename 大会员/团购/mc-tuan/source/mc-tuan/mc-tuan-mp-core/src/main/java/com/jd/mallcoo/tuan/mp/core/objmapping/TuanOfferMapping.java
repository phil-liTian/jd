package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.mp.contract.response.TuanOfferDto;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface TuanOfferMapping {
    TuanOfferMapping INSTANCE = getMapper(TuanOfferMapping.class);

    TuanOfferDto toDto(TuanOffer data);

    List<TuanOfferDto> toDto(List<TuanOffer> data);

    Pager<TuanOfferDto> toDto(Pager<TuanOffer> data);

    TuanOffer toPojo(TuanOfferDto data);
}
