package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.jd.mallcoo.mp.user.contract.dto.BaseDTO;
import lombok.Data;

/**
 * 站点简单字段类，用于列表显示
 *
 * @author damon
 * @date 2020-08-16
 */
@Data
public class SiteSimpleDTO {
    /**
     * 站点id
     */
    private long id;

    /**
     * 站点名称
     */
    private String name;

    /**
     * 状态
     */
    private int status;
}
