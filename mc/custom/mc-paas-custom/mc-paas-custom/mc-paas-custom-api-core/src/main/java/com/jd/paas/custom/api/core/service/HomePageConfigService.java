package com.jd.paas.custom.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.response.homepage.HomePageConfigDTO;
import com.jd.paas.custom.api.core.repository.mongo.spmall.homepage.BannerDurationConfigRepository;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.pojo.mongo.homepage.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 首页配置服务层
 */
@Service
public class HomePageConfigService {

    @Autowired
    private BannerDurationConfigRepository bannerDurationConfigRepository;

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 获取首页完整配置
     */
    public BizResult<HomePageConfigDTO> getHomePageConfig() {
        HomePageConfigDTO homePageConfig = new HomePageConfigDTO();

        // 1. 获取轮播图时长配置
        BannerDurationConfig durationConfig = bannerDurationConfigRepository.getBannerDurationConfig();
        if (durationConfig != null) {
            homePageConfig.setBannerDurationConfig(convertToBannerDurationConfigDTO(durationConfig));
        }

        // 2. 获取顶部轮播图列表（按SortOrder排序）
        List<TopBanner> topBannerList = getAllActiveData(TopBanner.class);
        homePageConfig.setTopBannerList(topBannerList.stream()
                .map(this::convertToTopBannerDTO)
                .collect(Collectors.toList()));

        // 3. 获取腰部轮播广告列表
        List<MiddleBanner> middleBannerList = getAllActiveData(MiddleBanner.class);
        homePageConfig.setMiddleBannerList(middleBannerList.stream()
                .map(this::convertToMiddleBannerDTO)
                .collect(Collectors.toList()));

        // 4. 获取金刚位列表
        List<KingKongButton> kingKongButtonList = getAllActiveData(KingKongButton.class);
        homePageConfig.setKingKongButtonList(kingKongButtonList.stream()
                .map(this::convertToKingKongButtonDTO)
                .collect(Collectors.toList()));

        // 5. 获取横向列表导航列表
        List<HorizontalNav> horizontalNavList = getAllActiveData(HorizontalNav.class);
        homePageConfig.setHorizontalNavList(horizontalNavList.stream()
                .map(this::convertToHorizontalNavDTO)
                .collect(Collectors.toList()));

        // 6. 获取综合服务列表
        List<ComprehensiveService> comprehensiveServiceList = getAllActiveData(ComprehensiveService.class);
        homePageConfig.setComprehensiveServiceList(comprehensiveServiceList.stream()
                .map(this::convertToComprehensiveServiceDTO)
                .collect(Collectors.toList()));

        // 7. 获取通用固底列表
        List<BottomBar> bottomBarList = getAllActiveData(BottomBar.class);
        homePageConfig.setBottomBarList(bottomBarList.stream()
                .map(this::convertToBottomBarDTO)
                .collect(Collectors.toList()));

        return BizResultUtil.success(homePageConfig);
    }

    /**
     * 通用方法：获取所有有效数据（未删除且Status=1），按SortOrder排序
     */
    private <T> List<T> getAllActiveData(Class<T> entityClass) {
        Criteria criteria = Criteria.where("IsDel").is(false).and("Status").is(1);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        return mongoTemplate.find(query, entityClass);
    }

    // DTO转换方法
    private HomePageConfigDTO.BannerDurationConfigDTO convertToBannerDurationConfigDTO(BannerDurationConfig entity) {
        HomePageConfigDTO.BannerDurationConfigDTO dto = new HomePageConfigDTO.BannerDurationConfigDTO();
        dto.setTopBannerDuration(entity.getTopBannerDuration());
        dto.setMiddleBannerDuration(entity.getMiddleBannerDuration());
        return dto;
    }

    private HomePageConfigDTO.TopBannerDTO convertToTopBannerDTO(TopBanner entity) {
        HomePageConfigDTO.TopBannerDTO dto = new HomePageConfigDTO.TopBannerDTO();
        dto.setId(entity.getId());
        dto.setThumbnailUrl(entity.getThumbnailUrl());
        dto.setContentType(entity.getContentType());
        dto.setContentLink(entity.getContentLink());
        dto.setSortOrder(entity.getSortOrder());
        return dto;
    }

    private HomePageConfigDTO.MiddleBannerDTO convertToMiddleBannerDTO(MiddleBanner entity) {
        HomePageConfigDTO.MiddleBannerDTO dto = new HomePageConfigDTO.MiddleBannerDTO();
        dto.setId(entity.getId());
        dto.setThumbnailUrl(entity.getThumbnailUrl());
        dto.setContentType(entity.getContentType());
        dto.setContentLink(entity.getContentLink());
        dto.setSortOrder(entity.getSortOrder());
        return dto;
    }

    private HomePageConfigDTO.KingKongButtonDTO convertToKingKongButtonDTO(KingKongButton entity) {
        HomePageConfigDTO.KingKongButtonDTO dto = new HomePageConfigDTO.KingKongButtonDTO();
        dto.setId(entity.getId());
        dto.setThumbnailUrl(entity.getThumbnailUrl());
        dto.setButtonName(entity.getButtonName());
        dto.setContentType(entity.getContentType());
        dto.setContentLink(entity.getContentLink());
        dto.setSortOrder(entity.getSortOrder());
        return dto;
    }

    private HomePageConfigDTO.HorizontalNavDTO convertToHorizontalNavDTO(HorizontalNav entity) {
        HomePageConfigDTO.HorizontalNavDTO dto = new HomePageConfigDTO.HorizontalNavDTO();
        dto.setId(entity.getId());
        dto.setThumbnailUrl(entity.getThumbnailUrl());
        dto.setButtonName(entity.getButtonName());
        dto.setContentType(entity.getContentType());
        dto.setContentLink(entity.getContentLink());
        dto.setSortOrder(entity.getSortOrder());
        return dto;
    }

    private HomePageConfigDTO.ComprehensiveServiceDTO convertToComprehensiveServiceDTO(ComprehensiveService entity) {
        HomePageConfigDTO.ComprehensiveServiceDTO dto = new HomePageConfigDTO.ComprehensiveServiceDTO();
        dto.setId(entity.getId());
        dto.setThumbnailUrl(entity.getThumbnailUrl());
        dto.setButtonName(entity.getButtonName());
        dto.setContentType(entity.getContentType());
        dto.setContentLink(entity.getContentLink());
        dto.setSortOrder(entity.getSortOrder());
        return dto;
    }

    private HomePageConfigDTO.BottomBarDTO convertToBottomBarDTO(BottomBar entity) {
        HomePageConfigDTO.BottomBarDTO dto = new HomePageConfigDTO.BottomBarDTO();
        dto.setId(entity.getId());
        dto.setThumbnailUrl(entity.getThumbnailUrl());
        dto.setButtonName(entity.getButtonName());
        dto.setContentType(entity.getContentType());
        dto.setContentLink(entity.getContentLink());
        dto.setSortOrder(entity.getSortOrder());
        return dto;
    }
}
