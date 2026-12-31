package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.vo.MallSimple;
import com.jd.mallcoo.pojo.mongo.biz.MallConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface MallConfigMapping {
    MallConfigMapping INSTANCE = Mappers.getMapper(MallConfigMapping.class);

    List<MallSimple> toMallSimpleList(List<MallConfig> entities);
}
