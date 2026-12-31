package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallGroupDTO;
import com.jd.mallcoo.mp.host.mp.config.ServiceConfig;
import com.jd.mallcoo.mp.host.mp.contract.request.mallgroup.ListPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallgroup.ListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallgroup.MallListPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallgroup.MallListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.mallgroup.GetGroupJsTreeResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.mallgroup.ListPageResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.mallgroup.ListViewResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.mallgroup.MallListPageResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.mallgroup.MallListViewResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallGroupMapper;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallGroupRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallSubGroupRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import com.jd.mallcoo.mp.pojo.entity.group.MallSubGroup;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 商场集团控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.MallGroupController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("MallGroup/")
@Tag(name = "商场集团管理")
public class MallGroupController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(MallGroupController.class);

    @Autowired
    private MallGroupRepo mallGroupRepo;

    @Autowired
    private MallSubGroupRepo mallSubGroupRepo;

    @Autowired
    private MallRepository mallRepository;

    /**
     * 集团列表页面
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("List")
    @Operation(summary = "集团列表")
    @CheckPermission(Permission.MALL_GROUP_LIST)
    public ApiResponse<ListPageResponse> list(@ModelAttribute ListPageRequest request) {
        try {
            ListPageResponse response = ListPageResponse.success();
            
            // 权限判断
            CMSUserDTO user = getCurrentUser();
            if (user == null) {
                return ApiResponse.fail("用户未登录");
            }
            
            Integer identityType = user.getUserType();
            if (identityType == null || (identityType != 1 && identityType != 6)) {
                return ApiResponse.fail("没有权限访问此功能");
            }
            
            List<Long> groupIdList = new ArrayList<>();
            if (identityType == 6) {
                groupIdList = user.getGroupIdList();
            }
            
            // 获取搜索集团列表
            List<MallGroup> searchGroup = mallGroupRepo.findListByGroupIds(groupIdList);
            response.setGroupSearch(MallGroupMapper.INSTANCE.toDTOList(searchGroup));
            response.setGroupId(request.getGroupId());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团列表页面失败", ex);
            return ApiResponse.fail("获取集团列表页面失败: " + ex.getMessage());
        }
    }

    /**
     * 分页查询集团列表
     *
     * @param request 请求参数，包含分页信息和筛选条件
     * @return 分页结果，包含集团DTO列表
     */
    @GetMapping("ListView")
    @Operation(summary = "分页查询集团列表")
    @CheckPermission(Permission.MALL_GROUP_LIST)
    public ApiResponse<Pager<MallGroupDTO>> listView(@ModelAttribute ListViewRequest request) {
        try {
            // 权限判断
            CMSUserDTO user = getCurrentUser();
            if (user == null) {
                return ApiResponse.fail("用户未登录");
            }

            Integer identityType = user.getUserType();
            if (identityType == null || (identityType != 1 && identityType != 6)) {
                return ApiResponse.success(new Pager<>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>()));
            }

            List<Long> groupIdList = new ArrayList<>();
            if (identityType == 6) {
                groupIdList = user.getGroupIdList();
            }

            // 获取分页数据
            Pager<MallGroup> pagerResult = mallGroupRepo.pageByGroupIdListOrGroupId(groupIdList, request.getGroupId(),
                    request.getPageIndex(), request.getPageSize());

            // 转换为 DTO
            Pager<MallGroupDTO> dtoPager = new Pager<>(
                    pagerResult.getPageIndex(),
                    pagerResult.getPageSize(),
                    pagerResult.getTotalCount(),
                    MallGroupMapper.INSTANCE.toDTOList(pagerResult.getData())
            );

            return ApiResponse.success(dtoPager);
        } catch (Exception ex) {
            logger.error("分页查询集团列表失败", ex);
            return ApiResponse.fail("分页查询集团列表失败: " + ex.getMessage());
        }
    }

    /**
     * 集团商场列表页面
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("MallList")
    @Operation(summary = "集团商场列表")
    public ApiResponse<MallListPageResponse> mallList(@ModelAttribute MallListPageRequest request) {
        try {
            MallListPageResponse response = MallListPageResponse.success();
            
            // 权限判断
            CMSUserDTO user = getCurrentUser();
            if (user == null) {
                return ApiResponse.fail("用户未登录");
            }
            
            Integer identityType = user.getUserType();
            if (identityType == null || (identityType != 1 && identityType != 6 && identityType != 8)) {
                return ApiResponse.fail("没有权限访问此功能");
            }
            
            if (request.getMgroupID() == null || request.getMgroupID() <= 0) {
                return ApiResponse.success(response);
            }
            
            // 获取商场筛选数据
            List<Long> mallIdList = new ArrayList<>();
            if (identityType == 6 || identityType == 8) {
                mallIdList = user.getMallIdList();
            }
            
            List<Mall> mallList = mallRepository.getByGroupSp(mallIdList, request.getMgroupID(), request.getSubgroupID());
            response.setMallList(MallMapper.INSTANCE.toDTOList(mallList));
            
            // 获取城市筛选数据
            List<String> cityList = ServiceConfig.getCityList();
            if (cityList == null) {
                cityList = mallRepository.getListCitySp();
                ServiceConfig.setCityList(cityList);
            }
            response.setCityList(cityList);
            
            response.setMgroupID(request.getMgroupID());
            response.setSubgroupID(request.getSubgroupID());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团商场列表页面失败", ex);
            return ApiResponse.fail("获取集团商场列表页面失败: " + ex.getMessage());
        }
    }

    /**
     * 分页查询集团商场列表
     *
     * @param request 请求参数，包含分页信息和筛选条件
     * @return 分页结果，包含商场DTO列表
     */
    @GetMapping("MallListView")
    @Operation(summary = "分页查询集团商场列表")
    public ApiResponse<Pager<MallDTO>> mallListView(@ModelAttribute MallListViewRequest request) {
        try {
            // 权限判断
            CMSUserDTO user = getCurrentUser();
            if (user == null) {
                return ApiResponse.fail("用户未登录");
            }

            Integer identityType = user.getUserType();
            if (identityType == null || (identityType != 1 && identityType != 6 && identityType != 8)) {
                return ApiResponse.fail("没有权限访问此功能");
            }

            if (request.getMgroupID() == null || request.getMgroupID() <= 0) {
                return ApiResponse.success(new Pager<>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>()));
            }

            List<Long> mallIdList = new ArrayList<>();
            if (identityType == 6 || identityType == 8) {
                mallIdList = user.getMallIdList();
            }

            // 转换状态
            com.jd.mallcoo.mp.common.enums.Status status = null;
            if (request.getStatus() != null) {
                status = com.jd.mallcoo.mp.common.enums.Status.fromCode(request.getStatus());
            }

            // 获取分页数据
            Pager<Mall> pagerResult = mallRepository.pageByGroupMallSp(mallIdList, request.getMgroupID(),
                    request.getSubgroupId(), request.getMid(), request.getCity(),
                    request.getOnline(), status, request.getMalltype(),
                    request.getPageIndex(), request.getPageSize());

            // 转换为 DTO
            Pager<MallDTO> dtoPager = new Pager<>(
                    pagerResult.getPageIndex(),
                    pagerResult.getPageSize(),
                    pagerResult.getTotalCount(),
                    MallMapper.INSTANCE.toDTOList(pagerResult.getData())
            );

            return ApiResponse.success(dtoPager);
        } catch (Exception ex) {
            logger.error("分页查询集团商场列表失败", ex);
            return ApiResponse.fail("分页查询集团商场列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取集团JsTree数据
     *
     * @param mgroupId 集团ID
     * @return 操作结果
     */
    @GetMapping("GetGroupJsTree")
    @Operation(summary = "获取集团树形结构")
    public ApiResponse<GetGroupJsTreeResponse> getGroupJsTree(
            @RequestParam(value = "mgroupId", required = false) Long mgroupId) {
        try {
            if (mgroupId == null || mgroupId == 0) {
                return ApiResponse.fail("请传入集团ID");
            }
            
            // 获取集团信息
            MallGroup group = mallGroupRepo.findById(mgroupId);
            if (group == null) {
                return ApiResponse.fail("集团不存在");
            }
            
            // 获取当前用户的子集团ID列表
            CMSUserDTO user = getCurrentUser();
            List<Long> currentUserSubGroupIds = new ArrayList<>();
            // 注意：如果 CMSUserDTO 支持 getSubGroupIDList 方法，请取消下面的注释
            // if (user != null && user.getSubGroupIDList() != null) {
            //     currentUserSubGroupIds = user.getSubGroupIDList();
            // }
            
            // 获取子集团列表
            List<MallSubGroup> subgroups = mallSubGroupRepo.findListByGroupId(mgroupId, currentUserSubGroupIds);
            
            // 构建树形结构
            List<Map<String, Object>> subList = new ArrayList<>();
            for (MallSubGroup subgroup : subgroups) {
                Map<String, Object> subItem = new HashMap<>();
                subItem.put("id", group.getId() + subgroup.getId());
                subItem.put("subgid", subgroup.getId());
                subItem.put("text", subgroup.getName());
                subItem.put("icon", "onetree");
                subItem.put("url", "true");
                subList.add(subItem);
            }
            
            Map<String, Object> rootItem = new HashMap<>();
            rootItem.put("id", group.getId());
            rootItem.put("text", group.getName());
            rootItem.put("icon", "root");
            rootItem.put("children", subList);
            
            List<Map<String, Object>> treeData = new ArrayList<>();
            treeData.add(rootItem);
            
            GetGroupJsTreeResponse response = GetGroupJsTreeResponse.success();
            response.setGroupName(group.getName());
            response.setData(treeData);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团树形结构失败", ex);
            return ApiResponse.fail("获取集团树形结构失败: " + ex.getMessage());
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
