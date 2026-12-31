package com.jd.mallcoo.mp.pojo.dto;

import com.jd.mallcoo.mp.common.enums.StateEnum;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * PQRLocation Mapper
 */
@Mapper
public interface PQRLocationMapper {

    PQRLocationMapper INSTANCE = Mappers.getMapper(PQRLocationMapper.class);

    /**
     * PQRLocation Entity 转 PQRLocationDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "businessTypeDesc", source = "businessType", qualifiedByName = "businessTypeToDesc")
    PQRLocationDto toDTO(PQRLocation location);

    List<PQRLocationDto> toDTOList(List<PQRLocation> locations);

    // ==================== 枚举转描述转换方法 ====================

    @Named("statusToDesc")
    default String statusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        for (StateEnum type : StateEnum.values()) {
            if (type.getCode() == status) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("businessTypeToDesc")
    default String businessTypeToDesc(Integer businessType) {
        if (businessType == null) {
            return null;
        }
        for (com.jd.mallcoo.mp.common.enums.pqrt.QrBusinessType type : com.jd.mallcoo.mp.common.enums.pqrt.QrBusinessType.values()) {
            if (type.getCode() == businessType) {
                return type.getDesc();
            }
        }
        return null;
    }
}