package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.enums.CodeEnum;

import java.util.Arrays;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 识别能力域枚举：code（业务字符串）↔ endpoint（URL path 段）的唯一真相源。
 *
 * <p>新增能力域只需加一个枚举值，Controller / VersionService / WarmupService 自动同步，
 * 消除原先四处各自维护常量与映射的漂移风险。</p>
 *
 * @author mallcoo
 */
public enum CapabilityEnum {

    RECEIPT("ai_recognition", "receipt"),
    CATEGORY("category_recognition", "category"),
    CHECK("image_forensics", "check"),
    SCANNER("scanner_recognition", "scanner"),
    SIMILARITY("image_retrieval", "similarity"),
    EMBEDDING("embeddings", "embedding"),
    ROTATION("rotation", "rotation"),
    DETECTION("ai_generated_detection", "detection"),
    ;

    private static final Map<String, CapabilityEnum> BY_CODE = Arrays.stream(values())
            .collect(Collectors.toMap(CapabilityEnum::getCode, Function.identity()));
    private static final Map<String, CapabilityEnum> BY_ENDPOINT = Arrays.stream(values())
            .collect(Collectors.toMap(CapabilityEnum::getEndpoint, Function.identity()));

    private final String code;
    private final String endpoint;

    CapabilityEnum(String code, String endpoint) {
        this.code = code;
        this.endpoint = endpoint;
    }

    public String getCode() {
        return code;
    }

    public String getEndpoint() {
        return endpoint;
    }

    /**
     * 按业务 code 查找枚举，未命中抛 BizException（消除旧 ladder 的静默 fall-through）。
     */
    public static CapabilityEnum byCode(String code) {
        CapabilityEnum c = BY_CODE.get(code);
        if (c == null) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_NOT_FOUND);
        }
        return c;
    }

    /**
     * 按端点 path 段查找枚举，未命中抛 BizException。
     */
    public static CapabilityEnum byEndpoint(String endpoint) {
        CapabilityEnum c = BY_ENDPOINT.get(endpoint);
        if (c == null) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_NOT_FOUND);
        }
        return c;
    }
}
