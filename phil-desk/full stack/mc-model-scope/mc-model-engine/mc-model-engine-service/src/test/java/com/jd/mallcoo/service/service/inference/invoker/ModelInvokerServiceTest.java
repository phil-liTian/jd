package com.jd.mallcoo.service.service.inference.invoker;

import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.common.exception.BizException;
import org.junit.jupiter.api.Test;

import java.lang.reflect.Field;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertThrows;

class ModelInvokerServiceTest {

    private final ModelInvokerService service = new ModelInvokerService();

    @Test
    void selectInvoker_nullType_throws() {
        // 未调用 initInvokerIndex，invokerIndex 为 null，任一类型都抛 MODEL_INVOKER_NOT_FOUND
        assertThrows(BizException.class, () -> service.selectInvoker(null));
    }

    @Test
    void selectInvoker_nullInvokers_throws() {
        // invokerIndex 未构建（null）时，PADDLE_OCR 无实现应抛业务码而非 NPE
        assertThrows(BizException.class, () -> service.selectInvoker(ApiClientTypeEnum.PADDLE_OCR.getCode()));
    }

    @Test
    void selectInvoker_paddleOcr_notRegistered_throws() {
        // 通过反射注入空列表并构建索引，验证未匹配时抛 MODEL_INVOKER_NOT_FOUND
        try {
            Field f = ModelInvokerService.class.getDeclaredField("invokers");
            f.setAccessible(true);
            f.set(service, List.<ModelInvoker>of());
            Field idxField = ModelInvokerService.class.getDeclaredField("invokerIndex");
            idxField.setAccessible(true);
            Map<Integer, ModelInvoker> idx = new java.util.HashMap<>();
            idxField.set(service, idx);
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
        assertThrows(BizException.class, () -> service.selectInvoker(ApiClientTypeEnum.PADDLE_OCR.getCode()));
    }
}
