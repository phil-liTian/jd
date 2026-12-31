package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 南京光环来宾楼 - 语音讲解点位详情请求（按 id 查询单条）
 *
 * @author liuxiaoqing45
 */
public class DetailNJGHAudioGuideConfigRequest extends BaseMallIDRequest {

    /**
     * 讲解点位 ID（必填）
     */
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}