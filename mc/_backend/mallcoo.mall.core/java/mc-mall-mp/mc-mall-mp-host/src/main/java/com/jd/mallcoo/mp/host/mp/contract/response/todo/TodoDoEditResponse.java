package com.jd.mallcoo.mp.host.mp.contract.response.todo;

import com.jd.mallcoo.mp.pojo.dto.TodoDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 待处理事项编辑响应
 */
@Data
@Schema(description = "待处理事项编辑响应")
public class TodoDoEditResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "待处理事项对象")
    private TodoDTO todoDict;

    @Schema(description = "错误信息")
    private String err;

    public static TodoDoEditResponse success(TodoDTO todoDict) {
        TodoDoEditResponse response = new TodoDoEditResponse();
        response.setSuccess(true);
        response.setTodoDict(todoDict);
        return response;
    }

    public static TodoDoEditResponse fail(String message) {
        TodoDoEditResponse response = new TodoDoEditResponse();
        response.setSuccess(false);
        response.setErr(message);
        return response;
    }
}