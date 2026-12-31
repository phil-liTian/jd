package com.jd.mallcoo.mp.mp.contract.response.agreement;

import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.DataSource;
import com.jd.mallcoo.mp.pojo.entity.agreement.PrivacyAgreementAuthHistory;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 隐私协议授权历史 Mapper
 *
 * @author mallcoo
 */
@Mapper
public interface PrivacyAgreementAuthHistoryMapper {

    PrivacyAgreementAuthHistoryMapper INSTANCE = Mappers.getMapper(PrivacyAgreementAuthHistoryMapper.class);

    /**
     * Entity 转 DTO
     *
     * @param entity 隐私协议授权历史实体
     * @return 隐私协议授权历史DTO
     */
    @Mapping(target = "dataSourceDesc", source = "dataSource")
    PrivacyAgreementAuthHistoryDto toDTO(PrivacyAgreementAuthHistory entity);

    /**
     * 批量转换
     *
     * @param entityList 实体列表
     * @return DTO列表
     */
    List<PrivacyAgreementAuthHistoryDto> toDTOList(List<PrivacyAgreementAuthHistory> entityList);

    /**
     * 数据来源转描述
     *
     * @param dataSource 数据来源
     * @return 数据来源描述
     */
    default String mapDataSourceToDesc(Integer dataSource) {
        if (dataSource == null) {
            return null;
        }
        DataSource dsEnum = CommonEnum.getEnum(dataSource, DataSource.class);
        return dsEnum != null ? dsEnum.getDesc() : null;
    }
}