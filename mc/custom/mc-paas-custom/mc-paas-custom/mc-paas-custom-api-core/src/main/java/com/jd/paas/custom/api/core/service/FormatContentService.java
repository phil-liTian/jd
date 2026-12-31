package com.jd.paas.custom.api.core.service;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.response.formatcontent.FormatContentDetailDTO;
import com.jd.paas.custom.api.contract.response.formatcontent.FormatContentListDTO;
import com.jd.paas.custom.api.core.repository.mongo.formatcontent.FormatContentRepository;
import com.jd.paas.custom.api.core.repository.mongo.formatcontent.FormatImageGroupItemRepository;
import com.jd.paas.custom.api.core.repository.mongo.formatcontent.FormatImageGroupRepository;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.pojo.mongo.formatcontent.FormatContent;
import com.jd.paas.custom.pojo.mongo.formatcontent.FormatImageGroup;
import com.jd.paas.custom.pojo.mongo.formatcontent.FormatImageGroupItem;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 业态内容管理服务层
 */
@Slf4j
@Service
public class FormatContentService {

    @Autowired
    private FormatContentRepository formatContentRepository;

    @Autowired
    private FormatImageGroupRepository imageGroupRepository;

    @Autowired
    private FormatImageGroupItemRepository imageGroupItemRepository;

    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 获取业态列表
     */
    public BizResult<List<FormatContentListDTO>> getFormatContentList() {
        try {
            List<FormatContent> contents = formatContentRepository.findAllValid();
            List<FormatContentListDTO> result = contents.stream()
                    .map(this::convertToListDTO)
                    .collect(Collectors.toList());
            return BizResultUtil.success(result);
        } catch (Exception e) {
            log.error("查询业态列表失败", e);
            return BizResultUtil.fail("查询业态列表失败: " + e.getMessage());
        }
    }

    /**
     * 获取业态详情
     */
    public BizResult<FormatContentDetailDTO> getFormatContentDetail(Long id) {
        try {
            FormatContent content = formatContentRepository.findById(id);
            if (content == null) {
                return BizResultUtil.fail("业态不存在");
            }

            FormatContentDetailDTO detailDTO = convertToDetailDTO(content);

            // 查询组图模块
            List<FormatImageGroup> imageGroups = imageGroupRepository.findByFormatContentId(id);
            if (!CollectionUtils.isEmpty(imageGroups)) {
                List<Long> imageGroupIds = imageGroups.stream()
                        .map(FormatImageGroup::getId)
                        .collect(Collectors.toList());

                // 查询所有组图项
                List<FormatImageGroupItem> allItems = imageGroupItemRepository.findByImageGroupIds(imageGroupIds);

                // 按组图模块ID分组
                Map<Long, List<FormatImageGroupItem>> itemsMap = allItems.stream()
                        .collect(Collectors.groupingBy(FormatImageGroupItem::getImageGroupId));

                // 转换组图模块DTO
                List<FormatContentDetailDTO.ImageGroupDTO> imageGroupDTOs = imageGroups.stream()
                        .map(group -> {
                            FormatContentDetailDTO.ImageGroupDTO dto = convertImageGroupToDTO(group);
                            // 设置该组图模块的图片项
                            List<FormatImageGroupItem> items = itemsMap.get(group.getId());
                            if (!CollectionUtils.isEmpty(items)) {
                                dto.setItems(items.stream()
                                        .map(this::convertImageGroupItemToDTO)
                                        .collect(Collectors.toList()));
                            }
                            return dto;
                        })
                        .collect(Collectors.toList());

                detailDTO.setImageGroups(imageGroupDTOs);
            }

            return BizResultUtil.success(detailDTO);
        } catch (Exception e) {
            log.error("查询业态详情失败", e);
            return BizResultUtil.fail("查询业态详情失败: " + e.getMessage());
        }
    }

    /**
     * 转换为列表DTO
     */
    private FormatContentListDTO convertToListDTO(FormatContent content) {
        FormatContentListDTO dto = new FormatContentListDTO();
        dto.setId(content.getId());
        dto.setMainTitle(content.getMainTitle());
        return dto;
    }

    /**
     * 转换为详情DTO
     */
    private FormatContentDetailDTO convertToDetailDTO(FormatContent content) {
        FormatContentDetailDTO dto = new FormatContentDetailDTO();
        dto.setId(content.getId());
        dto.setMainTitle(content.getMainTitle());
        dto.setBackgroundImage(content.getBackgroundImage());
        dto.setIntroTitle(content.getIntroTitle());
        dto.setIntroDescription(content.getIntroDescription());
        dto.setImageGroups(new ArrayList<>());
        return dto;
    }

    /**
     * 转换组图模块为DTO
     */
    private FormatContentDetailDTO.ImageGroupDTO convertImageGroupToDTO(FormatImageGroup imageGroup) {
        FormatContentDetailDTO.ImageGroupDTO dto = new FormatContentDetailDTO.ImageGroupDTO();
        dto.setId(imageGroup.getId());
        dto.setModuleName(imageGroup.getModuleName());
        dto.setCarouselDuration(imageGroup.getCarouselDuration());
        dto.setSortOrder(imageGroup.getSortOrder());
        dto.setItems(new ArrayList<>());
        return dto;
    }

    /**
     * 转换组图项为DTO
     */
    private FormatContentDetailDTO.ImageGroupItemDTO convertImageGroupItemToDTO(FormatImageGroupItem item) {
        FormatContentDetailDTO.ImageGroupItemDTO dto = new FormatContentDetailDTO.ImageGroupItemDTO();
        dto.setId(item.getId());
        dto.setThumbnailUrl(item.getThumbnailUrl());
        dto.setContentType(item.getContentType());
        dto.setContentLink(item.getContentLink());
        dto.setSortOrder(item.getSortOrder());

        // 解析小程序配置JSON
        if (StringUtils.hasText(item.getMiniProgramConfig())) {
            try {
                FormatContentDetailDTO.FormatMiniProgramConfigDTO config = objectMapper.readValue(
                        item.getMiniProgramConfig(),
                        FormatContentDetailDTO.FormatMiniProgramConfigDTO.class
                );
                dto.setMiniProgramConfig(config);
            } catch (JsonProcessingException e) {
                log.warn("解析组图项小程序配置JSON失败, itemId={}", item.getId(), e);
            }
        }

        return dto;
    }
}
