package com.jd.mallcoo.mp.common.client.bi.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;
import java.util.Map;

/**
 * BI请求模型
 * 对应 C#: BIRequestModel
 */
@Data
@Accessors(chain = true)
public class BIRequestModel {

    /** 商场ID */
    private Long mallID;

    /** API ID */
    private String apiID;

    /** 注入条件 */
    private TimeRanges injection;

    /** 额外参数 */
    private Map<String, Object> extraParams;

    /**
     * 时间范围集合
     */
    @Data
    @Accessors(chain = true)
    public static class TimeRanges {
        /** 时间范围列表 */
        private List<TimeRange> timeRanges;
    }

    /**
     * 时间范围
     */
    @Data
    @Accessors(chain = true)
    public static class TimeRange {
        /** 开始时间 */
        private String start;

        /** 结束时间 */
        private String end;
    }
}
