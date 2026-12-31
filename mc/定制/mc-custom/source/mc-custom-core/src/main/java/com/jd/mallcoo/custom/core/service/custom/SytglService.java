package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.cache.GuavaCacheHelper;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.sytgl.SytglParkingAggDto;
import com.jd.mallcoo.custom.contract.dto.sytgl.SytglTabDto;
import com.jd.mallcoo.custom.core.repository.mongo.sytgl.SytglMpTabRepository;
import com.jd.mallcoo.custom.core.repository.mongo.sytgl.SytglParkingAggConfigRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglMpTab;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglParkingAggConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.util.ArrayList;
import java.util.List;

/**
 * 三亚太古里 C 端只读查询 Service（Tab 配置 + 车场聚合页配置）
 * 使用 Guava 本地缓存（TTL 30 秒），避免每次请求直接查库。
 */
@Service
public class SytglService extends ServiceBase {

    // Guava 本地缓存命名空间与 TTL（30 秒）
    private static final String CACHE_NS_TAB = "SytglService.tabConfig";
    private static final String CACHE_NS_PARKING = "SytglService.parkingAggConfig";
    private static final Duration CACHE_TTL = Duration.ofSeconds(30);
    private static final long CACHE_MAX_SIZE = 2000L;

    @Autowired
    private SytglMpTabRepository sytglMpTabRepository;
    @Autowired
    private SytglParkingAggConfigRepository sytglParkingAggConfigRepository;

    /**
     * C 端查询 Tab 配置（树形结构）
     */
    public BizResult<List<SytglTabDto>> getTabConfig(BaseMallIDRequest request) {
        long mallId = request.getMallID();
        List<SytglTabDto> list = GuavaCacheHelper.computeIfAbsent(
                CACHE_NS_TAB, CACHE_TTL, CACHE_MAX_SIZE, mallId, this::loadTabConfig);
        return new BizResult<>(list);
    }

    /**
     * C 端查询车场聚合页配置
     */
    public BizResult<List<SytglParkingAggDto>> getParkingAggConfig(BaseMallIDRequest request) {
        long mallId = request.getMallID();
        List<SytglParkingAggDto> list = GuavaCacheHelper.computeIfAbsent(
                CACHE_NS_PARKING, CACHE_TTL, CACHE_MAX_SIZE, mallId, this::loadParkingAggConfig);
        return new BizResult<>(list);
    }

    /**
     * 回源查库并转换为 Tab DTO 列表。
     */
    private List<SytglTabDto> loadTabConfig(Long mallId) {
        List<SytglMpTab> tabs = sytglMpTabRepository.listByMallId(mallId);
        List<SytglTabDto> list = new ArrayList<>();
        if (tabs != null) {
            for (SytglMpTab tab : tabs) {
                SytglTabDto dto = new SytglTabDto();
                dto.setId(tab.getId());
                dto.setTabName(tab.getTabName());
                List<SytglTabDto.ItemDto> itemDtos = new ArrayList<>();
                if (tab.getItemList() != null) {
                    for (SytglMpTab.Item item : tab.getItemList()) {
                        SytglTabDto.ItemDto itemDto = new SytglTabDto.ItemDto();
                        itemDto.setId(item.getId());
                        itemDto.setImageUrl(item.getImageUrl());
                        itemDto.setTitle(item.getTitle());
                        itemDto.setSubTitle(item.getSubTitle());
                        itemDto.setLink(item.getLink());
                        itemDtos.add(itemDto);
                    }
                }
                dto.setItemList(itemDtos);
                list.add(dto);
            }
        }
        return list;
    }

    /**
     * 回源查库并转换为车场聚合 DTO 列表。
     */
    private List<SytglParkingAggDto> loadParkingAggConfig(Long mallId) {
        List<SytglParkingAggConfig> configs = sytglParkingAggConfigRepository.listByMallId(mallId);
        List<SytglParkingAggDto> list = new ArrayList<>();
        if (configs != null) {
            for (SytglParkingAggConfig config : configs) {
                SytglParkingAggDto dto = new SytglParkingAggDto();
                dto.setId(config.getId());
                dto.setImageUrl(config.getImageUrl());
                dto.setLink(config.getLink());
                list.add(dto);
            }
        }
        return list;
    }
}