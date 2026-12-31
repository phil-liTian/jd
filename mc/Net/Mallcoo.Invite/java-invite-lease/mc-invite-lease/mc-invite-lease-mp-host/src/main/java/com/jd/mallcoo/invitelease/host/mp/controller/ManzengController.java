package com.jd.mallcoo.invitelease.host.mp.controller;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.request.RuleListRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.SubGetRuleInfoModelDto;
import com.jd.mallcoo.invitelease.mp.core.client.mangzeng.dto.GetRuleInfoListRequest;
import com.jd.mallcoo.invitelease.mp.core.service.ManzengService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


/**
 * 满赠规则控制器
 * 对应 C# ManzengController
 * @author mallcoo
 */
@RestController
@Tag(name = "满赠规则")
@RequestMapping("Manzeng/")
public class ManzengController extends BaseController {

    @Autowired
    private ManzengService manzengService;

    /**
     * 获取满赠规则列表
     * 对应 C# ListView 方法
     *
     * @param request 规则列表查询请求参数
     * @return 包含列表和分页信息的响应
     */
    @PostMapping("ListView")
    @Operation(summary = "获取满赠规则列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Pager<SubGetRuleInfoModelDto>> listView(@RequestBody RuleListRequest request) {

        // 构建请求参数
        GetRuleInfoListRequest serviceRequest = new GetRuleInfoListRequest();
        serviceRequest.MallID = request.getMallId();
        serviceRequest.Name = request.getName();
        serviceRequest.PageIndex = request.getPageIndex();
        serviceRequest.PageSize = request.getPageSize();

        // 调用满赠服务获取数据
        ResponseModel<Pager<SubGetRuleInfoModelDto>> response = manzengService.getRuleInfoList(serviceRequest);

        return response;
    }
}