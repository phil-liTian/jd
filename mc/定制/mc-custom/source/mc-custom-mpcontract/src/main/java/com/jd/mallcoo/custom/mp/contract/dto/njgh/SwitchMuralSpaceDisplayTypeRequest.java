package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 南京光环来宾楼 - 切换壁画空间内容类型请求
 *
 * @author liuxiaoqing45
 */
public class SwitchMuralSpaceDisplayTypeRequest extends BaseMallIDRequest {

    /**
     * 展示类型：1=富文本，2=图文列表
     */
    private Integer displayType;

    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
}