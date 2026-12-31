package com.jd.mallcoo.open.api.web.model.customization.bi;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 事件数据导入参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class EventDataImportParam {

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
