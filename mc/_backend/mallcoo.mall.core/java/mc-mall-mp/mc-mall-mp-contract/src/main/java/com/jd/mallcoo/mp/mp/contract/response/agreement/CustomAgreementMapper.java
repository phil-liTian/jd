package com.jd.mallcoo.mp.mp.contract.response.agreement;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.agreement.CustomAgreement;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 自定义协议 Mapper
 *
 * @author mallcoo
 */
@Mapper
public interface CustomAgreementMapper {

    CustomAgreementMapper INSTANCE = Mappers.getMapper(CustomAgreementMapper.class);

    /**
     * Entity 转 DTO
     *
     * @param entity 自定义协议实体
     * @return 自定义协议DTO
     */
    @Mapping(target = "statusDesc", source = "status")
    CustomAgreementDto toDTO(CustomAgreement entity);

    /**
     * 批量转换
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<CustomAgreementDto> toDTOList(List<CustomAgreement> entityList);

    /**
     * 状态转描述
     *
     * @param status 状态
     * @return 状态描述
     */
    default String mapStatusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }
}