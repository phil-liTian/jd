package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.OrderDto;
import com.jd.mallcoo.tuan.mp.contract.response.OrderViewModel;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface OrderMapping {
    OrderMapping INSTANCE = getMapper(OrderMapping.class);

    OrderDto toDto(Order data);

    List<OrderDto> toDto(List<Order> data);

    List<OrderViewModel> toViewDto(List<Order> data);
}
