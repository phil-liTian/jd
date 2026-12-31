package com.jd.mallcoo.mp.host.mp.vo;

import lombok.Data;

/**
 * PQR导出模型
 */
@Data
public class PqrExportModel {

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 场景ID
     */
    private String sceneID;

    /**
     * 二维码宽度
     */
    private Integer width;

    /**
     * 位置ID列表（逗号分隔）
     */
    private String locationIds;

    /**
     * 是否添加Logo
     */
    private Boolean addLogo;
}
