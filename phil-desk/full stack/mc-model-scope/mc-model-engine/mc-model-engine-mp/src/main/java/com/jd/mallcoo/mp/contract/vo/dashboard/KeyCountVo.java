package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 通用 key-count 对（用于按字段分组的计数）
 *
 * @author mallcoo
 */
public class KeyCountVo {

    /** 分组 key（如 apiClientType code、errorCode） */
    @Schema(description = "分组 key")
    private String key;

    /** 分组 key 对应描述（如 openai-completions） */
    @Schema(description = "分组 key 描述")
    private String keyDesc;

    /** 计数 */
    @Schema(description = "计数")
    private Long count;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getKeyDesc() {
        return keyDesc;
    }

    public void setKeyDesc(String keyDesc) {
        this.keyDesc = keyDesc;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }
}
