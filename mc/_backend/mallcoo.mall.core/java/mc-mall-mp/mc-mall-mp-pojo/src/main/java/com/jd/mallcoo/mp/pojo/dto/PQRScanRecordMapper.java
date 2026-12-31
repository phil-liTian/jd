package com.jd.mallcoo.mp.pojo.dto;

import com.jd.mallcoo.mp.common.enums.ActivityType;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScanRecord;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * PQRScanRecord Mapper
 */
@Mapper
public interface PQRScanRecordMapper {

    PQRScanRecordMapper INSTANCE = Mappers.getMapper(PQRScanRecordMapper.class);

    /**
     * PQRScanRecord Entity 转 PQRScanRecordDTO
     */
    @Mapping(target = "businessTypeDesc", source = "businessType", qualifiedByName = "businessTypeToDesc")
    @Mapping(target = "activityTypeDesc", source = "activityType", qualifiedByName = "activityTypeToDesc")
    @Mapping(target = "statisticTypeDesc", source = "statisticType", qualifiedByName = "statisticTypeToDesc")
    PQRScanRecordDTO toDTO(PQRScanRecord record);

    List<PQRScanRecordDTO> toDTOList(List<PQRScanRecord> records);

    // ==================== 枚举转描述转换方法 ====================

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

    @Named("activityTypeToDesc")
    default String activityTypeToDesc(Integer activityType) {
        if (activityType == null) {
            return null;
        }
        for (ActivityType type : ActivityType.values()) {
            if (type.getCode() == activityType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("statisticTypeToDesc")
    default String statisticTypeToDesc(Integer statisticType) {
        if (statisticType == null) {
            return null;
        }
        switch (statisticType) {
            case 1:
                return "链接";
            case 2:
                return "扫码";
            default:
                return null;
        }
    }
}