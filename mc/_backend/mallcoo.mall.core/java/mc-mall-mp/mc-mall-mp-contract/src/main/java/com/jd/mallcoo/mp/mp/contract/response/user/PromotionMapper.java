package com.jd.mallcoo.mp.mp.contract.response.user;

import com.jd.mallcoo.mp.common.enums.StateEnum;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Promotion 实体转 DTO Mapper
 */
@Mapper
public interface PromotionMapper {

    PromotionMapper INSTANCE = Mappers.getMapper(PromotionMapper.class);

    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    PromotionDTO toDto(Promotion promotion);

    List<PromotionDTO> toDtoList(List<Promotion> promotions);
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
