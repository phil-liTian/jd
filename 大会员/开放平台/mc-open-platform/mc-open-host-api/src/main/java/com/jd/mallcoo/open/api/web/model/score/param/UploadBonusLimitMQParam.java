package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 积分超上限事件通知参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UploadBonusLimitMQParam {

    /**
     * 引用ID
     */
    @JsonProperty("RefID")
    private String refID;
}
