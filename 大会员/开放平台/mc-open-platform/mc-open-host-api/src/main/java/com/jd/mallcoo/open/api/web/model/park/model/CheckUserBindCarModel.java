package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 检查用户绑定车辆返回信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckUserBindCarModel {

    /**
     * 是否绑定
     */
    private Boolean isBind;

    /**
     * 用户ID
     */
    private Long userID;
}
