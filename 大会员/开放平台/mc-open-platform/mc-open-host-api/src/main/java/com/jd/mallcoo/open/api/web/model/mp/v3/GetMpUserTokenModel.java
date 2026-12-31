package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取Token和用户信息接口返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserTokenModel {

    /**
     * 用户Token
     */
    private String userToken;
}
