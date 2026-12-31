package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.jd.mallcoo.mp.common.enums.ShopLeaseType;
import com.jd.mallcoo.mp.common.enums.ShopMode;
import com.jd.mallcoo.mp.common.enums.ShopType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.dto.ShopConfigDTO;
import com.jd.mallcoo.mp.mp.contract.dto.ShopDTO;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.common.WeixinRelay;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Shop 实体转 ShopListItemDto Mapper
 * 使用 MapStruct 进行对象映射
 */
@Mapper
public interface ShopMapper {

    ShopMapper INSTANCE = Mappers.getMapper(ShopMapper.class);

    /**
     * Shop Entity 转 ShopListItemDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "shopTypeDesc", source = "shopType", qualifiedByName = "shopTypeToDesc")
    @Mapping(target = "shopModeDesc", source = "shopMode", qualifiedByName = "shopModeToDesc")
    @Mapping(target = "shopLeaseTypeDesc", source = "shopLeaseType", qualifiedByName = "shopLeaseTypeToDesc")
    @Mapping(target = "opStatusDesc", source = "opStatus", qualifiedByName = "opStatusToDesc")
    ShopListItemDTO toDto(Shop shop);

    /**
     * 批量转换 Shop 列表到 ShopListItemDto 列表
     */
    List<ShopListItemDTO> toDtoList(List<Shop> shops);

    /**
     * Shop Entity 转 ShopDetailDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "shopTypeDesc", source = "shopType", qualifiedByName = "shopTypeToDesc")
    @Mapping(target = "shopModeDesc", source = "shopMode", qualifiedByName = "shopModeToDesc")
    @Mapping(target = "shopLeaseTypeDesc", source = "shopLeaseType", qualifiedByName = "shopLeaseTypeToDesc")
    @Mapping(target = "opStatusDesc", source = "opStatus", qualifiedByName = "opStatusToDesc")
    ShopDetailDto toShopDetailDto(Shop shop);

    /**
     * 批量转换 Shop 列表到 ShopDetailDto 列表
     */
    List<ShopDetailDto> toShopDetailDtoList(List<Shop> shops);

    /**
     * ShopConfig Entity 转 ShopConfigDetailDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "weixinRelay", source = "weixinRelay", qualifiedByName = "weixinRelayToDto")
    ShopConfigDetailDto toShopConfigDetailDto(ShopConfig shopConfig);

    /**
     * 批量转换 ShopConfig 列表到 ShopConfigDetailDto 列表
     */
    List<ShopConfigDetailDto> toShopConfigDetailDtoList(List<ShopConfig> shopConfigs);

    @Named("weixinRelayToDto")
    default WeixinRelayDto weixinRelayToDto(WeixinRelay weixinRelay) {
        if (weixinRelay == null) {
            return null;
        }
        WeixinRelayDto dto = new WeixinRelayDto();
        dto.setTitle(weixinRelay.getTitle());
        dto.setDesc(weixinRelay.getContent());
        dto.setLink(null);
        dto.setImgUrl(weixinRelay.getPhoto());
        dto.setIsEnable(null);
        return dto;
    }

    /**
     * Floor Entity 转 FloorDto
     */
    FloorDto toFloorDto(Floor floor);

    /**
     * 批量转换 Floor 列表到 FloorDto 列表
     */
    List<FloorDto> toFloorDtoList(List<Floor> floors);

    /**
     * Block Entity 转 BlockDto
     */
    BlockDto toBlockDto(Block block);

    /**
     * 批量转换 Block 列表到 BlockDto 列表
     */
    List<BlockDto> toBlockDtoList(List<Block> blocks);

    /**
     * MallCategory Entity 转 MallCategoryDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    MallCategoryDto toMallCategoryDto(MallCategory category);

    /**
     * 批量转换 MallCategory 列表到 MallCategoryDto 列表
     */
    List<MallCategoryDto> toMallCategoryDtoList(List<MallCategory> categories);

