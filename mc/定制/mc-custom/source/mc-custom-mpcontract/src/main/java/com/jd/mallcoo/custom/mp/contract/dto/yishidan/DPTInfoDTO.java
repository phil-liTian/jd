package com.jd.mallcoo.custom.mp.contract.dto.yishidan;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;

/**
 * 天津伊势丹停车权益配置DTO
 */
public class DPTInfoDTO {

        /**
         * 开始时间
         */
        @ApiModelProperty(value = "开始时间")
        @JsonFormat(pattern = "HH:mm:ss")
        private LocalTime timeBegin;

        /**
         * 结束时间
         */
        @ApiModelProperty(value = "结束时间")
        @JsonFormat(pattern = "HH:mm:ss")
        private LocalTime timeEnd;

        public LocalTime getTimeBegin() {
            return timeBegin;
        }

        public void setTimeBegin(LocalTime timeBegin) {
            this.timeBegin = timeBegin;
        }

        public LocalTime getTimeEnd() {
            return timeEnd;
        }

        public void setTimeEnd(LocalTime timeEnd) {
            this.timeEnd = timeEnd;
        }

}
