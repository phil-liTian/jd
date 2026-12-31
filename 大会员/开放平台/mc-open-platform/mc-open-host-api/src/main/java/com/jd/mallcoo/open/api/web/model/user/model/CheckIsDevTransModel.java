package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;

/**
 * 判断是否本应用引导开卡模型
 */
@Data
public class CheckIsDevTransModel {
    /**
     * 是否本应用引导开卡
     */
    private Boolean membIsDevTrans;
}
