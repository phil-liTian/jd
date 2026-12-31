package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 积分记录模型
 */
@Data
public class GetScoreRecordModel {
    /**
     * 当前积分
     */
    private Double curScore;

    /**
     * 积分明细列表
     */
    private List<ScoreDetailModel> scoreDetailModel;
}
