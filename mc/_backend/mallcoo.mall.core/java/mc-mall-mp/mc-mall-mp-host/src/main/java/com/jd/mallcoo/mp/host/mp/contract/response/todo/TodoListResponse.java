package com.jd.mallcoo.mp.host.mp.contract.response.todo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.index.Todo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 待处理事项列表响
 */
@Data
@Schema(description = "待处理事项列表响")
public class TodoListResponse {

    @Schema(description = "待处理事项类型列")
    private List<TodoType> todoList;

    private String todo;

    /**
     * 待处理事项类
     */
    @Data
    @Schema(description = "待处理事项类")
    public static class TodoType {
        @Schema(description = "类型编码")
        @JsonProperty("Code")
        private String code;

        @JsonProperty("Name")
        @Schema(description = "类型名称")
        private String name;

        @JsonProperty("Sort")
        @Schema(description = "排序")
        private Integer sort;
    }
}
