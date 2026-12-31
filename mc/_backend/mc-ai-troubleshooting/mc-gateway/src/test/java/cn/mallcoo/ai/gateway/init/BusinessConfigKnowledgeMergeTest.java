package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.BusinessConfig;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

class BusinessConfigKnowledgeMergeTest {

    @Test
    void preserveExistingSuffixWhenSeedBlank() {
        BusinessConfig existing = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .systemPromptSuffix("已有剧本").build())
                .businessRulesMd("## 规则\n已有")
                .difyDatasetId("ds-park")
                .build();
        BusinessConfig seed = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder().build())
                .build();

        BusinessConfigKnowledgeMerge.mergeKnowledgeFields(existing, seed);

        assertEquals("已有剧本", existing.getPromptOverrides().getSystemPromptSuffix());
        assertEquals("## 规则\n已有", existing.getBusinessRulesMd());
        assertEquals("ds-park", existing.getDifyDatasetId());
    }

    @Test
    void applySeedSuffixWhenExistingBlank() {
        BusinessConfig existing = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder().build())
                .build();
        BusinessConfig seed = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .systemPromptSuffix("种子剧本").build())
                .businessRulesMd("## 种子规则")
                .difyDatasetId("ds-new")
                .build();

        BusinessConfigKnowledgeMerge.mergeKnowledgeFields(existing, seed);

        assertEquals("种子剧本", existing.getPromptOverrides().getSystemPromptSuffix());
        assertEquals("## 种子规则", existing.getBusinessRulesMd());
        assertEquals("ds-new", existing.getDifyDatasetId());
    }
}
