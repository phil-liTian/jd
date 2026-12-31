package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.Region;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场申请列表页面响应
 */
@Data
@Schema(description = "商场申请列表页面响应")
public class ListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "页面标题")
    private String title;

    private List<Region> cityList;

    public static ListPageResponse success() {
        ListPageResponse response = new ListPageResponse();
        response.setViewName("List");
        response.setTitle("商场申请列表");
        return response;
    }

    public void setCityList(List<Region> regionList) {
        this.cityList = regionList;
    }
}
