package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class CardScheduleConfigResponse extends BaseDto {
    private List<ScheduleConfig> scheduleConfigs;

    public List<ScheduleConfig> getScheduleConfigs() {
        return scheduleConfigs;
    }

    public void setScheduleConfigs(List<ScheduleConfig> scheduleConfigs) {
        this.scheduleConfigs = scheduleConfigs;
    }
    public static class ScheduleConfig {
        private Long cardId;
        private String cardName;
        private Double start;
        private Double end;

        public Long getCardId() {
            return cardId;
        }

        public void setCardId(Long cardId) {
            this.cardId = cardId;
        }

        public String getCardName() {
            return cardName;
        }

        public void setCardName(String cardName) {
            this.cardName = cardName;
        }

        public Double getStart() {
            return start;
        }

        public void setStart(Double start) {
            this.start = start;
        }

        public Double getEnd() {
            return end;
        }

        public void setEnd(Double end) {
            this.end = end;
        }
    }
}
