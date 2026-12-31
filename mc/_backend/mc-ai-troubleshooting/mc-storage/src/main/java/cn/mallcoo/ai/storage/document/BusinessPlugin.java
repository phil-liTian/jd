package cn.mallcoo.ai.storage.document;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;
import java.util.List;

/**
 * 业务插件配置。允许在不改代码的情况下扩展特定业务的 HTTP 数据源。
 * <p>
 * 请求体构造：requestTemplate 有值则做变量插值，为空则直接用 pluginParams 作为请求体。
 * 系统自动注入变量：${mallId} ${startTime}/${StartTime} ${endTime}/${EndTime}（北京时间）。其余变量来自 pluginParams（LLM 传入）。
 * <p>
 * 响应解析：由 responseSpec 配置控制。successCodePath 判断业务成功/失败，
 * dataPath 提取业务数据传给 LLM，errorMessagePath 在失败时提取错误原因。
 * 三者均为空时整个响应 JSON 直传 LLM。
 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_business_plugin")
public class BusinessPlugin {

    @Id
    private String id;

    @Indexed(unique = true)
    private String pluginCode;

    private String pluginName;

    @Indexed
    private String businessTag;

    /** 能力摘要，注入 LLM 系统提示词，让模型知道何时调用此插件 */
    private String description;

    // ---- HTTP 调用配置 ----

    private String url;
    private String method;       // GET | POST
    /** cookie（使用 mpSession）/ bearer（使用 bearerToken）/ none */
    private String authType;
    private String bearerToken;  // authType=bearer 时使用
    /**
     * 请求体内容类型：json（默认）| form（multipart/form-data）| urlencoded（application/x-www-form-urlencoded）
     * URL 字段支持 ${mallId} 等系统变量，可将参数注入到 query string。
     */
    private String contentType;

    /**
     * 请求体模板（可选）。
     * 系统变量 ${mallId}、${startTime}/${StartTime}、${endTime}/${EndTime} 自动注入（北京时间）；其余 ${varName} 从 pluginParams 插值。
     * 为空时直接将 pluginParams 序列化为 JSON 请求体（自动补注 mallId）。
     */
    private String requestTemplate;

    // ---- 执行控制 ----

    /** HTTP 请求超时秒数，默认 10s。配置范围建议 5–120。 */
    @Builder.Default
    private int timeoutSeconds = 10;

    // ---- 响应解析（全部可选，为空则原始 JSON 直传 LLM）----

    /**
     * 响应解析规格。配置如何从接口响应中判断成功/失败、提取业务数据、获取错误原因。
     * 全部字段均可选，不配置时整个响应 JSON 直传 LLM。
     */
    private ResponseSpec responseSpec;

    // ---- 参数元数据（供 PromptMiddleware 生成提示词）----

    /**
     * LLM 构造 pluginParams 时需要传入的参数列表。
     * mallId / startTime / endTime 系统自动注入，不需要列出。
     */
    private List<ParamSpec> params;

    /** 原始 OpenAPI JSON（存档用，不参与运行时逻辑） */
    private String rawSchema;

    private boolean enabled;

    /** 创建人 ID（CMSUserDTO.id） */
    private String creatorId;
    private String creatorName;
    private String updaterId;
    private String updaterName;

    private Instant createdAt;
    private Instant updatedAt;

    /** 系统时间窗口变量（多种占位符均支持系统注入） */
    private static final String[] TIME_WINDOW_VARS = {
            "${startTime}", "${endTime}", "${StartTime}", "${EndTime}",
            "${timeStart}", "${timeEnd}"
    };

    /**
     * 该插件是否按时间窗口查询（requestTemplate 或 url 引用了时间窗口占位符）。
     * 为 true 时必须有用户提供的 timeStart/timeEnd 才会发起调用：
     * DataSourceTools 与 PluginCallTool 双层拦截，系统不做任何默认时间兜底
     * （曾因兜底「最近 2 小时」导致停车记录查历史订单返回空的线上问题）。
     */
    public boolean usesTimeWindow() {
        return containsTimeVar(requestTemplate) || containsTimeVar(url);
    }

    private static boolean containsTimeVar(String text) {
        if (text == null) return false;
        for (String var : TIME_WINDOW_VARS) {
            if (text.contains(var)) return true;
        }
        return false;
    }

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class ParamSpec {
        private String name;
        private String description;
        private boolean required;
        private String type;  // string | number | boolean（仅提示）
    }

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class ResponseSpec {
        /**
         * 成功码字段路径（点分隔），如 "m"、"code"、"data.status"。
         * 为空则不做成功判断，直接提取数据。
         */
        private String successCodePath;
        /**
         * 成功的合法值，逗号分隔，如 "1" 或 "0,200"。
         * successCodePath 有值时必填；实际码不在此列表则视为业务失败。
         */
        private String successCodeValues;
        /**
         * 业务数据路径，如 "d"、"data.records"、"result.list"。
         * 为空则取整个响应体传给 LLM。支持对象和数组，数组时每个元素作为一条记录。
         */
        private String dataPath;
        /**
         * 错误信息路径，如 "e"、"message"、"data.errMsg"。
         * 业务失败时从此路径提取错误描述，作为 blocked reason 返回给 LLM。
         */
        private String errorMessagePath;
    }
}
