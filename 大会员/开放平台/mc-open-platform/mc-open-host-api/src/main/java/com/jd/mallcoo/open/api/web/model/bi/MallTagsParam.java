package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商场标签参数
 */
@Data
public class MallTagsParam {
    @JsonProperty("IsShowGroup")
    private Boolean isShowGroup;
    // Mall tags param fields
}
