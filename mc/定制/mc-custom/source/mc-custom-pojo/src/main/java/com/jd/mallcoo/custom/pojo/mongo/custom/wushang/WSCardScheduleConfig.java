package com.jd.mallcoo.custom.pojo.mongo.custom.wushang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "WSCardScheduleConfig")
public class WSCardScheduleConfig extends BaseMallIdEntity {
    @Field("ScheduleConfigs")
    private List<ScheduleConfig> scheduleConfigs;

    public List<ScheduleConfig> getScheduleConfigs() {
        return scheduleConfigs;
    }

    public void setScheduleConfigs(List<ScheduleConfig> scheduleConfigs) {
        this.scheduleConfigs = scheduleConfigs;
    }

    public static class ScheduleConfig {
        @Field("CardId")
        private Long cardId;
        @Field("CardName")
        private String cardName;
        @Field("Start")
        private Double start;
        @Field("End")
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
