package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.util.List;

public class SaceCardScheduleConfigRequest extends IdRequest {
    private List<CardScheduleConfigResponse.ScheduleConfig> scheduleConfigs;

    public List<CardScheduleConfigResponse.ScheduleConfig> getScheduleConfigs() {
        return scheduleConfigs;
    }

    public void setScheduleConfigs(List<CardScheduleConfigResponse.ScheduleConfig> scheduleConfigs) {
        this.scheduleConfigs = scheduleConfigs;
    }
}
