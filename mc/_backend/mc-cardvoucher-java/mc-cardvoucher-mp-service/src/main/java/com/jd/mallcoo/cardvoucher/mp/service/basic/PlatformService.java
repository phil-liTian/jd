package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.PlatformConfig;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.PlatformConfigRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 券渠道服务
 * 对应 C#: PlatformService
 */
@Slf4j
@Service
public class PlatformService {


    @Autowired
    private PlatformConfigRepository platformConfigRepository;

    /**
     * 当前商场的可用券渠道枚举字典集合
     * key：商场ID
     */
    private ConcurrentHashMap<Long, Tuple<LocalDateTime, List<PlatformType>>> ptDicForMall = new ConcurrentHashMap<>();



    /**
     * 获取展示用的渠道数据
     *
     * @param mallID 商场ID
     * @return 渠道数据列表
     */
    public List<Map<String, Object>> getPTObjShowByMall(long mallID) {
        List<PlatformType> ptList = getShowPTByMall(mallID);
        List<Map<String, Object>> showPTList = new ArrayList<>(10);
        
        Map<String, Object> allItem = new HashMap<>();
        allItem.put("ID", 0);
        allItem.put("Name", "全部");
        showPTList.add(allItem);
        
        for (PlatformType pt : ptList) {
            Map<String, Object> item = new HashMap<>();
            item.put("ID", pt.getCode());
            item.put("Name", pt.getDesc());
            showPTList.add(item);
        }
        return showPTList;
    }

    /**
     * 获取指定商场的所有可用渠道枚举
     *
     * @param mallID 商场ID
     * @return 渠道代码列表
     */
    public List<Integer> getPTIntByMall(long mallID) {
        List<PlatformType> ptList = getShowPTByMall(mallID);
        List<Integer> result = new ArrayList<>();
        for (PlatformType pt : ptList) {
            result.add(pt.getCode());
        }
        return result;
    }

    /**
     * 获取当前商场所有可用的券渠道枚举集合
     *
     * @param mallID 商场ID
     * @return 券渠道枚举列表
     */
    public List<PlatformType> getShowPTByMall(long mallID) {
        if (isRefresh(mallID)) {
            Tuple<LocalDateTime, List<PlatformType>> tup = new Tuple<>(getNextRefreshTime(), getPTByMall(mallID));
            ptDicForMall.put(mallID, tup);
            return tup.getItem2();
        }
        return ptDicForMall.get(mallID).getItem2();
    }

    /**
     * 从数据库中获取当前商场的所有可用券渠道枚举集合
     *
     * @param mallID 商场ID
     * @return 券渠道枚举列表
     */
    private List<PlatformType> getPTByMall(long mallID) {
        List<PlatformConfig> pConfigList = platformConfigRepository.getListByMall(mallID);
        List<PlatformType> result = new ArrayList<>();
        for (PlatformConfig config : pConfigList) {
            result.add(CommonEnum.getEnum(config.getPlatformType(),PlatformType.class));
        }
        return result;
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

        if (ptDicForMall.get(key).getItem1().isBefore(LocalDateTime.now()) 
                || ptDicForMall.get(key).getItem1().isEqual(LocalDateTime.now())) {
            return true;
        }

        return false;
    }


}
