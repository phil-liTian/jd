package com.jd.mallcoo.tuan.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.service.contract.dto.TuanResultModel;
import com.jd.mallcoo.tuan.service.contract.request.*;
import com.jd.mallcoo.tuan.service.contract.response.CategoryDto;
import com.jd.mallcoo.tuan.service.contract.response.GoodsLimitActivityListResultModel;
import com.jd.mallcoo.tuan.service.contract.response.TuanActivityDetailResultl;
import com.jd.mallcoo.tuan.service.contract.response.TuanListResultModel;
import com.jd.mallcoo.tuan.service.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.service.core.service.TuanActivityService;
import com.jd.mallcoo.tuan.service.core.service.TuanQueryService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;

@RestController
@RequestMapping("/Tuan/")
@Tag(name = "团购管理")
public class TuanController {

    @Autowired
    private Environment environment;

    @Autowired
    private TuanQueryService tuanQueryService;

    @Autowired
    private CategoryRepository categoryRepository;

    @Autowired
    private TuanActivityService tuanActivityService;

    /**
     * 获取团购列表
     *
     * @param param 请求参数
     * @return 团购列表结果
     */
    @PostMapping("GetList")
    @Operation(summary = "获取团购列表")
    public ResultVO<TuanListResultModel> getList(@RequestBody GetTuanList param) {
        return tuanQueryService.getTuanList(param);
    }

    /**
     * 通过商场列表查询团购列表
     *
     * @param param 请求参数
     * @return 团购列表结果
     */
    @PostMapping("GetTuanListByMallIds")
    @Operation(summary = "通过商场列表查询团购列表")
    public ResultVO<TuanListResultModel> getTuanListByMallIds(@RequestBody GetTuanListByMallIdsRequest param) {
        return tuanQueryService.getTuanListByMallIds(param);
    }

    /**
     * 获取商户团购列表
     *
     * @param param 请求参数
     * @return 团购列表结果
     */
    @PostMapping("GetShopTuanList")
    @Operation(summary = "获取商户团购列表")
    public ResultVO<TuanListResultModel> getShopTuanList(@RequestBody GetShopTuanListRequest param) {
        return tuanQueryService.getShopTuanList(param);
    }

    /**
     * 获取团购分类
     *
     * @param param 请求参数
     * @return 分类列表
     */
    @PostMapping("GetCategorys")
    @Operation(summary = "获取团购分类")
    @IgnoreResponseBodyAdvice
    public ResultVO<List<CategoryDto>> getCategorys(@RequestBody GetByMallIdRequest param) {
        var categoryList = categoryRepository.getCategoryList(param.getMallID());
        if (categoryList != null) {
            List<CategoryDto> data = new ArrayList<>(categoryList.size());
            categoryList.forEach(x -> {
                CategoryDto cgDto = new CategoryDto();
                cgDto.setId(x.getId());
                cgDto.setName(x.getName());
                cgDto.setWeight(x.getWeight());
                data.add(cgDto);
            });
            return new ResultVO<>(data);
        }
        return new ResultVO<>(new ArrayList<>());
    }

    /**
     * 获取团购详情
     *
     * @param param 请求参数
     * @return 团购详情结果
     */
    @PostMapping("GetTuan")
    @Operation(summary = "获取团购详情")
    public ResultVO<TuanResultModel> getTuan(@RequestBody TuanDetailRequest param) {
        return tuanQueryService.getTuan(param);
    }

    /**
     * 根据TuanIds获取团购列表
     *
     * @param param 请求参数
     * @return 团购列表结果
     */
    @PostMapping("GetTuanListByIds")
    @Operation(summary = "根据TuanIds获取团购列表")
    public ResultVO<TuanListResultModel> getTuanListByIds(@RequestBody GetTuanListByIdsRequest param) {
        return tuanQueryService.getTuanListByIds(param);
    }

    /**
     * 获取商品限购机会活动列表
     *
     * @param param 请求参数
     * @return 商品限购活动列表结果
     */
    @PostMapping("GetGoodsLimitChanceActivityList")
    @Operation(summary = "获取商品限购机会活动列表")
    public ResultVO<GoodsLimitActivityListResultModel> getGoodsLimitChanceActivityList(@RequestBody GetGoodsLimitActivityListRequest param) {
        return tuanActivityService.getGoodsLimitChanceActivityList(param);
    }

    /**
     * 添加用户购买机会
     *
     * @param param 请求参数
     * @return 响应结果
     */
    @PostMapping("AddUserExtraBuyChance")
    @Operation(summary = "添加用户购买机会")
    public ResultVO<Void> addUserExtraBuyChance(@RequestBody AddUserBuyChanceRequest param) {
        return tuanActivityService.addUserExtraBuyChance(param);
    }

    /**
     * 根据Ids获取商品限购机会活动列表
     *
     * @param param 请求参数
     * @return 团购活动列表结果
     */
    @PostMapping("GetTuanActivityListByIds")
    @Operation(summary = "根据Ids获取商品限购机会活动列表")
    public ResultVO<List<TuanActivityDetailResultl>> getTuanActivityListByIds(@RequestBody GetActivityListByIdsRequest param) {
        return tuanActivityService.getTuanActivityListByIds(param);
    }
}
