package com.jd.mallcoo.mp.mp.contract.response.operation;

import com.jd.mallcoo.mp.mp.contract.dto.OperationViewModel;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 运营列表视图响应DTO
 * 对应 listView() 和 listSeniorView() 方法返回
 */
@Data
@Schema(description = "运营列表视图响应")
public class OperationListViewResponse {
    
    @Schema(description = "列表数据")
    private List<OperationViewModel> list;
    
    @Schema(description = "总记录数")
    private Integer total;
    
    @Schema(description = "当前页码")
    private Integer pageIndex;
    
    @Schema(description = "每页大小")
    private Integer pageSize;
    
    @Schema(description = "分页HTML")
    private String pager;
    
    @Schema(description = "产品线列表")
    private List<BasicData> productList;
    
    @Schema(description = "是否成功")
    private Boolean success;
    
    @Schema(description = "消息")
    private String mess;
}
