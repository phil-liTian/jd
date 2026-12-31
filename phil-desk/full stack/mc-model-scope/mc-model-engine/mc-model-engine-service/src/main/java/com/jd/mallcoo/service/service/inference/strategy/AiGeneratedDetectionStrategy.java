package com.jd.mallcoo.service.service.inference.strategy;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.utils.Opt;
import com.jd.mallcoo.service.contract.FieldResult;

import java.util.Map;

/**
 * 大模型防伪识别数据转换器：根据模型原始输出判定是否异常，清洗结果写入 cleanValue。
 *
 * @author mallcoo
 */
public final class AiGeneratedDetectionStrategy {

    private AiGeneratedDetectionStrategy() {
    }

    /**
     * 取模型原始输出判断，清洗结果写入 cleanValue，value 保持原样。
     */
    public static void convert(Map<String, FieldResult> fields) {
        FieldResult isFake = fields.get("is_fake");
        Opt.ofNullable(isFake).map(FieldResult::getValue).map(Object::toString).filter(StrUtil::isNotBlank).ifPresent(s -> {
            if (StrUtil.contains(s, "异常")) {
                isFake.setCleanValue("是");
            } else {
                isFake.setCleanValue("否");
            }
        });
    }
}
