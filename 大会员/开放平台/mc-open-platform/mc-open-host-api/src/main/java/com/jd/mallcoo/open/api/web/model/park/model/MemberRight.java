package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 会员权益信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MemberRight {

    /**
     * 权益ID
     */
    private String rightID;

    /**
     * 权益名称
     */
    private String rightName;

    /**
     * 权益类型
     */
    private Integer rightType;

    /**
     * 权益状态
     */
    private Integer status;
}
