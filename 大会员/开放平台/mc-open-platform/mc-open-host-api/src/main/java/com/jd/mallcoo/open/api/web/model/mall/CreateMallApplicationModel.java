package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 创建商场申请工单返回模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CreateMallApplicationModel {
    /**
     * 猫酷商场ID
     */
    private Long mcMallID;
}
