package com.jd.mallcoo.mp.mp.contract.response.mallgroup;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 商场 Mapper
 *
 * @author mallcoo
 */
@Mapper
public interface MallMapper {

    MallMapper INSTANCE = Mappers.getMapper(MallMapper.class);

    /**
     * Entity 转 DTO
     *
     * @param entity 商场实体
     * @return 商场DTO
     */
    @Mapping(target = "statusDesc", source = "status")
    MallDTO toDTO(Mall entity);

    /**
     * 批量转换
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<MallDTO> toDTOList(List<Mall> entityList);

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