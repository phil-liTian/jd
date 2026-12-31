package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.response.mall.MallQADto;
import com.jd.mallcoo.mp.mp.contract.response.mall.PhotoDto;
import com.jd.mallcoo.mp.pojo.entity.MallQA;
import com.jd.mallcoo.mp.pojo.entity.Photo;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MallQA 实体转 DTO Mapper
 */
@Mapper
public interface MallQAMapper {

    MallQAMapper INSTANCE = Mappers.getMapper(MallQAMapper.class);

    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "sourceTypeDesc", source = "sourceType", qualifiedByName = "sourceTypeToDesc")
    MallQADto toDto(MallQA mallQA);

    List<MallQADto> toDtoList(List<MallQA> mallQAList);

    @Mapping(target = "photoUrl", source = "url")
    PhotoDto photoToPhotoDto(Photo photo);

    @Named("statusToDesc")
    default String statusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }

    @Named("sourceTypeToDesc")
    default String sourceTypeToDesc(Integer sourceType) {
        if (sourceType == null) {
            return null;
        }
        // 1.用户端，2.客服台
        switch (sourceType) {
            case 1:
                return "用户端";
            case 2:
                return "客服台";
            default:
                return null;
        }
    }
}