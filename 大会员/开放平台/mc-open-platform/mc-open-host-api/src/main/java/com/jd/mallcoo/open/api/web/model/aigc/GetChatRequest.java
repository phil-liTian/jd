package com.jd.mallcoo.open.api.web.model.aigc;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import java.util.ArrayList;
import java.util.List;

/**
 * 获取AIGC接口入参
 */
@Data
public class GetChatRequest {

    /**
     * 场景Id
     */
    @JsonProperty("ScenarioIDNo")
    private String scenarioIdNo;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 会话ID
     */
    @JsonProperty("SessionID")
    private String sessionID;

    /**
     * 业务数据
     */
    @JsonProperty("ExtraData")
    private String extraData;

    /**
     * 业务prompt
     */
    @JsonProperty("UserPromptList")
    private List<PromptModel> userPromptList;

    /**
     * 用户输入
     */
    @JsonProperty("InputList")
    private List<PromptModel> inputList;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 控制模型应该如何响应函数调换，和场景配置超参里面functionCall 是同一字段。优先使用接口传的functionCall。
     */
    @JsonProperty("FunctionCall")
    private String functionCall;

    /**
     * functions 函数名称，名称和场景配置function配置里面的名称做匹配
     */
    @JsonProperty("FunctionsNameList")
    private List<String> functionsNameList;

    /**
     * 工具名称集合
     */
    @JsonProperty("ToolNameList")
    private List<ToolNameModel> toolNameList;

    /**
     * 工具调用方式
     */
    @JsonProperty("ToolChoice")
    private String toolChoice;

    /**
     * 工具历史调用结果集合（带方法返回值的）
     */
    @JsonProperty("ToolHistoryList")
    private List<ToolHistory> toolHistoryList;

    /**
     * 调用类别 1:业务调用 2:调试调用 3:重试调用
     */
    @JsonProperty("InvokeType")
    private Integer invokeType = 1;

    public GetChatRequest() {
        this.userPromptList = new ArrayList<>();
        this.inputList = new ArrayList<>();
    }
}
