package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.contract.response.basic.TreeData;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 字典列表视图响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "字典列表视图响应")
public class BasicDataListViewResponse {

    @Schema(description = "数据列表")
    private List<BasicData> dataList;

    @Schema(description = "总数")
    private Long total;

    @Schema(description = "分页信息")
    private Pager<?> pager;
}
