package com.jd.mallcoo.tuan.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.service.contract.request.GetIsHasMarketRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetMarketListByIdListRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetMarketRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetRecommendRequest;
import com.jd.mallcoo.tuan.service.contract.response.*;
import com.jd.mallcoo.tuan.service.core.service.TuanMarketService;
import com.jd.mallcoo.tuan.common.Pager;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 促销活动
 */
@RestController
@RequestMapping("/Market/")
@Tag(name = "促销活动")
public class MarketController {

    @Autowired
    private TuanMarketService tuanMarketService;

    /**
     * 获取团购促销列表
     * @param request 请求参数
     * @return 团购促销列表响应
     */
    @PostMapping("GetMarketList")
    @Operation(summary = "获取团购促销列表")
    public ResultVO<Pager<MarketModel>> getMarketList(@RequestBody GetMarketRequest request) {
        return tuanMarketService.getMarketList(request);
    }

    /**
     * 判断是否存在团购
     * @param request 请求参数
     * @return 是否存在团购响应
     */
    @PostMapping("GetIsHasMarket")
    @Operation(summary = "判断是否存在团购")
    public ResultVO<MarketItem> getIsHasMarket(@RequestBody GetIsHasMarketRequest request) {
        return tuanMarketService.getIsHasMarket(request);
    }

    /**
     * 获取列表
     * @param request 请求参数
     * @return 消费卡列表响应
     */
    @PostMapping("GetConsumeCardListResponse")
    @Operation(summary = "获取列表")
    public ResultVO<List<GetConsumeCardListModel>> getConsumeCardListResponse(@RequestBody GetMarketRequest request) {
        return tuanMarketService.getConsumeCardListResponse(request);
    }

    /**
     * 获取列表-消费AI后台-通过名称+类型
     * @param request 请求参数
     * @return 推荐页面列表响应
     */
    @PostMapping("GetRecommendList")
    @Operation(summary = "获取列表-消费AI后台-通过名称+类型")
    public ResultVO<Pager<GetRecommendListItem>> getRecommendList(@RequestBody GetRecommendRequest request) {
        return tuanMarketService.getRecommendList(request);
    }

    /**
     * 根据类型+Id集合查询
     * @param request 请求参数
     * @return 促销活动列表响应
     */
    @PostMapping("GetMarketListByIdList")
    @Operation(summary = "根据类型+Id集合查询")
    public ResultVO<List<GetMarketListByIdListItem>> getMarketListByIdList(@RequestBody GetMarketListByIdListRequest request) {
        return tuanMarketService.getMarketListByIdList(request);
    }
}
