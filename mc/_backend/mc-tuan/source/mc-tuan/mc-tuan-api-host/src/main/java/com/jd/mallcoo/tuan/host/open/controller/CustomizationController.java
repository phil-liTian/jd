package com.jd.mallcoo.tuan.host.open.controller;

import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.CategoryDto;
import com.jd.mallcoo.tuan.api.contract.request.GetTuanListRequest;
import com.jd.mallcoo.tuan.api.contract.response.TuanModelListItem;
import com.jd.mallcoo.tuan.api.core.service.TradeCache;
import com.jd.mallcoo.tuan.api.core.service.TuanQueryService;
import com.jd.mallcoo.tuan.api.core.service.TuanService;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.TuanImageShowType;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 定制
 */
@RestController
@RequestMapping("/Customization/")
@Tag(name = "定制")
public class CustomizationController {

    @Autowired
    private TuanService tuanService;
    @Autowired
    private TuanQueryService tuanQueryService;
    @Autowired
    private TradeCache tradeCache;

    /**
     * 定制团购列表
     *
     * @param request 获取团购列表请求
     * @return 团购列表响应
     */
    @PostMapping("GetTuanList")
    @Operation(summary = "定制团购列表")
    public ResultVO<TuanModelListItem> getTuanList(@RequestBody GetTuanListRequest request) {
        if (request == null || request.getMallID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        List<CategoryDto> categoryList = tradeCache.getCache("getcategorylist-" + request.getMallID(), () -> tuanQueryService.categoryList(request.getMallID()), null, new TypeReference<List<CategoryDto>>() {}, 60, true);

        ResultVO<TuanModelListItem> result = tradeCache.getCache(request.getCacheKey(), () -> tuanService.getTuanList(request, categoryList), null, new TypeReference<ResultVO<TuanModelListItem>>() {}, 5, request.getPageIndex() < 3);

        if (result.code == CodeEnum.SUCCESS.getCode()) {
            var globalconfig = tuanQueryService.getGlobalConfig(request.getMallID());
            result.data.setTuanListType(globalconfig == null ? 0 : globalconfig.getTuanListType());
            result.data.setServerTime(System.currentTimeMillis());
            result.data.setShowSoldout(globalconfig != null && globalconfig.isShowSoldout());
            result.data.setTuanImageShowType(globalconfig == null || globalconfig.getImageShowType() == TuanImageShowType.None.getCode() ? 1 : globalconfig.getImageShowType());
            return result;
        }
        return result;
    }
}