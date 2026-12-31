package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;

/**
 * 使用量模型
 */
@Data
public class Usage {

    /**
     * 完成令牌数
     */
    private Integer completionToken;

    /**
     * 提示令牌数
     */
    private Integer promptToken;
}
