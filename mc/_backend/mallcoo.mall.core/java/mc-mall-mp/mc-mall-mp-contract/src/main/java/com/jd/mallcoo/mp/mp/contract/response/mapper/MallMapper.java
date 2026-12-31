package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.response.mall.LocationDto;
import com.jd.mallcoo.mp.mp.contract.response.mall.MallDto;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import com.jd.mallcoo.mp.mp.contract.response.shop.MallDetailDto;
import com.jd.mallcoo.mp.pojo.entity.Loc;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Mall 实体转 DTO Mapper
 * 使用 MapStruct 进行对象映射
 * 注意：DTO字段名与Entity保持一致，大部分字段可自动映射
 */
@Mapper
public interface MallMapper {

    MallMapper INSTANCE = Mappers.getMapper(MallMapper.class);

    /**
     * Mall Entity 转 MallDto
     * 由于DTO字段名与Entity完全一致，MapStruct可自动映射大部分字段
     * 仅需处理复杂类型或需要转换的字段
     */
    @Mapping(target = "location", source = "location", qualifiedByName = "locToLocationDto")
    @Mapping(target = "mapTopLeftLoc", source = "mapTopLeftLoc", qualifiedByName = "locToLocationDto")
    @Mapping(target = "mapBottomRightLoc", source = "mapBottomRightLoc", qualifiedByName = "locToLocationDto")
    MallDTO toDto(Mall mall);

    /**
     * 批量转换 Mall 列表到 MallDto 列表
     */
    List<MallDTO> toDtoList(List<Mall> mallList);

    /**
     * Mall Entity 转 MallDetailDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "floorList", ignore = true)
    @Mapping(target = "blockList", ignore = true)
    @Mapping(target = "location", source = "location", qualifiedByName = "locToLocationDto")
    MallDetailDto toMallDetailDto(Mall mall);

    @Named("locToLocationDto")
    default LocationDto locToLocationDto(Loc loc) {
        return LocMapper.INSTANCE.toDto(loc);
    }

    /**
     * Status 枚举转描述
     */
    @Named("statusToDesc")
    default String statusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }
}