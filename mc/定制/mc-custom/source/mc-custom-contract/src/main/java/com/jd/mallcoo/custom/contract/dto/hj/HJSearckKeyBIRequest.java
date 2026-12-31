package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;

public class HJSearckKeyBIRequest extends BaseMallIDRequest {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 关键字
     */
    private String keyWorlds;
    /**
     * 是否包含结果
     */
    private Boolean hasResult;

    public Boolean getHasResult() {
        return hasResult;
    }

    public void setHasResult(Boolean hasResult) {
        this.hasResult = hasResult;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getKeyWorlds() {
        return keyWorlds;
    }

    public void setKeyWorlds(String keyWorlds) {
        this.keyWorlds = keyWorlds;
    }

    @Override
    public String validate() {
        if (StrUtil.isEmpty(keyWorlds)) {
            return "关键字不能为空";
        }
        return super.validate();
    }

}
