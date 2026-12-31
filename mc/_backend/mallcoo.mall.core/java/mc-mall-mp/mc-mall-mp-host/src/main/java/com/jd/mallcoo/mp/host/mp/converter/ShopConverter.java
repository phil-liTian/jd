package com.jd.mallcoo.mp.host.mp.converter;


import com.jd.mallcoo.mp.mp.contract.dto.ShopConfigDTO;
import com.jd.mallcoo.mp.mp.contract.dto.ShopDTO;
import com.jd.mallcoo.mp.mp.contract.response.mall.MallConfigDTO;
import com.jd.mallcoo.mp.mp.contract.response.mapper.MallMapper;
import com.jd.mallcoo.mp.mp.contract.response.shop.*;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopMapper;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 商户相关实体转换器
 * 使用 MapStruct ShopMapper 进行对象映射
 *
 * @author mallcoo
 */
@Component
public class ShopConverter {

    /**
     * Floor -> FloorDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public FloorDto toFloorDto(Floor floor) {
        return ShopMapper.INSTANCE.toFloorDto(floor);
    }

    /**
     * Floor列表 -> FloorDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<FloorDto> toFloorDtoList(List<Floor> floors) {
        return ShopMapper.INSTANCE.toFloorDtoList(floors);
    }

    /**
     * Block -> BlockDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public BlockDto toBlockDto(Block block) {
        return ShopMapper.INSTANCE.toBlockDto(block);
    }

    /**
     * Block列表 -> BlockDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<BlockDto> toBlockDtoList(List<Block> blocks) {
        return ShopMapper.INSTANCE.toBlockDtoList(blocks);
    }

    /**
     * MallCategory -> MallCategoryDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public MallCategoryDto toMallCategoryDto(MallCategory category) {
        return ShopMapper.INSTANCE.toMallCategoryDto(category);
    }

    /**
     * MallCategory列表 -> MallCategoryDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<MallCategoryDto> toMallCategoryDtoList(List<MallCategory> categories) {
        return ShopMapper.INSTANCE.toMallCategoryDtoList(categories);
    }

    /**
     * ShopFloor -> ShopFloorDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public ShopFloorDto toShopFloorDto(ShopFloor shopFloor) {
        return ShopMapper.INSTANCE.toShopFloorDto(shopFloor);
    }

    /**
     * ShopFloor列表 -> ShopFloorDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<ShopFloorDto> toShopFloorDtoList(List<ShopFloor> shopFloors) {
        return ShopMapper.INSTANCE.toShopFloorDtoList(shopFloors);
    }

    /**
     * TelPhone -> TelPhoneDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public TelPhoneDto toTelPhoneDto(TelPhone telPhone) {
        return ShopMapper.INSTANCE.toTelPhoneDto(telPhone);
    }

    /**
     * TelPhone列表 -> TelPhoneDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<TelPhoneDto> toTelPhoneDtoList(List<TelPhone> telPhones) {
        return ShopMapper.INSTANCE.toTelPhoneDtoList(telPhones);
    }

    /**
     * Shop -> ShopListItemDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public ShopListItemDTO toShopListItemDto(Shop shop) {
        return ShopMapper.INSTANCE.toDto(shop);
    }

    /**
     * Shop列表 -> ShopListItemDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<ShopListItemDTO> toShopListItemDtoList(List<Shop> shops) {
        return ShopMapper.INSTANCE.toDtoList(shops);
    }

    /**
     * Shop -> ShopDetailDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public ShopDetailDto toShopDetailDto(Shop shop) {
        if (shop == null) {
            return null;
        }
        ShopDetailDto dto = ShopMapper.INSTANCE.toShopDetailDto(shop);
        // 转换嵌套对象
        dto.setInnerLocation(toInnerLocDto(shop.getInnerLocation()));
        dto.setLocation(toShopLocationDto(shop.getLocation()));
        dto.setShopFloorList(toShopFloorDtoList(shop.getShopFloorList()));
        dto.setTelphoneList(toTelPhoneDtoList(shop.getTelphoneList()));
        return dto;
    }

    /**
     * Shop -> ShopSimpleDto
     * 使用 MapStruct ShopSimpleMapper 进行映射
     */
    public ShopSimpleDto toShopSimpleDto(Shop shop) {
        return ShopSimpleMapper.INSTANCE.toDto(shop);
    }

    /**
     * Shop列表 -> ShopSimpleDto列表
     * 使用 MapStruct ShopSimpleMapper 进行映射
     */
    public List<ShopSimpleDto> toShopSimpleDtoList(List<Shop> shops) {
        return ShopSimpleMapper.INSTANCE.toDtoList(shops);
    }

    /**
     * Mall -> MallDetailDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public MallDetailDto toMallDetailDto(Mall mall) {
        if (mall == null) {
            return null;
        }
        MallDetailDto dto = ShopMapper.INSTANCE.toMallDetailDto(mall);
        // 转换嵌套对象
        dto.setFloorList(toFloorDtoList(mall.getFloorList()));
        dto.setBlockList(toBlockDtoList(mall.getBlockList()));
        return dto;
    }

    /**
     * MallConfig -> MallConfigDto
     */
    public MallConfigDTO toMallConfigDto(MallConfig mallConfig) {
        if (mallConfig == null) {
            return null;
        }
        // TODO: 使用 MapStruct MallConfigMapper 进行映射
        return null;
    }

    /**
     * ShopConfig -> ShopConfigDetailDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public ShopConfigDetailDto toShopConfigDetailDto(ShopConfig shopConfig) {
        return ShopMapper.INSTANCE.toShopConfigDetailDto(shopConfig);
    }

    /**
     * InnerLoc -> InnerLocDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public InnerLocDto toInnerLocDto(InnerLoc innerLoc) {
        return ShopMapper.INSTANCE.toInnerLocDto(innerLoc);
    }

    /**
     * ShopLocation -> ShopLocationDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public ShopLocationDto toShopLocationDto(ShopLocation location) {
        return ShopMapper.INSTANCE.toShopLocationDto(location);
    }

    /**
     * FloorShop -> FloorShopDto
     * 使用 MapStruct ShopMapper 进行映射
     */
    public FloorShopDto toFloorShopDto(MallFloorPlan.FloorShop floorShop) {
        return ShopMapper.INSTANCE.toFloorShopDto(floorShop);
    }

    /**
     * FloorShop列表 -> FloorShopDto列表
     * 使用 MapStruct ShopMapper 进行映射
     */
    public List<FloorShopDto> toFloorShopDtoList(List<MallFloorPlan.FloorShop> floorShops) {
        return ShopMapper.INSTANCE.toFloorShopDtoList(floorShops);
    }

    // ==================== DTO/Request 转 Entity ====================

    /**
     * ShopDTO 转 Shop Entity
     */
    public Shop toEntity(ShopDTO dto) {
        if (dto == null) {
            return null;
        }
        return ShopMapper.INSTANCE.toEntity(dto);
    }

    /**
     * ShopConfigDTO 转 ShopConfig Entity
     */
    public ShopConfig toShopConfigEntity(ShopConfigDTO dto) {
        if (dto == null) {
            return null;
        }
        return ShopMapper.INSTANCE.toShopConfigEntity(dto);
    }
}