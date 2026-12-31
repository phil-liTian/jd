package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.MallCardSettingDTO;
import com.jd.mallcoo.mp.pojo.entity.MallCardSetting;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MallCardSetting 实体转 DTO Mapper
 */
@Mapper
public interface MallCardSettingMapper {

    MallCardSettingMapper INSTANCE = Mappers.getMapper(MallCardSettingMapper.class);

    /**
     * MallCardSetting Entity 转 MallCardSettingDTO
     */
    MallCardSettingDTO toDto(MallCardSetting setting);

    /**
     * 批量转换 MallCardSetting 列表到 MallCardSettingDTO 列表
     */
    List<MallCardSettingDTO> toDtoList(List<MallCardSetting> settingList);
}