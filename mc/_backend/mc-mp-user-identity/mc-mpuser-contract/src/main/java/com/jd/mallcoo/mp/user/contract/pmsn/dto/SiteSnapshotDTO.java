package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * 角色版本中的站点信息
 *
 * @Date: 2026/10/08
 */
@Data
public class SiteSnapshotDTO {

    /**
     * 站点id
     */
    private long id;

    /**
     * 站点名称
     */
    private String name;
}
