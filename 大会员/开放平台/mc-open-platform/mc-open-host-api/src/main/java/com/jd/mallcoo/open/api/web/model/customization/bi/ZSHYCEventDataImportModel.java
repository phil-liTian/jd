package com.jd.mallcoo.open.api.web.model.customization.bi;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 招商豪悦城事件数据导入模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ZSHYCEventDataImportModel {

    /**
     * 商场区域
     */
    private String mall_area;

    /**
     * 位置类型
     */
    private String position_type;
}
