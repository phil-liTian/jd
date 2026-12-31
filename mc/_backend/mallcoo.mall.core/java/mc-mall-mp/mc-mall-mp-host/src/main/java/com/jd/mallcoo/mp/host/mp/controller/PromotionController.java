package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.hui.HuiClient;
import com.jd.mallcoo.mp.common.client.hui.dto.response.HuiResponse;
import com.jd.mallcoo.mp.mp.contract.request.promotion.GetCategoryTypeListRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.promotion.CategoryTypeModel;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;

/**
 * 活动分类控制器
 * 对应 .NET: Mc.Mall.MP.WebSite Promotion/GetCategoryTypeList
 * 透传至 hui-service
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Promotion/")
@Tag(name = "活动分类管理")
public class PromotionController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(PromotionController.class);

    @Autowired
    private HuiClient huiClient;

    /**
     * 获取活动分类列表
     * CategoryType 映射为 hui-service 的 UsedForType
     * CategoryID 映射为 hui-service 的 ParentID
     *
     * @param request 请求参数
     * @return 分类列表
     */
    @PostMapping("GetCategoryTypeList")
    @Operation(summary = "获取活动分类列表")
    public ApiResponse<List<CategoryTypeModel>> getCategoryTypeList(@RequestBody GetCategoryTypeListRequest request) {
        try {
            com.jd.mallcoo.mp.common.client.hui.dto.request.GetCategoryTypeListRequest huiRequest =
                    new com.jd.mallcoo.mp.common.client.hui.dto.request.GetCategoryTypeListRequest()
                            .setMallID(request.getMallID())
                            .setParentID(request.getCategoryID())
                            .setUsedForType(request.getCategoryType());

            HuiResponse<List<com.jd.mallcoo.mp.common.client.hui.dto.response.CategoryTypeModel>> response =
                    huiClient.getCategoryTypeList(huiRequest);
            if (response == null || !response.isSuccess() || response.getData() == null) {
                return success(new ArrayList<>());
            }

            List<CategoryTypeModel> result = new ArrayList<>();
            for (com.jd.mallcoo.mp.common.client.hui.dto.response.CategoryTypeModel item : response.getData()) {
                result.add(new CategoryTypeModel()
                        .setCategoryID(item.getID())
                        .setCategoryName(item.getName())
                        .setTypeIcon(item.getTypeIcon()));
            }
            return success(result);
        } catch (Exception e) {
            logger.error("获取活动分类列表失败", e);
            return fail("获取活动分类列表失败: " + e.getMessage());
        }
    }
}
