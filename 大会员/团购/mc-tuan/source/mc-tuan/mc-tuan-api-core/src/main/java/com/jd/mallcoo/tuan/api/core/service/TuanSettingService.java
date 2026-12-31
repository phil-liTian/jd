package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.core.repository.mongo.TuanSettingRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanSetting;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class TuanSettingService {

    @Autowired
    private TuanSettingRepository tuanSettingRepository;

    public TuanSetting get() {
        TuanSetting setting = tuanSettingRepository.get(1L);
        return setting != null ? setting : new TuanSetting();
    }

    public boolean useNewPay(long mallId) {
        TuanSetting tuanSetting = get();
        return tuanSetting.isUsePayCenter() && (tuanSetting.getUseOldPayMalls() == null || !tuanSetting.getUseOldPayMalls().contains(mallId));
    }
}
