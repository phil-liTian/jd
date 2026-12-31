package com.jd.mallcoo.mp.mp.contract.response.operation;

import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 运营编辑页面响应DTO
 * 对应 edit() 方法返回
 */
@Data
@Schema(description = "运营编辑页面响应")
public class OperationEditResponse {
    
    @Schema(description = "商场信息")
    private Mall mall;
    
    @Schema(description = "区域列表")
    private List<BasicData> areaList;
    
    @Schema(description = "城市片区列表")
    private List<BasicData> cityAreaList;
    
    @Schema(description = "项目分级列表")
    private List<BasicData> projectTypeList;
    
    @Schema(description = "项目能级列表")
    private List<BasicData> projectLevelList;
    
    @Schema(description = "产品线列表")
    private List<BasicData> productList;
    
    @Schema(description = "是否成功")
    private Boolean success;
    
    @Schema(description = "消息")
    private String mess;
}
