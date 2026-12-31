package com.jd.mallcoo.mp.pojo.dto;

import com.jd.mallcoo.mp.common.enums.ActivityType;
import com.jd.mallcoo.mp.common.enums.ReplyType;
import com.jd.mallcoo.mp.common.enums.StateEnum;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRTemplateMessage;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRTemplateParam;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * PQRScene Mapper
 */
@Mapper
public interface PQRSceneMapper {

    PQRSceneMapper INSTANCE = Mappers.getMapper(PQRSceneMapper.class);

    /**
     * PQRScene Entity 转 PQRSceneDTO
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "businessTypeDesc", source = "businessType", qualifiedByName = "businessTypeToDesc")
    @Mapping(target = "replyTypeDesc", source = "replyType", qualifiedByName = "replyTypeToDesc")
    @Mapping(target = "activityTypeDesc", source = "activityType", qualifiedByName = "activityTypeToDesc")
    @Mapping(target = "weAppTypeDesc", source = "weAppType", qualifiedByName = "weAppTypeToDesc")
    PQRSceneDTO toDTO(PQRScene scene);

    List<PQRSceneDTO> toDTOList(List<PQRScene> scenes);

    /**
     * PQRTemplateMessage Entity 转 PQRTemplateMessageDto
     * 字段名同名，MapStruct 自动映射；DTO 上的 @JsonProperty 控制大驼峰 JSON 输出
     */
    PQRTemplateMessageDto toTemplateMessageDto(PQRTemplateMessage message);

    /**
     * PQRTemplateParam Entity 转 PQRTemplateParamDto
     */
    PQRTemplateParamDto toTemplateParamDto(PQRTemplateParam param);

    List<PQRTemplateParamDto> toTemplateParamDtoList(List<PQRTemplateParam> params);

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

    @Named("replyTypeToDesc")
    default String replyTypeToDesc(Integer replyType) {
        if (replyType == null) {
            return null;
        }
        for (ReplyType type : ReplyType.values()) {
            if (type.getCode() == replyType) {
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

    @Named("weAppTypeToDesc")
    default String weAppTypeToDesc(Integer weAppType) {
        if (weAppType == null) {
            return null;
        }
        switch (weAppType) {
            case 0:
                return "猫酷小程序";
            case 1:
                return "第三方小程序";
            default:
                return null;
        }
    }

    PQRScene toEntity(PQRSceneDTO model);
}