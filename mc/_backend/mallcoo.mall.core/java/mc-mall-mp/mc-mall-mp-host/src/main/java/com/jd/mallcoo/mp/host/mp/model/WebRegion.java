package com.jd.mallcoo.mp.host.mp.model;

import lombok.Data;

/**
 * 腾讯地址数据模型
 * 对应C#: Models.WebRegion
 */
@Data
public class WebRegion {
    
    /**
     * 区域ID
     */
    private Long id;
    
    /**
     * 完整名称
     */
    private String fullname;
    
    /**
     * 名称
     */
    private String name;
    
    /**
     * 父级ID
     */
    private Long parentId;
}
