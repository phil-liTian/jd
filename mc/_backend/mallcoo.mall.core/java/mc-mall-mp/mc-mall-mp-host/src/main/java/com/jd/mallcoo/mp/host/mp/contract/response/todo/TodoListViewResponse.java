package com.jd.mallcoo.mp.host.mp.contract.response.todo;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.pojo.dto.TodoDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 待处理事项列表视图响应
 */
@Data
@Schema(description = "待处理事项列表视图响应")
public class TodoListViewResponse {

    @Schema(description = "分页数据")
    private Pager<TodoDTO> pager;
}