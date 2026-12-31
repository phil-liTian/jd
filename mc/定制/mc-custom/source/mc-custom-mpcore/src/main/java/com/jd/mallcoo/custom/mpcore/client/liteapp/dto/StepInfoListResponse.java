package com.jd.mallcoo.custom.mpcore.client.liteapp.dto;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDate;
import java.util.List;

public class StepInfoListResponse {

    private List<StepInfoList> stepInfoList;
    private Watermark watermark;

    public List<StepInfoList> getStepInfoList() {
        return stepInfoList;
    }

    public void setStepInfoList(List<StepInfoList> stepInfoList) {
        this.stepInfoList = stepInfoList;
    }

    public Watermark getWatermark() {
        return watermark;
    }

    public void setWatermark(Watermark watermark) {
        this.watermark = watermark;
    }

    public static class Watermark {

        private Long timestamp;
        private String appid;

        public Long getTimestamp() {
            return timestamp;
        }

        public void setTimestamp(Long timestamp) {
            this.timestamp = timestamp;
        }

        public String getAppid() {
            return appid;
        }

        public void setAppid(String appid) {
            this.appid = appid;
        }

        public String Date() {
            return DateTimeUtil.second2DateStr(timestamp);
        }
    }

    public static class StepInfoList {

        private Long timestamp;
        private Long step;
        private LocalDate dateLocal;

        public String DateStr() {
            return DateTimeUtil.second2DateStr(timestamp);
        }

        public LocalDate DateLocal() {
            return DateTimeUtil.second2LcalDate(timestamp);
        }

        public Long getTimestamp() {
            return timestamp;
        }

        public void setTimestamp(Long timestamp) {
            dateLocal = DateTimeUtil.second2LcalDate(timestamp);
            this.timestamp = timestamp;
        }

        public Long getStep() {
            return step;
        }

        public void setStep(Long step) {
            this.step = step;
        }
    }
}
