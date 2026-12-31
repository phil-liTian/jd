package com.jd.mallcoo.tuan.api.core.service;

import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.ActivityDetail;
import com.jd.mallcoo.tuan.api.contract.dto.GoodsMarktingInfo;
import com.jd.mallcoo.tuan.api.core.client.MarketingApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.GoodsDetail;
import com.jd.mallcoo.tuan.api.core.client.request.GetActivityGoodsListTocRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetGoodsActivityInfoListToCRequest;
import com.jd.mallcoo.tuan.api.core.client.response.GetGoodsActivityInfoListToCResponse;
import com.jd.mallcoo.tuan.api.core.client.response.GetActivityGoodsListTocResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Supplier;
import java.util.stream.Collectors;

@Service
public class MarketingService {

    private static final DateTimeFormatter ACTIVITY_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private TradeCache tradeCache;
    @Autowired
    private MarketingApiClient marketingApiClient;

    /**
     * 获取单条营销活动数据
     */
    public GoodsMarktingInfo getActivityRuleByTuanId(long mallId, long tuanId) {

        //在查询新版本的营销活动
        GoodsMarktingInfo newMarktingData = getNewMarktingInfo(mallId, tuanId);

        //进行两个营销活动的整理
        List<GoodsMarktingInfo> goodsMarktingInfos = new ArrayList<>();

        GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo();
        goodsMarktingInfo.setTuanId(tuanId);
        goodsMarktingInfo.setActivityDetailList(new ArrayList<>());

        if (newMarktingData != null && newMarktingData.getActivityDetailList() != null && !newMarktingData.getActivityDetailList().isEmpty()) {
            goodsMarktingInfo.setEndDateTime(newMarktingData.getEndDateTime());
            goodsMarktingInfo.setStartDateTime(newMarktingData.getStartDateTime());
            goodsMarktingInfo.setStock(newMarktingData.getStock());
            goodsMarktingInfo.getActivityDetailList().addAll(newMarktingData.getActivityDetailList());
        }
        return goodsMarktingInfo;
    }


    /**
     * 查询多个团购的营销活动数据
     */
    public List<GoodsMarktingInfo> getActivityRuleByTuanIds(long mallId, List<Long> tuanIds) {
        //在查询新版本的营销活动
        List<GoodsMarktingInfo> newMarktingData = getNewMarktingInfoList(mallId, tuanIds);

        //进行两个营销活动的整理
        List<GoodsMarktingInfo> goodsMarktingInfos = new ArrayList<>();
        tuanIds.forEach(l -> {
            GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo();
            goodsMarktingInfo.setTuanId(l);
            goodsMarktingInfo.setActivityDetailList(new ArrayList<>());
            List<GoodsMarktingInfo> newData = newMarktingData.stream().filter(k -> k.getTuanId() == l).toList();
            if (!newData.isEmpty() && newData.get(0).getActivityDetailList() != null && !newData.get(0).getActivityDetailList().isEmpty()) {
                goodsMarktingInfo.setEndDateTime(newData.get(0).getEndDateTime());
                goodsMarktingInfo.setStartDateTime(newData.get(0).getStartDateTime());
                goodsMarktingInfo.setStock(newData.get(0).getStock());
                goodsMarktingInfo.getActivityDetailList().addAll(newData.get(0).getActivityDetailList());
            }
            goodsMarktingInfos.add(goodsMarktingInfo);
        });
        return goodsMarktingInfos;
    }

