package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.OrderGoodsInfoDto;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface OrderGoodsInfoMapping {
    OrderGoodsInfoMapping INSTANCE = getMapper(OrderGoodsInfoMapping.class);

    OrderGoodsInfoDto toDto(OrderGoodsInfo data);

    List<OrderGoodsInfoDto> toDto(List<OrderGoodsInfo> data);
}
