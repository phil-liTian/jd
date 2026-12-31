package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;

/**
 * 选择项模型
 */
@Data
public class Choice {

    /**
     * 索引
     */
    private Integer index;

    /**
     * 结束原因
     */
    private String finishReason;

    /**
     * 消息
     */
    private Message message;
}
