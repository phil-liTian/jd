package com.jd.mallcoo.mp.mp.contract.response.agreement;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.request.agreement.UserAgreementConfigDTO;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreementConfig;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 用户协议配置 Mapper
 *
 * @author mallcoo
 */
@Mapper
public interface UserAgreementConfigMapper {

    UserAgreementConfigMapper INSTANCE = Mappers.getMapper(UserAgreementConfigMapper.class);

    /**
     * Entity 转 DTO
     *
     * @param entity 用户协议配置实体
     * @return 用户协议配置DTO
     */
    @Mapping(target = "statusDesc", source = "status")
    UserAgreementConfigDto toDTO(UserAgreementConfig entity);

    /**
     * 批量转换
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<UserAgreementConfigDto> toDTOList(List<UserAgreementConfig> entityList);

    /**
     * DTO 转 Entity
     *
     * @param dto 用户协议配置DTO
     * @return 用户协议配置实体
     */
    UserAgreementConfig toEntity(UserAgreementConfigDTO dto);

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
