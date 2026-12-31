package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 南京光环来宾楼 - 删除语音讲解点位请求
 *
 * @author liuxiaoqing45
 */
public class DeleteNJGHAudioGuideConfigRequest extends BaseMallIDRequest {

    /**
     * 讲解点位 ID（必填）
     */
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}