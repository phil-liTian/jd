package cn.mallcoo.ai.storage.document;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;

import java.util.Arrays;

/**
 * 故障分类公共枚举。
 *
 * 统一取代原先散落在 MasterAgent / 实体 / 前端的中文字面量（"配置问题"/"程序BUG"/...）。
 * 持久化与序列化均使用 {@link #label}（中文）：
 *   - MongoDB：经 MongoConverterConfig 注册的双向 Converter 按 label 读写，历史存量中文数据零迁移
 *   - REST / SSE：经 {@link JsonValue} 序列化为中文 label，前端无感
 *   - 结论识别：{@link #detect(String)} 按 {@link #keywords} 子串匹配，集中收纳识别规则
 */
public enum FaultCategory {

    CONFIG("配置问题", "配置问题", "配置错误", "配置未"),
    BUG("程序BUG", "程序bug", "代码缺陷", "研发介入"),
    DATA("数据问题", "数据问题", "数据异常"),
    DESIGN("设计如此", "设计如此", "认知偏差", "符合设计"),
    UNKNOWN("未知分类");

    /** 落库与对外输出的中文标识 */
    private final String label;
    /** 结论识别用的子串关键词（已小写，detect 时对文本 toLowerCase 后匹配） */
    private final String[] keywords;

    FaultCategory(String label, String... keywords) {
        this.label = label;
        this.keywords = keywords;
    }

    @JsonValue
    public String getLabel() {
        return label;
    }

    /**
     * 按 label 反查枚举。
     * @param label 中文标识，null 返回 null，未命中返回 {@link #UNKNOWN}
     */
    @JsonCreator
    public static FaultCategory fromLabel(String label) {
        if (label == null) return null;
        for (FaultCategory c : values()) {
            if (c.label.equals(label)) return c;
        }
        return UNKNOWN;
    }

    /**
     * 从结论文本识别故障分类。
     * 文本小写后按枚举声明顺序匹配关键词，首个命中即返回；无命中返回 {@link #UNKNOWN}。
     * 声明顺序与历史 detectFaultCategory 一致：CONFIG → BUG → DATA → DESIGN。
     */
    public static FaultCategory detect(String text) {
        if (text == null) return UNKNOWN;
        String lower = text.toLowerCase();
        for (FaultCategory c : values()) {
            if (c == UNKNOWN) continue;
            if (Arrays.stream(c.keywords).anyMatch(lower::contains)) return c;
        }
        return UNKNOWN;
    }

    /** 字符串拼接/日志输出时显示中文 label，避免误用 name() 导致回退英文 */
    @Override
    public String toString() {
        return label;
    }
}
