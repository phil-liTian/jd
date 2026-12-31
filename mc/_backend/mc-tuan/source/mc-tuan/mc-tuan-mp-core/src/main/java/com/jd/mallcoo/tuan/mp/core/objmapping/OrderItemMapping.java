package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.OrderItemDto;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface OrderItemMapping {
    OrderItemMapping INSTANCE = getMapper(OrderItemMapping.class);

    OrderItemDto toDto(OrderItem data);

    List<OrderItemDto> toDto(List<OrderItem> data);
}
