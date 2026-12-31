package cn.mallcoo.ai.storage.document;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/**
 * 系统提示词模板，存储 Agent 系统提示词内容。
 * K8s 下无需重新打包即可修改提示词。
 * Collection: mc_prompt_template
 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_prompt_template")
public class PromptTemplate {

    /** 排障主 Agent 系统提示词（策略：角色/安全/分类/时间解析/场景选择/终止/结论） */
    public static final String KEY_MASTER = "master_system_default";

    /** 工具使用说明书（sources 取值/sourceParams 结构/时间窗口系统行为），拼接在主提示词之后 */
    public static final String KEY_TOOLS_GUIDE = "tools_guide_default";

    @Id
    private String id;

    @Indexed(unique = true)
    private String templateKey;   // 模板标识，如 "master_system_default"

    private String content;       // 提示词完整文本

    private String description;   // 可选：说明/备注

    /** true=已被运行时手动编辑，PromptTemplateInitializer 跳过覆盖 */
    private Boolean customized;

    private Instant updatedAt;
}
