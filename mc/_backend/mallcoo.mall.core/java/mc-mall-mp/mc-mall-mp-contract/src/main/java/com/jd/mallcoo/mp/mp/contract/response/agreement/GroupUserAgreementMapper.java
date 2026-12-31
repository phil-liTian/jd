package com.jd.mallcoo.mp.mp.contract.response.agreement;

import com.jd.mallcoo.mp.common.enums.DataSource;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupCustomAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupPrivacyAgreementAuthHistory;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreementConfig;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * GroupUserAgreement 实体与 DTO 之间的映射器
 */
@Mapper
public interface GroupUserAgreementMapper {

    GroupUserAgreementMapper INSTANCE = Mappers.getMapper(GroupUserAgreementMapper.class);

    /**
     * 将实体转换为DTO
     *
     * @param entity 实体对象
     * @return DTO对象
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "mapStatusToDesc")
    GroupUserAgreementDTO toDTO(GroupUserAgreement entity);

    /**
     * 将实体转换为DTO
     *
     * @param entity 实体对象
     * @return DTO对象
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "mapStatusToDesc")
    GroupUserAgreementConfigDTO toConfigDTO(GroupUserAgreementConfig entity);

    /**
     * 将实体转换为DTO
     *
     * @param entity 实体对象
     * @return DTO对象
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "mapStatusToDesc")
    GroupCustomAgreementDTO toCustomAgreementDTO(GroupCustomAgreement entity);

    /**
     * 将实体转换为DTO
     *
     * @param entity 实体对象
     * @return DTO对象
     */
    @Mapping(target = "dataSourceDesc", source = "dataSource", qualifiedByName = "mapDataSourceToDesc")
    GroupPrivacyAgreementAuthHistoryDTO toPrivacyAuthHistoryDTO(GroupPrivacyAgreementAuthHistory entity);

    /**
     * 批量转换实体列表为DTO列表
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<GroupUserAgreementDTO> toDTOList(List<GroupUserAgreement> entityList);

    /**
     * 批量转换实体列表为DTO列表
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<GroupCustomAgreementDTO> toCustomAgreementDTOList(List<GroupCustomAgreement> entityList);

    /**
     * 批量转换实体列表为DTO列表
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<GroupPrivacyAgreementAuthHistoryDTO> toPrivacyAuthHistoryDTOList(List<GroupPrivacyAgreementAuthHistory> entityList);

    /**
     * Status枚举转换为描述
     *
     * @param status 状态码
     * @return 描述
     */
    @Named("mapStatusToDesc")
    default String mapStatusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }

    /**
     * DataSource枚举转换为描述
     *
     * @param dataSource 数据来源码
     * @return 描述
     */
    @Named("mapDataSourceToDesc")
    default String mapDataSourceToDesc(Integer dataSource) {
        if (dataSource == null) {
            return null;
        }
        for (DataSource ds : DataSource.values()) {
            if (ds.getCode() == dataSource) {
                return ds.getDesc();
            }
        }
        return null;
    }
}