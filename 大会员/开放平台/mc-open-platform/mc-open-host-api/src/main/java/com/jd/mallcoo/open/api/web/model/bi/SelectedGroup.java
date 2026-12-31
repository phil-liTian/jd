package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import java.util.List;

/**
 * 分组条件
 */
@Data
public class SelectedGroup {
    /**
     * 代码
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 1: 数字离散；2: 数字区间；3：时间离散；4：时间区间；5：小时区间
     */
    @JsonProperty("Category")
    private Integer category;

    /**
     * 时间区间的值
     */
    @JsonProperty("Value")
    private String value;

    /**
     * 分组值类型
     */
    @JsonProperty("Type")
    private String type;

    /**
     * 区间值列表
     */
    @JsonProperty("Values")
    private List<RangeItem> values;

    /**
     * 标签值分组
     */
    @JsonProperty("Tagvalues")
    private List<String> tagvalues;
}
