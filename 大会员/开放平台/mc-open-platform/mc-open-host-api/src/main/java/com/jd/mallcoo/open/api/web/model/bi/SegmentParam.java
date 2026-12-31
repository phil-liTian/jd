package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 分组参数
 */
@Data
public class SegmentParam {
    @JsonProperty("SegmentID")
    private Long segmentID;

    // Segment param fields
}
