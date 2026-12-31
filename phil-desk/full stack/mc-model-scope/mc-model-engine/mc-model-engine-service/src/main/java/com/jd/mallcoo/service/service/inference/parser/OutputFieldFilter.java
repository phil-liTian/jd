package com.jd.mallcoo.service.service.inference.parser;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.service.contract.FieldResult;

import java.util.LinkedHashMap;
import java.util.Map;

/**
 * 输出字段过滤：剔除 saveOnly 字段，保留插入顺序，拷贝避免污染异步落库。
 *
 * @author mallcoo
 */
public final class OutputFieldFilter {

    private OutputFieldFilter() {
    }

    /**
     * 过滤输出字段：剔除标记为 saveOnly 的字段，保留插入顺序。
     * 全量字段已用于落库与状态聚合，此处仅裁剪返回给调用方的视图。
     * 输出值优先用 cleanValue（清洗后），无清洗用原 value；拷贝新对象避免污染异步落库读取的原始 FieldResult。
     */
    public static Map<String, FieldResult> filter(Map<String, FieldResult> fullFields) {
        if (CollUtil.isEmpty(fullFields)) {
            return fullFields;
        }
        Map<String, FieldResult> output = new LinkedHashMap<>();
        for (Map.Entry<String, FieldResult> entry : fullFields.entrySet()) {
            FieldResult src = entry.getValue();
            if (src.isSaveOnly()) {
                continue;
            }
            output.put(entry.getKey(), copyForOutput(src));
        }
        return output;
    }

    /**
     * 拷贝 FieldResult 用于输出：value 取 cleanValue（有则用，无则原值），其余字段原样复制。
     * 落库异步任务读取的是原对象，此处拷贝避免 cleanValue 覆盖 value 后污染落库的原始值。
     */
    private static FieldResult copyForOutput(FieldResult src) {
        FieldResult out = new FieldResult();
        out.setValue(src.getCleanValue() != null ? src.getCleanValue() : src.getValue());
        out.setCleanValue(src.getCleanValue());
        out.setPlanVersion(src.getPlanVersion());
        out.setRouteVersion(src.getRouteVersion());
        out.setModelVersion(src.getModelVersion());
        out.setStatus(src.getStatus());
        out.setErrorCode(src.getErrorCode());
        out.setSaveOnly(false);
        return out;
    }
}
