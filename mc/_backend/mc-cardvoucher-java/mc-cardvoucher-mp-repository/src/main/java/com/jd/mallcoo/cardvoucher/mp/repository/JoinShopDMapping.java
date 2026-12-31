package com.jd.mallcoo.cardvoucher.mp.repository;

import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface JoinShopDMapping {
    JoinShopDMapping INSTANCE = getMapper(JoinShopDMapping.class);

    List<com.jd.mallcoo.cardvoucher.contract.entity.JoinShop> toModelList(List<JoinShop> list);

}
