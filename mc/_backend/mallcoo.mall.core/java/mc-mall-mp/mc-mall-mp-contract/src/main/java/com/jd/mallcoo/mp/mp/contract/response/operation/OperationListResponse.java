package com.jd.mallcoo.mp.mp.contract.response.operation;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;

/**
 * 运营列表页面响应DTO
 * 对应 list() 方法返回
 */
@Data
@Schema(description = "运营列表页面响应")
public class OperationListResponse {
    
    @Schema(description = "城市列表")
    private List<String> listCity;
    
    @Schema(description = "商场ID列表")
    private List<Long> mallIDList;
    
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
}
