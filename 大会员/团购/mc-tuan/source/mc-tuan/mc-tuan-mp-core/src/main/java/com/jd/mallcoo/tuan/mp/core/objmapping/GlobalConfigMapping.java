package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.GlobalConfigDto;
import com.jd.mallcoo.tuan.mp.contract.response.OrderDto;
import com.jd.mallcoo.tuan.mp.contract.response.OrderViewModel;
import com.jd.mallcoo.tuan.mp.contract.response.SharingConfigDto;
import com.jd.mallcoo.tuan.pojo.mongo.GlobalConfig;
import com.jd.mallcoo.tuan.pojo.mongo.model.SharingConfig;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface GlobalConfigMapping {
    GlobalConfigMapping INSTANCE = getMapper(GlobalConfigMapping.class);

    GlobalConfigDto toDto(GlobalConfig data);

    SharingConfigDto toDto(SharingConfig data);

    GlobalConfig toPojo(GlobalConfigDto data);
}
