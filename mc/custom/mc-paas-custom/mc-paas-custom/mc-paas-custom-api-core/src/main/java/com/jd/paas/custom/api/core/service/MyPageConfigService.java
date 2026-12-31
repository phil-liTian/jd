package com.jd.paas.custom.api.core.service;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.response.mypage.MyPageConfigDTO;
import com.jd.paas.custom.api.core.repository.mongo.spmall.mypage.MyPageCustomerServiceRepository;
import com.jd.paas.custom.api.core.repository.mongo.spmall.mypage.MyPageMiddleBannerRepository;
import com.jd.paas.custom.api.core.repository.mongo.spmall.mypage.MyPageNavigationRepository;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.pojo.mongo.mypage.MyPageCustomerService;
import com.jd.paas.custom.pojo.mongo.mypage.MyPageMiddleBanner;
import com.jd.paas.custom.pojo.mongo.mypage.MyPageNavigation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.List;
import java.util.stream.Collectors;

/**
 * "我的"页配置服务层
 */
@Slf4j
@Service
public class MyPageConfigService {

    @Autowired
    private MyPageMiddleBannerRepository middleBannerRepository;

    @Autowired
    private MyPageNavigationRepository navigationRepository;

    @Autowired
    private MyPageCustomerServiceRepository customerServiceRepository;

    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 查询"我的"页配置
     */
    public BizResult<MyPageConfigDTO> getMyPageConfig() {
        try {
            MyPageConfigDTO configDTO = new MyPageConfigDTO();

            // 查询腰部轮播图配置
            List<MyPageMiddleBanner> banners = middleBannerRepository.findAllValid();
            if (!CollectionUtils.isEmpty(banners)) {
                configDTO.setMiddleBanners(banners.stream()
                        .map(this::convertBannerToDTO)
                        .collect(Collectors.toList()));
            }

            // 查询列表导航配置
            List<MyPageNavigation> navigations = navigationRepository.findAllValid();
            if (!CollectionUtils.isEmpty(navigations)) {
                configDTO.setNavigations(navigations.stream()
                        .map(this::convertNavigationToDTO)
                        .collect(Collectors.toList()));
            }

            // 查询客服信息配置
            MyPageCustomerService customerService = customerServiceRepository.getCustomerServiceConfig();
            if (customerService != null) {
                configDTO.setCustomerService(convertCustomerServiceToDTO(customerService));
            }

            return BizResultUtil.success(configDTO);
        } catch (Exception e) {
            log.error("查询配置失败", e);
            return BizResultUtil.fail("查询配置失败: " + e.getMessage());
        }
    }

    /**
     * 转换轮播图实体为DTO
     */
    private MyPageConfigDTO.MiddleBannerItemDTO convertBannerToDTO(MyPageMiddleBanner banner) {
        MyPageConfigDTO.MiddleBannerItemDTO dto = new MyPageConfigDTO.MiddleBannerItemDTO();
        dto.setId(banner.getId());
        dto.setThumbnailUrl(banner.getThumbnailUrl());
        dto.setContentType(banner.getContentType());
        dto.setContentLink(banner.getContentLink());

        // 解析小程序配置JSON
        if (StringUtils.hasText(banner.getMiniProgramConfig())) {
            try {
                MyPageConfigDTO.MiniProgramConfigDTO config = objectMapper.readValue(
                        banner.getMiniProgramConfig(),
                        MyPageConfigDTO.MiniProgramConfigDTO.class
                );
                dto.setMiniProgramConfig(config);
            } catch (JsonProcessingException e) {
                log.warn("解析轮播图小程序配置JSON失败, bannerId={}", banner.getId(), e);
            }
        }

        dto.setSortOrder(banner.getSortOrder());
        return dto;
    }

    /**
     * 转换导航实体为DTO
     */
    private MyPageConfigDTO.NavigationItemDTO convertNavigationToDTO(MyPageNavigation navigation) {
        MyPageConfigDTO.NavigationItemDTO dto = new MyPageConfigDTO.NavigationItemDTO();
        dto.setId(navigation.getId());
        dto.setThumbnailUrl(navigation.getThumbnailUrl());
        dto.setButtonName(navigation.getButtonName());
        dto.setContentType(navigation.getContentType());
        dto.setContentLink(navigation.getContentLink());

        // 解析小程序配置JSON
        if (StringUtils.hasText(navigation.getMiniProgramConfig())) {
            try {
                MyPageConfigDTO.MiniProgramConfigDTO config = objectMapper.readValue(
                        navigation.getMiniProgramConfig(),
                        MyPageConfigDTO.MiniProgramConfigDTO.class
                );
                dto.setMiniProgramConfig(config);
            } catch (JsonProcessingException e) {
                log.warn("解析导航小程序配置JSON失败, navigationId={}", navigation.getId(), e);
            }
        }

        dto.setSortOrder(navigation.getSortOrder());
        return dto;
    }

    /**
     * 转换客服信息实体为DTO
     */
    private MyPageConfigDTO.CustomerServiceConfigDTO convertCustomerServiceToDTO(MyPageCustomerService customerService) {
        MyPageConfigDTO.CustomerServiceConfigDTO dto = new MyPageConfigDTO.CustomerServiceConfigDTO();
        dto.setServicePhone(customerService.getServicePhone());
        dto.setWorkingHours(customerService.getWorkingHours());
        return dto;
    }
}
