package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;

/**
 * 积分明细模型
 */
@Data
public class ScoreDetailModel {
    /**
     * 积分记录ID
     */
    private Long scoreRecordID;

    /**
     * 积分类型
     */
    private Integer scoreType;

    /**
     * 积分数量
     */
    private Double score;

    /**
     * 积分时间
     */
    private Date scoreTime;

    /**
     * 描述
     */
    private String desc;
}
