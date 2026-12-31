package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.contract.FieldResult;

import java.util.Map;

/**
 * 字段转换器：按能力域对识别结果做递补兜底 / 数据清洗。
 *
 * <p>由 {@code Capability} 枚举携带，无转换逻辑的能力域持有 null。
 * 静态方法引用（如 {@code CheckRecognitionStrategy::convert}）和
 * 将来的实例方法引用（Spring bean）均兼容。</p>
 *
 * @author mallcoo
 */
@FunctionalInterface
public interface FieldConverter {

    /**
     * 对字段结果做就地转换（修改 fields 内的 value/cleanValue）。
     *
     * @param fields 当前字段结果（key=out_field）
     */
    void convert(Map<String, FieldResult> fields);
}
