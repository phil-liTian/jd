package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 大悦城会员权益模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class DzMemberRight {
    /**
     * 权益ID
     */
    private String rightID;

    /**
     * 权益类型
     */
    private Integer rightType;

    /**
     * 免费时间(分钟)
     */
    private Double rightTime;

    /**
     * 免费金额(元)
     */
    private Double rightAmount;
}
