package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.*;
import com.jd.mallcoo.mp.pojo.entity.*;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MallConfig 实体转 DTO Mapper
 */
@Mapper
public interface MallConfigMapper {

    MallConfigMapper INSTANCE = Mappers.getMapper(MallConfigMapper.class);

    // ===== 嵌套对象转换 =====

    ProductModuleDTO toProductModuleDTO(ProductModule entity);

    List<ProductModuleDTO> toProductModuleDTOList(List<ProductModule> entityList);

    PosTicketBonusDataDTO toPosTicketBonusDataDTO(PosTicketBonusData entity);

    List<PosTicketBonusDataDTO> toPosTicketBonusDataDTOList(List<PosTicketBonusData> entityList);

    InvoiceThresholdDataDTO toInvoiceThresholdDataDTO(InvoiceThresholdData entity);

    List<InvoiceThresholdDataDTO> toInvoiceThresholdDataDTOList(List<InvoiceThresholdData> entityList);

    ShopCollateDTO toShopCollateDTO(ShopCollate entity);

    List<ShopCollateDTO> toShopCollateDTOList(List<ShopCollate> entityList);

    // ===== MallConfig 主转换 =====

    /**
     * MallConfig Entity 转 MallConfigDTO
     */
    MallConfigDTO toDto(MallConfig config);

    /**
     * 批量转换 MallConfig 列表到 MallConfigDTO 列表
     */
    List<MallConfigDTO> toDtoList(List<MallConfig> configList);
}