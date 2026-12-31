package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.GetMallListRequest;
import com.jd.mallcoo.mp.contract.vo.MallSimple;
import com.jd.mallcoo.mp.service.MallConfigService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 公用
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/public")
@Tag(name = "公用")
public class PublicController {

    @Autowired
    private MallConfigService mallConfigService;

    @PostMapping("mall/simpleList")
    @Operation(summary = "获取项目列表(用于搜索框)")
    public BizResult<List<MallSimple>> getMallSimpleList(@RequestBody @Validated GetMallListRequest request) {
        return BizResultUtil.success(mallConfigService.getMallSimpleList(request));
    }
}
