package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import org.junit.jupiter.api.Test;

import java.util.Optional;

import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.argThat;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.times;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/**
 * 验证 PromptTemplateInitializer 的多模板三分支逻辑：
 * - 文档不存在 → 灌入 customized=false
 * - 存在且 customized=false → 按 classpath 覆盖
 * - 存在且 customized=true → 跳过，保留运行时编辑
 */
class PromptTemplateInitializerTest {

    private final PromptTemplateRepository repo = mock(PromptTemplateRepository.class);
    private final PromptTemplateInitializer initializer = new PromptTemplateInitializer(repo);

    private static PromptTemplate existing(String key, boolean customized) {
        PromptTemplate t = new PromptTemplate();
        t.setTemplateKey(key);
        t.setCustomized(customized);
        return t;
    }

    @Test
    void customized为true时跳过覆盖() {
        for (String key : PromptTemplateInitializer.SEEDS.keySet()) {
            when(repo.findByTemplateKey(key)).thenReturn(Optional.of(existing(key, true)));
        }

        initializer.run(null);

        verify(repo, never()).save(any());
    }

    @Test
    void customized为false时按classpath覆盖() {
        for (String key : PromptTemplateInitializer.SEEDS.keySet()) {
            when(repo.findByTemplateKey(key)).thenReturn(Optional.of(existing(key, false)));
        }

        initializer.run(null);

        verify(repo, times(PromptTemplateInitializer.SEEDS.size()))
                .save(argThat(p -> Boolean.FALSE.equals(((PromptTemplate) p).getCustomized())));
    }

    @Test
    void 文档不存在时灌入种子() {
        for (String key : PromptTemplateInitializer.SEEDS.keySet()) {
            when(repo.findByTemplateKey(key)).thenReturn(Optional.empty());
        }

        initializer.run(null);

        verify(repo, times(PromptTemplateInitializer.SEEDS.size()))
                .save(argThat(p -> Boolean.FALSE.equals(((PromptTemplate) p).getCustomized())
                        && ((PromptTemplate) p).getContent() != null
                        && !((PromptTemplate) p).getContent().isBlank()));
    }
}
