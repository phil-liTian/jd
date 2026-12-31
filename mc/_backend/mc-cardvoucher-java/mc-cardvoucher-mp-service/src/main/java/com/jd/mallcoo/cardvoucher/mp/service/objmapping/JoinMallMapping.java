package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface JoinMallMapping {
    JoinMallMapping INSTANCE = getMapper(JoinMallMapping.class);

    List<JoinMall> toModelList(List<com.jd.mallcoo.cardvoucher.entity.rule.JoinMall> list);
}
