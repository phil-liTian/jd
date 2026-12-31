package com.jd.mallcoo.open.api.web.model.mp.v2;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 权限信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class Permission {

    /**
     * 权限代码
     */
    private String code;

    /**
     * 权限名称
     */
    private String name;
}
