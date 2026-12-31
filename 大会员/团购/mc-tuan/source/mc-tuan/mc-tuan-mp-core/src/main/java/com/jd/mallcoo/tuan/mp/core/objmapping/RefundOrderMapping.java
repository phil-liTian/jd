package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.RefundOrderDto;
import com.jd.mallcoo.tuan.mp.contract.response.RefundOrderViewModel;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface RefundOrderMapping {
    RefundOrderMapping INSTANCE = getMapper(RefundOrderMapping.class);

    RefundOrderDto toDto(RefundOrder data);

    List<RefundOrderDto> toDto(List<RefundOrder> data);

    List<RefundOrderViewModel> toViewDto(List<RefundOrder> data);
}
