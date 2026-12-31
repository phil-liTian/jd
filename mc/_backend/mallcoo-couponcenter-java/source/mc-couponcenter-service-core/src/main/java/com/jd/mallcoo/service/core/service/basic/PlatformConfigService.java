package com.jd.mallcoo.service.core.service.basic;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.pojo.basic.PlatformConfig;
import com.jd.mallcoo.service.core.repository.basic.PlatformConfigRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.concurrent.ConcurrentHashMap;
import java.util.stream.Collectors;

/**
 * 渠道配置service
 */
@Service
public class PlatformConfigService {

    @Autowired
    private PlatformConfigRepository platformConfigRep;

    /**
     * 当前商场的可用券渠道枚举字典集合
     * key：商场ID
     */
    private ConcurrentHashMap<Long, PlatformTypeCache> ptDicForMall = new ConcurrentHashMap<>();

    /**
     * 获取当前商场所有可用的券渠道枚举集合
     *
     * @param mallID 商场ID
     * @return 可用的券渠道枚举集合
     */
    public List<Integer> getShowPTByMall(long mallID) {
        if (isRefresh(mallID)) {
            PlatformTypeCache cache = new PlatformTypeCache(getNextRefreshTime(), getPTByMall(mallID));
            ptDicForMall.put(mallID, cache);
            return cache.getPlatformTypes();
        }
        return ptDicForMall.get(mallID).getPlatformTypes();
    }

    /**
     * 从数据库中获取当前商场的所有可用券渠道枚举集合
     *
     * @param mallID 商场ID
     * @return 可用券渠道枚举集合
     */
    private List<Integer> getPTByMall(long mallID) {
        List<PlatformConfig> pConfigList = platformConfigRep.getListByMall(mallID);
        return pConfigList.stream().map(PlatformConfig::getPlatformType).collect(Collectors.toList());
    }

    /**
     * 获取下一次数据刷新时间
     * 注：每个整点去刷新（例：7点刷新、接着是8点刷新，接着9点，以此类推）
     *
     * @return 下一次刷新时间
     */
    private LocalDateTime getNextRefreshTime() {
        LocalDateTime nowTime = LocalDateTime.now();
        return nowTime.plusHours(1).withMinute(0).withSecond(0).withNano(0);
    }

    /**
     * 是否需要刷新
     *
     * @param key 商场ID
     * @return 是否需要刷新
     */
    private boolean isRefresh(long key) {
        if (!ptDicForMall.containsKey(key)) {
            return true;
        }

        if (ptDicForMall.get(key).getRefreshTime().isBefore(LocalDateTime.now())) {
            return true;
        }

        return false;
    }

    /**
     * 平台类型缓存
     */
    private static class PlatformTypeCache {
        private LocalDateTime refreshTime;
        private List<Integer> platformTypes;

        public PlatformTypeCache(LocalDateTime refreshTime, List<Integer> platformTypes) {
            this.refreshTime = refreshTime;
            this.platformTypes = platformTypes;
        }

        public LocalDateTime getRefreshTime() {
            return refreshTime;
        }

        public List<Integer> getPlatformTypes() {
            return platformTypes;
        }
    }
}
