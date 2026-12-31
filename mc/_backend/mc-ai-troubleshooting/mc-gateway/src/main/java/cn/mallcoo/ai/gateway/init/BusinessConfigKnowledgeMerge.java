package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.BusinessConfig;

/**
 * 启动种子与存量配置合并时，保护运营在 UI 维护的知识通道字段。
 * seed 仅在对应字段「存量为空」时写入；存量已有内容则保留。
 */
public final class BusinessConfigKnowledgeMerge {

    private BusinessConfigKnowledgeMerge() {}

    public static void mergeKnowledgeFields(BusinessConfig existing, BusinessConfig seed) {
        if (existing == null || seed == null) return;
        mergePromptOverrides(existing, seed);
        if (isBlank(existing.getBusinessRulesMd()) && !isBlank(seed.getBusinessRulesMd())) {
            existing.setBusinessRulesMd(seed.getBusinessRulesMd());
        }
        if (isBlank(existing.getDifyDatasetId()) && !isBlank(seed.getDifyDatasetId())) {
            existing.setDifyDatasetId(seed.getDifyDatasetId());
        }
    }

    private static void mergePromptOverrides(BusinessConfig existing, BusinessConfig seed) {
        BusinessConfig.PromptOverrides live = existing.getPromptOverrides();
        if (live == null) {
            live = BusinessConfig.PromptOverrides.builder().build();
            existing.setPromptOverrides(live);
        }
        BusinessConfig.PromptOverrides seedPo = seed.getPromptOverrides();
        if (seedPo == null) return;
        if (isBlank(live.getSystemPromptSuffix()) && !isBlank(seedPo.getSystemPromptSuffix())) {
            live.setSystemPromptSuffix(seedPo.getSystemPromptSuffix());
        }
    }

    private static boolean isBlank(String s) {
        return s == null || s.isBlank();
    }
}
