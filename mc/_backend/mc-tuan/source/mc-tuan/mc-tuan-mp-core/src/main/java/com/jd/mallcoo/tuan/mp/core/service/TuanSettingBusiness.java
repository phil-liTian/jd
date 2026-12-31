package com.jd.mallcoo.tuan.mp.core.service;


import com.jd.mallcoo.tuan.mp.core.repository.mongo.TuanSettingRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanSetting;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class TuanSettingBusiness {

    @Autowired
    private TuanSettingRepository tuanSettingRepository;

    /**
     * 获取团购配置
     * @return 团购配置
     */
    public TuanSetting get() {
        TuanSetting setting = tuanSettingRepository.get(1L);
        return setting != null ? setting : new TuanSetting();
    }

    /**
     * 更新团购配置
     * @param tuanSetting 团购配置
     */
    public void update(TuanSetting tuanSetting) {
        tuanSettingRepository.upsert(tuanSetting);
    }
}
