package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 本地事件数据导入参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class LocalEventDataImportParam {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 事件类型
     */
    @JsonProperty("EventType")
    private Integer eventType;

    /**
     * 事件数据
     */
    @JsonProperty("EventData")
    private String eventData;
}