    /**
     * 获取新版本的营销活动
     */
    private GoodsMarktingInfo getNewMarktingInfo(long mallId, long tuanId) {
        GoodsMarktingInfo result = new GoodsMarktingInfo();
        String marketingInfoCacheKey = "marketingInfo_cache_" + mallId + "_" + tuanId;
        
        ResultVO<GetGoodsActivityInfoListToCResponse> activityInfoVO = tradeCache.getCache(marketingInfoCacheKey,
            () -> {
                GetGoodsActivityInfoListToCRequest request = new GetGoodsActivityInfoListToCRequest();
                request.setBusinessType(1);
                request.setGoodsId(tuanId);
                request.setMallId(mallId);
                return marketingApiClient.getGoodsActivityInfoListToC(request);
            },
            null,
            new TypeReference<ResultVO<GetGoodsActivityInfoListToCResponse>>() {},
            5,
            true
        );
        
        GetGoodsActivityInfoListToCResponse activityInfo = activityInfoVO != null && activityInfoVO.code == 1 ? activityInfoVO.data : null;

        if (activityInfo != null) {
            result = new GoodsMarktingInfo();
            result.setTuanId(tuanId);
            result.setActivityDetailList(new ArrayList<>());

            if (activityInfo.getActivityDetail() != null) {
                if (activityInfo.getActivityDetail().getStartTime() != null) {
                    result.setStartDateTime(LocalDateTime.parse(activityInfo.getActivityDetail().getStartTime(), ACTIVITY_TIME_FORMATTER));
                }
                if (activityInfo.getActivityDetail().getEndTime() != null) {
                    result.setEndDateTime(LocalDateTime.parse(activityInfo.getActivityDetail().getEndTime(), ACTIVITY_TIME_FORMATTER));
                }
                if (activityInfo.getActivityDetail().getStockLimit() != null && activityInfo.getActivityDetail().getStockLimit() != 0) {
                    result.setStock(activityInfo.getActivityDetail().getStock());
                }
            }
            result.setActive(activityInfo.isCurrentActive());

            if (activityInfo.getActivityInfoList() != null) {
                result.setActivityDetailList(activityInfo.getActivityInfoList().stream().map(k -> {
                    ActivityDetail detail = new ActivityDetail();
                    detail.setActivityDesciption(k.getDescription());
                    detail.setActivityTagName(k.getLabel());
                    return detail;
                }).collect(Collectors.toList()));
            }
        }
        return result;
    }

    /**
     * 获取新版本的营销活动
     */
    private List<GoodsMarktingInfo> getNewMarktingInfoList(long mallId, List<Long> tuanIds) {
        List<GoodsMarktingInfo> result = new ArrayList<>();
        String cacheKey = String.format("marketingCache_goodsInfo_List_%d_%s", mallId, tuanIds.stream().map(String::valueOf).collect(Collectors.joining("_")));
        
        ResultVO<GetActivityGoodsListTocResponse> activityInfoList = tradeCache.getCache(cacheKey,
            () -> marketingApiClient.getActivityGoodsListToc(new GetActivityGoodsListTocRequest(1, tuanIds, mallId)),
            null,
            new TypeReference<ResultVO<GetActivityGoodsListTocResponse>>() {},
            5,
            true
        );
        
        //var activityInfoList = activityInfoListVO != null && activityInfoListVO.code == 1 ? activityInfoListVO.data : null;

        if (activityInfoList.code == 1) {
            tuanIds.forEach(l -> {
                GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo();
                goodsMarktingInfo.setTuanId(l);
                goodsMarktingInfo.setActivityDetailList(new ArrayList<>());
                GoodsDetail activityInfo = activityInfoList.data.getGoodsDetailList().stream().filter(k -> k.getGoodsId() == l).findFirst().orElse(null);
                if (activityInfo != null && activityInfo.getActivityDetail() != null && activityInfo.getActivityDetail().getStartTime() != null) {
                    goodsMarktingInfo.setStartDateTime(LocalDateTime.parse(activityInfo.getActivityDetail().getStartTime(), ACTIVITY_TIME_FORMATTER));
                }

                if (activityInfo != null && activityInfo.getActivityDetail() != null && activityInfo.getActivityDetail().getEndTime() != null) {
                    goodsMarktingInfo.setEndDateTime(LocalDateTime.parse(activityInfo.getActivityDetail().getEndTime(), ACTIVITY_TIME_FORMATTER));
                }

                if (activityInfo != null && activityInfo.getActivityDetail() != null && activityInfo.getActivityDetail().getStockLimit() != null && activityInfo.getActivityDetail().getStockLimit() != 0) {
                    goodsMarktingInfo.setStock(activityInfo.getActivityDetail().getStock());
                }

                goodsMarktingInfo.setActive(activityInfo != null && activityInfo.isCurrentActive());
                if (activityInfo != null && activityInfo.getActivityInfos() != null) {
                    goodsMarktingInfo.setActivityDetailList(activityInfo.getActivityInfos().stream().map(k -> {
                        ActivityDetail detail = new ActivityDetail();
                        detail.setActivityDesciption(k.getDescription());
                        detail.setActivityTagName(k.getActivityLabel());
                        return detail;
                    }).collect(Collectors.toList()));
                }
                result.add(goodsMarktingInfo);
            });
        }
        return result;
    }
}
