package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 标签列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class TagListParam {
    @JsonProperty("TagList")
    private java.util.List<TagItem> tagList;

    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    public static class TagItem {
        @JsonProperty("Mobile")
        private String mobile;
        @JsonProperty("MallCardNo")
        private String mallCardNo;
        @JsonProperty("OpenUserID")
        private String openUserID;
        @JsonProperty("TagGroup")
        private String tagGroup;
        @JsonProperty("TagName")
        private String tagName;
        @JsonProperty("TagValue")
        private String tagValue;
    }
}
