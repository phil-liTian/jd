package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.RefundOrderItemDto;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderItem;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface RefundOrderItemMapping {
    RefundOrderItemMapping INSTANCE = getMapper(RefundOrderItemMapping.class);

    RefundOrderItemDto toDto(RefundOrderItem data);

    List<RefundOrderItemDto> toDto(List<RefundOrderItem> data);
}
