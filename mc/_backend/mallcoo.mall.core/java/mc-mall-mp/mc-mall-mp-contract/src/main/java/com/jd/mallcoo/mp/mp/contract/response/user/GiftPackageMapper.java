package com.jd.mallcoo.mp.mp.contract.response.user;

import com.jd.mallcoo.mp.common.enums.StateEnum;
import com.jd.mallcoo.mp.pojo.entity.GiftPackage;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * GiftPackage 实体转 DTO Mapper
 */
@Mapper
public interface GiftPackageMapper {

    GiftPackageMapper INSTANCE = Mappers.getMapper(GiftPackageMapper.class);

    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    GiftPackageDTO toDto(GiftPackage giftPackage);

    List<GiftPackageDTO> toDtoList(List<GiftPackage> giftPackages);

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
}
