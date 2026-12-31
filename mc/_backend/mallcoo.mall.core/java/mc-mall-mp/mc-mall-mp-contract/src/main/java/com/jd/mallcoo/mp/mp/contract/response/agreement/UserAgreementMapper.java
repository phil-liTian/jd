package com.jd.mallcoo.mp.mp.contract.response.agreement;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreement;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 用户协议 Mapper
 *
 * @author mallcoo
 */
@Mapper
public interface UserAgreementMapper {

    UserAgreementMapper INSTANCE = Mappers.getMapper(UserAgreementMapper.class);

    /**
     * Entity 转 DTO
     *
     * @param entity 用户协议实体
     * @return 用户协议DTO
     */
    @Mapping(target = "statusDesc", source = "status")
    @Mapping(target = "mallId", source = "mallID")
    UserAgreementDto toDTO(UserAgreement entity);

    /**
     * DTO 转 Entity
     *
     * @param dto 用户协议DTO
     * @return 用户协议实体
     */
    @Mapping(target = "mallID", source = "mallId")
    UserAgreement toEntity(UserAgreementDto dto);

    /**
     * 批量转换
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<UserAgreementDto> toDTOList(List<UserAgreement> entityList);

    /**
     * 状态转描述
     *
     * @param status 状态
     * @return 状态描述
     */
    @Named("mapStatusToDesc")
    default String mapStatusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }
}