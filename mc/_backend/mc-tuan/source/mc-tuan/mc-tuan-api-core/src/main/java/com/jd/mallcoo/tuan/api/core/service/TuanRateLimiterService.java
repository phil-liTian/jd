package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.contract.dto.DaemonsStartResult;
import com.jd.mallcoo.tuan.common.cache.CacheConst;
import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;

@Service
public class TuanRateLimiterService {

    private static final long CacheSeconds = 60 * 10;

    @Autowired
    private RedisService redisService;
    @Autowired
    private TuanQueryService tuanQueryService;

    /**
     * 获取限流相关数据
     * 这边需要保证缓存执行出现问题，也要保证数据不会有太多的问题
     *
     * @return 守护进程启动结果
     */
    public DaemonsStartResult cacheStockLimit() {
        DaemonsStartResult daemonsStartResult = new DaemonsStartResult();
        daemonsStartResult.setExcuteTimes(new ArrayList<>());

        LocalDateTime now = LocalDateTime.now();
        // 获取所有正在使用的团购列表
        List<TuanOffer> tuanList = tuanQueryService.getTodayTuanList();

        daemonsStartResult.getExcuteTimes().add(Duration.between(now, LocalDateTime.now()).toMillis() / 1000.0);

        // 缓存团购限流数量缓存
        Map<String, String> tuanStock = new HashMap<>();
        for (TuanOffer item : tuanList) {
            String tuanLimitKey = String.format(CacheConst.TuanLimitCacheKey, item.getId());
            int limit = item.getStock();
            // 限流数量*2
            if (limit < 100) {
                limit = 100;
            }

            if (limit > 1000) {
                limit = 1000;
            }

            tuanStock.put(tuanLimitKey, String.valueOf(limit * 2));
        }

        tuanStock.forEach((key, value) -> redisService.setCacheObject(key, value, CacheSeconds, TimeUnit.SECONDS));

        daemonsStartResult.getExcuteTimes().add(Duration.between(now, LocalDateTime.now()).toMillis() / 1000.0);

        return daemonsStartResult;
    }
}