    /**
     * MallCategoryDto 转 MallCategory Entity
     */
    MallCategory toMallCategoryEntity(MallCategoryDto dto);

    /**
     * ShopFloor Entity 转 ShopFloorDto
     */
    ShopFloorDto toShopFloorDto(ShopFloor shopFloor);

    /**
     * 批量转换 ShopFloor 列表到 ShopFloorDto 列表
     */
    List<ShopFloorDto> toShopFloorDtoList(List<ShopFloor> shopFloors);

    ShopFloor toShopFloor(ShopFloorDto dto);

    List<ShopFloor> toShopFloorList(List<ShopFloorDto> dtos);

    /**
     * TelPhone Entity 转 TelPhoneDto
     */
    TelPhoneDto toTelPhoneDto(TelPhone telPhone);

    /**
     * 批量转换 TelPhone 列表到 TelPhoneDto 列表
     */
    List<TelPhoneDto> toTelPhoneDtoList(List<TelPhone> telPhones);

    TelPhone toTelPhone(TelPhoneDto dto);

    List<TelPhone> toTelPhoneList(List<TelPhoneDto> dtos);

    /**
     * InnerLoc Entity 转 InnerLocDto
     */
    @Mapping(target = "x", source = "x")
    @Mapping(target = "y", source = "y")
    InnerLocDto toInnerLocDto(InnerLoc innerLoc);

    /**
     * ShopLocation Entity 转 ShopLocationDto
     */
    @Mapping(target = "longitude", source = "longitude")
    @Mapping(target = "latitude", source = "latitude")
    ShopLocationDto toShopLocationDto(ShopLocation location);

    /**
     * Mall Entity 转 MallDetailDto
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "statusToDesc")
    @Mapping(target = "floorList", ignore = true)
    @Mapping(target = "blockList", ignore = true)
    MallDetailDto toMallDetailDto(Mall mall);

    /**
     * MallFloorPlan.FloorShop Entity 转 FloorShopDto
     */
    FloorShopDto toFloorShopDto(MallFloorPlan.FloorShop floorShop);

    /**
     * 批量转换 MallFloorPlan.FloorShop 列表到 FloorShopDto 列表
     */
    List<FloorShopDto> toFloorShopDtoList(List<MallFloorPlan.FloorShop> floorShops);

    // ==================== DTO 转 Entity ====================

    Shop toEntity(ShopDTO dto);

    ShopDTO toDTO(Shop shop);

    /**
     * ShopConfigDTO 转 ShopConfig Entity
     */
    ShopConfig toShopConfigEntity(ShopConfigDTO dto);

    // ==================== 枚举转描述转换方法 ====================

    @Named("statusToDesc")
    default String statusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }

    @Named("shopTypeToDesc")
    default String shopTypeToDesc(Integer shopType) {
        if (shopType == null) {
            return null;
        }
        for (ShopType type : ShopType.values()) {
            if (type.getCode() == shopType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("shopModeToDesc")
    default String shopModeToDesc(Integer shopMode) {
        if (shopMode == null) {
            return null;
        }
        for (ShopMode mode : ShopMode.values()) {
            if (mode.getCode() == shopMode) {
                return mode.getDesc();
            }
        }
        return null;
    }

    @Named("shopLeaseTypeToDesc")
    default String shopLeaseTypeToDesc(Integer shopLeaseType) {
        if (shopLeaseType == null) {
            return null;
        }
        for (ShopLeaseType type : ShopLeaseType.values()) {
            if (type.getCode() == shopLeaseType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("opStatusToDesc")
    default String opStatusToDesc(Integer opStatus) {
        if (opStatus == null) {
            return null;
        }
        switch (opStatus) {
            case 0:
                return "未营业";
            case 1:
                return "营业中";
            case 2:
                return "暂停营业";
            default:
                return null;
        }
    }
}
