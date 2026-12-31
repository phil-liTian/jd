package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.util.List;

/**
 * Vic不可预约日期配置
 */
@Document(collection = "VicReservationBlockDate")
public class VicReservationBlockDate extends BaseMallIdEntity {

    /**
     * 年月 (yyyyMM)
     */
    private Integer yearMonth;

    /**
     * 不可预约日期集合 (yyyy-MM-dd)
     */
    private List<String> blockDates;

    public Integer getYearMonth() {
        return yearMonth;
    }

    public void setYearMonth(Integer yearMonth) {
        this.yearMonth = yearMonth;
    }

    public List<String> getBlockDates() {
        return blockDates;
    }

    public void setBlockDates(List<String> blockDates) {
        this.blockDates = blockDates;
    }
}