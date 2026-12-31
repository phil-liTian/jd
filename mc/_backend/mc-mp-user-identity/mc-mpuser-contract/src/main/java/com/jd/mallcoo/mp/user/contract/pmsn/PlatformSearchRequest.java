package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import java.util.List;

/**
 * 平台模糊查询请求类
 *
 * @author xyy
 * @date 2020-08-28
 */
@Data
public class PlatformSearchRequest {

    /**
     * 集团ID
     */
    private List<Long> mallGroupIds;

    /**
     * 商场ID
     */
    private List<Long> mallIds;

    /**
     * 查询key
     */
    private String key;
}
