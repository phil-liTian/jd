package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.mp.contract.response.CategoryDto;
import com.jd.mallcoo.tuan.mp.contract.response.PopListViewResponse;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("TuanPop/")
public class TuanPopController extends BaseController {

    @Autowired
    private TuanBusiness tuanBusiness;

    /**
     * 团购组件获取团购列表
     */
    @GetMapping("PopList")
    @Operation(summary = "团购组件获取团购列表")
    public ResultVO<List<CategoryDto>> popList(@RequestParam(value = "mallId") long mallId) {
        return ResultVOUtil.success(tuanBusiness.getList(mallId));
    }

    @GetMapping("PopListView")
    @Operation(summary = "团购组件列表视图")
    public ResultVO<PopListViewResponse> popListView(@RequestParam(value = "mallId") long mallId,
                                                     @RequestParam(value = "tuanName", required = false) String tuanName,
                                                     @RequestParam(value = "categoryId", required = false) Integer categoryId,
                                                     @RequestParam(value = "type", required = false) Integer type,
                                                     @RequestParam(value = "pageIndex", defaultValue = "1") int pageIndex,
                                                     @RequestParam(value = "pageSize", defaultValue = "10") int pageSize) {

        return ResultVOUtil.success(tuanBusiness.getPopTuanList(mallId, tuanName, categoryId, type, pageIndex, pageSize));
    }
}