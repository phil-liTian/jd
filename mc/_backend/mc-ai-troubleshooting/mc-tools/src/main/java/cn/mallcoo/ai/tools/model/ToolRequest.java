package cn.mallcoo.ai.tools.model;

import lombok.Builder;
import lombok.Data;

import java.time.Instant;
import java.util.List;
import java.util.Map;

/** FunctionTool 调用参数，由 Master/子Agent 传入 */
@Data
@Builder
public class ToolRequest {

    private String requestId;
    private String sessionId;
    private String channelId;
    private String businessTag;
    /** 链路追踪 SystemId 列表（来自 BusinessConfig.traceConfig.services） */
    private List<String> serviceNames;
    /** ELK 集中式日志 appName 列表（来自 BusinessConfig.centralLogConfig.services） */
    private List<String> appNames;

    private Instant timeWindowStart;
    private Instant timeWindowEnd;

    /** 可选过滤条件 */
    private String userId;
    private String mobile;
    /** 车牌号（停车场景，biz_log 标准入参非必填） */
    private String plateNo;

    /** 项目ID（mallId），mkassist 类接口必需，停车类接口以 MallID 传入 */
    private Long mallId;

    /** 发起排障的运营人员 ID（CMSUserDTO.id），审计追溯用 */
    private String operatorId;
    /** 运营人员姓名 */
    private String operatorName;

    /** 透传给工具的额外参数（如 trace 的 SystemId、Url 过滤） */
    private java.util.Map<String, Object> extraFilters;

    /**
     * 按源隔离的专属参数。LLM 经 query_data_sources 的 sourceParams 传入，dispatcher 按 source
     * 拆分后塞入。trace 的 searchReq、plugin 的动态参数等，各工具按需读取自己认识的 key。
     */
    private Map<String, Object> sourceParams;

    /** 运营侧 cookie（mp_session），由网关层提取后透传 */
    private String mpSession;
}
