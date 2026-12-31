package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.common.enums.model.CapabilityEnum;
import com.jd.mallcoo.service.contract.FieldResult;

import java.util.Map;
import java.util.Optional;

/**
 * 字段转换器注册表：按能力域 code 查找对应的数据转换器。
 *
 * <p>只有需要递补兜底/清洗的能力域注册转换器（当前为 CHECK 和 DETECTION），
 * 其余能力域查不到即 no-op。新增能力域的转换逻辑只需在此注册一行。</p>
 *
 * @author mallcoo
 */
public final class FieldConverters {

    private static final Map<String, FieldConverter> REGISTRY = Map.of(
            CapabilityEnum.CHECK.getCode(), CheckRecognitionStrategy::convert,
            CapabilityEnum.DETECTION.getCode(), AiGeneratedDetectionStrategy::convert
    );

    private FieldConverters() {
    }

    /**
     * 按能力域 code 查找转换器，无转换逻辑的能力域返回 empty。
     */
    public static Optional<FieldConverter> byCode(String capabilityCode) {
        return Optional.ofNullable(REGISTRY.get(capabilityCode));
    }
}
