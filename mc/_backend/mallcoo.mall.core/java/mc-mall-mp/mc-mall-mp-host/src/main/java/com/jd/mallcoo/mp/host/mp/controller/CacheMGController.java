package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.cache.IndexSummaryCache;
import com.jd.mallcoo.mp.common.cache.MainTenanceCache;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 缓存管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.CacheMGController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("CacheMG/")
@Tag(name = "缓存管理")
public class CacheMGController extends BaseController {

    @Autowired
    private IndexSummaryCache indexSummaryCache;

    @Autowired
    private MainTenanceCache mainTenanceCache;

    /**
     * 移除首页数据统计缓存
     *
     * @param mallID 商场ID
     * @return 操作结果消息
     */
    @GetMapping("RemoveCache")
    @Operation(summary = "移除首页数据统计缓存")
    public ApiResponse<String> removeCache(@RequestParam("mallID") Long mallID) {
        Boolean result = indexSummaryCache.remove(mallID);
        if (result) {
            return ApiResponse.success("缓存清空成功");
        }
        return ApiResponse.fail("缓存清空失败");
    }

    /**
     * 移除维保管理商场总用户数缓存
     *
     * @param mallID 商场ID
     * @return 操作结果消息
     */
    @GetMapping("RemoveTotalUsersCache")
    @Operation(summary = "移除维保管理商场总用户数缓存")
    public ApiResponse<String> removeTotalUsersCache(@RequestParam("mallID") Long mallID) {
        Boolean result = mainTenanceCache.remove("TotalUsers" + mallID);
        if (result) {
            return ApiResponse.success("缓存清空成功");
        }
        return ApiResponse.fail("缓存清空失败");
    }
}
