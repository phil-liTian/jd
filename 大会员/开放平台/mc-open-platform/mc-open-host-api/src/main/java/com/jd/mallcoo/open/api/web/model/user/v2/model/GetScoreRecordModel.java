package com.jd.mallcoo.open.api.web.model.user.v2.model;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * [获取会员积分明细接口]返回结果
 *
 * @author converted from C#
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

    @Data
    public static class ScoreDetailModel {
        /**
         * 积分记录ID
         */
        private String scoreRecordID;

        /**
         * 积分类型
         */
        private String scoreType;

        /**
         * 积分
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
}
