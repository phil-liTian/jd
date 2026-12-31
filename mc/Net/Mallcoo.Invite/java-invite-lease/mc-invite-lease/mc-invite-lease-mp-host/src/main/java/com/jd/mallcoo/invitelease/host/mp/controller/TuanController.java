package com.jd.mallcoo.invitelease.host.mp.controller;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.request.RuleListRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.SubGoodsLimitActivityResultModelDto;
import com.jd.mallcoo.invitelease.mp.core.client.tuan.dto.GetGoodsLimitActivityListRequest;
import com.jd.mallcoo.invitelease.mp.core.service.TuanService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 团购限时活动控制器
 * 对应 C# TuanController
 * @author mallcoo
 */
@RestController
@Tag(name = "团购限时活动")
@RequestMapping("Tuan/")
public class TuanController extends BaseController {

    @Autowired
    private TuanService tuanService;

    /**
     * 获取团购限时活动列表
     * 对应 C# ListView 方法
     *
     * @param request 规则列表查询请求参数
     * @return 包含列表和分页信息的响应
     */
    @PostMapping("ListView")
    @Operation(summary = "获取团购限时活动列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Pager<SubGoodsLimitActivityResultModelDto>> listView(@RequestBody RuleListRequest request) {

        // 构建请求参数
        GetGoodsLimitActivityListRequest serviceRequest = new GetGoodsLimitActivityListRequest();
        serviceRequest.MallID = request.getMallId();
        serviceRequest.Name = request.getName();
        serviceRequest.PageIndex = request.getPageIndex();
        serviceRequest.PageSize = request.getPageSize();

        // 调用团购服务获取数据
        ResponseModel<Pager<SubGoodsLimitActivityResultModelDto>> response = tuanService.getGoodsLimitActivityList(serviceRequest);

        return response;
    }
}