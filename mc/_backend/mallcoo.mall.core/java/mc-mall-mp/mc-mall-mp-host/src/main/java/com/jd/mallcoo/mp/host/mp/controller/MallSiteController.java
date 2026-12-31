package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.mallsite.ListPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallsite.ListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallsite.MallSiteDoEditRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallsite.UpdateStatusRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.mallsite.ListPageResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.mallsite.ListViewResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.mallsite.MallSiteDoEditResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallSiteRepo;
import com.jd.mallcoo.mp.pojo.entity.index.MallSite;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;



/**
 * 商场站点控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.MallSiteController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("MallSite/")
@Tag(name = "商场站点管理")
public class MallSiteController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(MallSiteController.class);

    @Autowired
    private MallSiteRepo mallSiteRepo;

    /**
     * 商场站点列表页面
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("List")
    @Operation(summary = "商场站点列表页面")
    public ApiResponse<ListPageResponse> list(@ModelAttribute ListPageRequest request) {
        try {
            ListPageResponse response = ListPageResponse.success();
            response.setMallID(request.getMallID());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取商场站点列表页面失败", ex);
            return ApiResponse.fail("获取商场站点列表页面失败: " + ex.getMessage());
        }
    }

    /**
     * 获取应用列表数据
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("ListView")
    @Operation(summary = "获取应用列表")
    @CheckPermission(Permission.MALL_SITE_LIST)
    public ApiResponse<ListViewResponse> listView(@ModelAttribute ListViewRequest request) {
        try {
            ListViewResponse response = ListViewResponse.success();

            // 查询列表数据
            List<MallSite> list = mallSiteRepo.getList(
                request.getMallID(),
                request.getName(),
                request.getStatus(),
                request.getPageIndex(),
                request.getPageSize()
            );
            long count = mallSiteRepo.getCount(request.getMallID(), request.getName(), request.getStatus());

            // 生成分页器
            String pager = generatePager(request.getPageIndex(), request.getPageSize(), (int) count, request.getJsFunc());

            // 转换为 MallSiteItem
            List<ListViewResponse.MallSiteItem> items = list.stream().map(site -> {
                ListViewResponse.MallSiteItem item = new ListViewResponse.MallSiteItem();
                item.setId(site.getID());
                item.setMallID(site.getMallID());
                item.setName(site.getName());
                item.setStatus(site.getStatus());
                item.setCreateTime(site.getCreateTime() != null ? site.getCreateTime().toString() : null);
                item.setUpdateTime(site.getUpdateTime() != null ? site.getUpdateTime().toString() : null);
                return item;
            }).collect(java.util.stream.Collectors.toList());

            response.setMallID(request.getMallID());
            response.setName(request.getName());
            response.setStatus(request.getStatus());
            response.setJsFunc(request.getJsFunc());
            response.setPageIndex(request.getPageIndex());
            response.setPageSize(request.getPageSize());
            response.setItems(items);
            response.setTotalCount(count);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取应用列表失败", ex);
            return ApiResponse.fail("获取应用列表失败: " + ex.getMessage());
        }
    }

    /**
     * 应用列表新增/编辑保存
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("MallSiteDoEdit")
    @Operation(summary = "应用列表保存")
    public ApiResponse<MallSiteDoEditResponse> mallSiteDoEdit(@ModelAttribute MallSiteDoEditRequest request) {
        Map<String, Object> result = new HashMap<>();
        boolean flag = false;
        MallSite mallSiteDict = null;
        
        try {
            if (request.getPostData() == null || request.getPostData().isEmpty()) {
                return ApiResponse.success(MallSiteDoEditResponse.fail("表单数据不能为空"));
            }
            
            // 解析表单数据
            MallSite model = JsonUtil.parseObject(request.getPostData(), MallSite.class);
            if (model == null) {
                return ApiResponse.success(MallSiteDoEditResponse.fail("解析表单数据失败"));
            }
            
            Long updateID = getCurrentUserId();
            String updateName = getCurrentUserName();
            
            if (model.getID() != null && model.getID() > 0) {
                // 编辑
                if (!"false".equals(request.getSimilarName())) {
                    boolean isExistsName = mallSiteRepo.isExistsName(model.getName(), request.getMallID());
                    if (isExistsName) {
                        return ApiResponse.success(MallSiteDoEditResponse.fail("保存失败,名称重复"));
                    }
                }
                model.setMallID(request.getMallID());
                model.setUpdatorID(updateID);
                model.setUpdator(updateName);
                model.setUpdateTime(LocalDateTime.now());
                boolean success = mallSiteRepo.modifyMallSite(model);
                if (success) {
                    flag = true;
                    mallSiteDict = model;
                }
            } else {
                // 新增
                boolean isExistsName = mallSiteRepo.isExistsName(model.getName(), request.getMallID());
                if (isExistsName) {
                    return ApiResponse.success(MallSiteDoEditResponse.fail("保存失败,名称重复"));
                }
                
                model.setMallID(request.getMallID());
                model.setCreaterID(updateID);
                model.setCreater(updateName);
                model.setCreateTime(LocalDateTime.now());
                boolean success = mallSiteRepo.insertMallSite(model);
                if (success) {
                    flag = true;
                    mallSiteDict = model;
                }
            }
            
            MallSiteDoEditResponse response = new MallSiteDoEditResponse();
            response.setSuccess(flag);
            response.setMallSiteDict(mallSiteDict);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("保存应用列表失败", ex);
            return ApiResponse.success(MallSiteDoEditResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 逻辑删除，修改状态为-1
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("UpdateStatus")
    @Operation(summary = "更新状态")
    public ApiResponse<Map<String, Object>> updateStatus(@ModelAttribute UpdateStatusRequest request) {
        try {
            Long updateID = getCurrentUserId();
            String updateName = getCurrentUserName();
            boolean result = mallSiteRepo.updateStatus(request.getId(), updateID, updateName);
            
            Map<String, Object> response = new HashMap<>();
            response.put("success", result);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("更新状态失败", ex);
            Map<String, Object> response = new HashMap<>();
            response.put("success", false);
            response.put("err", ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 生成分页HTML
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (jsFunc == null || jsFunc.isEmpty()) {
            return "";
        }

        int totalPages = (int) Math.ceil((double) totalCount / pageSize);
        if (totalPages <= 1) {
            return "";
        }

        StringBuilder pager = new StringBuilder();
        pager.append("<div class=\"pagination\">");

        // 上一页
        if (pageIndex > 1) {
            pager.append(String.format("<a href=\"javascript:%s\" class=\"prev\">上一页</a>",
                    jsFunc.replace("{0}", String.valueOf(pageIndex - 1))));
        }

        // 页码
        int startPage = Math.max(1, pageIndex - 2);
        int endPage = Math.min(totalPages, pageIndex + 2);

        if (startPage > 1) {
            pager.append(String.format("<a href=\"javascript:%s\">1</a>",
                    jsFunc.replace("{0}", "1")));
            if (startPage > 2) {
                pager.append("<span>...</span>");
            }
        }

        for (int i = startPage; i <= endPage; i++) {
            if (i == pageIndex) {
                pager.append(String.format("<span class=\"current\">%d</span>", i));
            } else {
                pager.append(String.format("<a href=\"javascript:%s\">%d</a>",
                        jsFunc.replace("{0}", String.valueOf(i)), i));
            }
        }

        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                pager.append("<span>...</span>");
            }
            pager.append(String.format("<a href=\"javascript:%s\">%d</a>",
                    jsFunc.replace("{0}", String.valueOf(totalPages)), totalPages));
        }

        // 下一页
        if (pageIndex < totalPages) {
            pager.append(String.format("<a href=\"javascript:%s\" class=\"next\">下一页</a>",
                    jsFunc.replace("{0}", String.valueOf(pageIndex + 1))));
        }

        pager.append("</div>");
        return pager.toString();
    }
}
