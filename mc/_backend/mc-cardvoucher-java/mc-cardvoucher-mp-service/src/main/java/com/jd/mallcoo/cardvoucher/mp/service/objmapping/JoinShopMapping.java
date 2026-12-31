package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.entity.rule.JoinMall;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface JoinShopMapping {
    JoinShopMapping INSTANCE = getMapper(JoinShopMapping.class);

    List<com.jd.mallcoo.cardvoucher.contract.entity.JoinShop> toModelList(List<JoinShop> list);

}
