package com.jd.mallcoo.service.service.inference.strategy;

import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.utils.BaseNumberUtil;
import com.jd.mallcoo.common.utils.Opt;
import com.jd.mallcoo.service.contract.FieldResult;

import java.util.Map;

/**
 * 核查识别数据转换器：翻拍屏幕/手写篡改/打印伪造/遮挡小票分数判定。
 * 返回4个字段：翻拍屏幕 tamperSc，手写篡改 tamperHw，打印伪造 tamperPf，遮挡小票 tamperOb。
 *
 * @author mallcoo
 */
public final class CheckRecognitionStrategy {

    /**
     * 分类ID
     */
    public static final String CLS = "cls";
    /**
     * 分类分数
     */
    public static final String SCORE = "score";
    /**
     * 分类分数阈值，超过即是翻拍屏幕
     */
    public static final double SCORE_THRESHOLD = 0.5;
    /**
     * 翻拍屏幕的分类ID，等于即是翻拍屏幕
     */
    public static final int CLS_ID = 4;
    /**
     * 翻拍屏幕
     */
    public static final String TAMPER_SC = "tamperSc";

    /**
     * 手写篡改
     */
    public static final String TAMPER_HW = "tamperHw";
    /**
     * 打印伪造
     */
    public static final String TAMPER_PF = "tamperPf";
    /**
     * 遮挡小票
     */
    public static final String TAMPER_OB = "tamperOb";

    private CheckRecognitionStrategy() {
    }

    /**
     * 分类ID相等或得分大于阈值 → 判定翻拍屏幕，其余置 0。
     */
    public static void convert(Map<String, FieldResult> fields) {
        Integer cls = Opt.ofNullable(fields.get(CLS)).map(FieldResult::getValue).map(Convert::toInt).orElse(null);
        Double score = Opt.ofNullable(fields.get(SCORE)).map(FieldResult::getValue).map(Convert::toDouble).orElse(null);
        if (BaseNumberUtil.eq(cls, CLS_ID) && BaseNumberUtil.gt(score, SCORE_THRESHOLD)) {
            fields.get(TAMPER_SC).setCleanValue(1);
            fields.get(TAMPER_HW).setCleanValue(0);
            fields.get(TAMPER_PF).setCleanValue(0);
            fields.get(TAMPER_OB).setCleanValue(0);
        }
    }
}
