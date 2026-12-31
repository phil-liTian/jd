package com.jd.mallcoo.mp.user.pmsn.core.domain;

import lombok.Data;

/**
 * 站点简单类
 *
 * @author damon
 * @date 2020-08-18
 */
@Data
public class SiteSimple {

    /**
     * 站点id
     */
    private long id;

    /**
     * 站点名称
     */
    private String name;

    /**
     * 站点状态
     */
    private int status;
}
