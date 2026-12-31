package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.custompage.ChangeStatusRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.custompage.CustomPageItemListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.custompage.DoSaveListRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.custompage.DoSaveRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.custompage.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CustomPageItemRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.CustomPageItem;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@RestController
@RequestMapping("CustomPageItem/")
@Tag(name = "自定义页面项管理")
public class CustomPageItemController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(CustomPageItemController.class);

    @Autowired
    private CustomPageItemRepo customPageItemRepo;

    @Autowired
    private MallRepository mallRepository;

    @GetMapping("CustomPageItemList")
    @Operation(summary = "列表")
    @CheckPermission(Permission.CUSTOM_PAGE_ITEM)
    public ApiResponse<CustomPageItemListResponse> customPageItemList() {
        try {
            CustomPageItemListResponse response = new CustomPageItemListResponse();

            // 查询所有正常状态的商场
            List<Mall> mallList = mallRepository.findAll();
            List<CustomPageItemListResponse.MallSimpleDto> mallDtoList = mallList.stream()
                    .filter(mall -> mall.getStatus() != null && mall.getStatus() == 1)
                    .map(mall -> {
                        CustomPageItemListResponse.MallSimpleDto dto = new CustomPageItemListResponse.MallSimpleDto();
                        dto.setId(mall.getId());
                        dto.setName(mall.getName());
                        return dto;
                    })
                    .collect(Collectors.toList());

            response.setMallList(mallDtoList);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取自定义页面项列表失败", ex);
            return ApiResponse.fail("获取自定义页面项列表失败: " + ex.getMessage());
        }
    }

    @GetMapping("CustomPageItemListView")
    @Operation(summary = "列表视图")
    @CheckPermission(Permission.CUSTOM_PAGE_ITEM)
    public ApiResponse<CustomPageItemListViewResponse> customPageItemListView(
            @ModelAttribute CustomPageItemListViewRequest request) {
        try {
            CustomPageItemListViewResponse response = new CustomPageItemListViewResponse();

            // 用途类型字典
            Map<Integer, String> usedForTypeDic = new HashMap<>();
            usedForTypeDic.put(0, "全部");
            usedForTypeDic.put(1, "首页");
            usedForTypeDic.put(2, "个人中心");
            response.setUsedForTypeDic(usedForTypeDic);

            // 查询列表
            List<CustomPageItem> list = customPageItemRepo.getList(
                    request.getId(), request.getMallID(), request.getName(),
                    request.getStatus(), request.getSf(), request.getSd(),
                    request.getPageIndex(), request.getPageSize());

            long count = customPageItemRepo.getCount(
                    request.getId(), request.getMallID(), request.getName(), request.getStatus());

            // 转换DTO
            List<CustomPageItemListViewResponse.CustomPageItemDto> dtoList = list.stream()
                    .map(this::convertToListViewDto)
                    .collect(Collectors.toList());

            response.setList(dtoList);

            // 分页信息
            CustomPageItemListViewResponse.PagerDto pager = new CustomPageItemListViewResponse.PagerDto();
            pager.setPageIndex(request.getPageIndex());
            pager.setPageSize(request.getPageSize());
            pager.setTotalCount(count);
            pager.setTotalPages((int) Math.ceil((double) count / request.getPageSize()));
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取自定义页面项列表视图失败", ex);
            return ApiResponse.fail("获取自定义页面项列表视图失败: " + ex.getMessage());
        }
    }

    @PostMapping("ChangeStatus")
    @Operation(summary = "修改状态")
    @CheckPermission(Permission.CUSTOM_PAGE_ITEM)
    public ApiResponse<Boolean> changeStatus(@RequestBody ChangeStatusRequest request) {
        try {
            if (request == null || request.getId() == null) {
                return ApiResponse.fail("参数错误");
            }

            CustomPageItem entity = customPageItemRepo.getById(request.getId());
            if (entity == null) {
                return ApiResponse.fail("数据不存在");
            }

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            customPageItemRepo.updateStatus(request.getId(), request.getStatus(), userId, userName);
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("修改状态失败", ex);
            return ApiResponse.fail("修改状态失败: " + ex.getMessage());
        }
    }

    @GetMapping("CustomPageItemEdit")
    @Operation(summary = "编辑")
    @CheckPermission(Permission.CUSTOM_PAGE_ITEM)
    public ApiResponse<CustomPageItemEditResponse> customPageItemEdit(@RequestParam(required = false) Long id) {
        try {
            CustomPageItemEditResponse response = new CustomPageItemEditResponse();

            // 如果有ID，查询详情
            if (id != null && id > 0) {
                CustomPageItem entity = customPageItemRepo.findById(id);
                if (entity != null) {
                    response.setModel(convertToEditDto(entity));
                }
            }

            // 查询所有正常状态的自定义页面项列表（倒序）
            List<CustomPageItem> list = customPageItemRepo.getListByStatus(1, "ID", Sort.Direction.DESC);
            List<CustomPageItemEditResponse.CustomPageItemDto> listDto = list.stream()
                    .map(this::convertToEditDto)
                    .collect(Collectors.toList());
            response.setList(listDto);

            // 查询所有正常状态的商场列表（正序）
            List<Mall> mallList = mallRepository.findAll();
            List<CustomPageItemEditResponse.MallSimpleDto> mallDtoList = mallList.stream()
                    .filter(mall -> mall.getStatus() != null && mall.getStatus() == 1)
                    .sorted((m1, m2) -> m1.getId().compareTo(m2.getId()))
                    .map(mall -> {
                        CustomPageItemEditResponse.MallSimpleDto dto = new CustomPageItemEditResponse.MallSimpleDto();
                        dto.setId(mall.getId());
                        dto.setName(mall.getName());
                        return dto;
                    })
                    .collect(Collectors.toList());
            response.setMallList(mallDtoList);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取自定义页面项编辑数据失败", ex);
            return ApiResponse.fail("获取自定义页面项编辑数据失败: " + ex.getMessage());
        }
    }

    @PostMapping("DoSave")
    @Operation(summary = "保存")
    @CheckPermission(Permission.CUSTOM_PAGE_ITEM)
    public ApiResponse<Boolean> doSave(@RequestBody DoSaveRequest request) {
        if (request == null) {
            return ApiResponse.fail("数据发生错误，请重试！");
        }

        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            return ApiResponse.fail("请选择商场！");
        }

        String name = request.getName();
        if (name == null || name.isEmpty()) {
            return ApiResponse.fail("请填写组件名称！");
        }

        try {
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            if (request.getId() == null || request.getId() == 0) {
                // 新增
                CustomPageItem entity = new CustomPageItem();
                entity.setMallID(mallID);
                entity.setName(name);
                entity.setUsedForType(request.getUsedForType());
                entity.setHtml(request.getHtml());
                entity.setJs(request.getJs());
                entity.setCss(request.getCss());
                entity.setStatus(1);

                customPageItemRepo.insert(entity, userId, userName);
            } else {
                // 修改
                CustomPageItem entity = customPageItemRepo.findById(request.getId());
                if (entity == null) {
                    return ApiResponse.fail("参数错误，不存在该数据！");
                }

                entity.setName(name);
                entity.setUsedForType(request.getUsedForType());
                entity.setHtml(request.getHtml());
                entity.setJs(request.getJs());
                entity.setCss(request.getCss());
                entity.setUpdator(userName);
                entity.setUpdatorID(userId);
                entity.setUpdateTime(LocalDateTime.now());

                customPageItemRepo.update(entity.getId(),entity);
            }

            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("保存失败", ex);
            return ApiResponse.fail("保存失败：" + ex.getMessage());
        }
    }

    @GetMapping("CustomPageItemAdd")
    @Operation(summary = "批量新增")
    public ApiResponse<CustomPageItemAddResponse> customPageItemAdd() {
        try {
            CustomPageItemAddResponse response = new CustomPageItemAddResponse();

            // 查询所有正常状态的自定义页面项列表（倒序）
            List<CustomPageItem> list = customPageItemRepo.getListByStatus(1, "ID", Sort.Direction.DESC);
            List<CustomPageItemAddResponse.CustomPageItemDto> listDto = list.stream()
                    .map(this::convertToAddDto)
                    .collect(Collectors.toList());
            response.setList(listDto);

            // 查询所有正常状态的商场列表（正序）
            List<Mall> mallList = mallRepository.findAll();
            List<CustomPageItemAddResponse.MallSimpleDto> mallDtoList = mallList.stream()
                    .filter(mall -> mall.getStatus() != null && mall.getStatus() == 1)
                    .sorted((m1, m2) -> m1.getId().compareTo(m2.getId()))
                    .map(mall -> {
                        CustomPageItemAddResponse.MallSimpleDto dto = new CustomPageItemAddResponse.MallSimpleDto();
                        dto.setId(mall.getId());
                        dto.setName(mall.getName());
                        return dto;
                    })
                    .collect(Collectors.toList());
            response.setMallList(mallDtoList);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取批量新增数据失败", ex);
            return ApiResponse.fail("获取批量新增数据失败: " + ex.getMessage());
        }
    }

    @PostMapping("DoSaveList")
    @Operation(summary = "批量保存")
    @CheckPermission(Permission.CUSTOM_PAGE_ITEM)
    public ApiResponse<Boolean> doSaveList(@RequestBody DoSaveListRequest request) {
        if (request == null) {
            return ApiResponse.fail("数据发生错误，请重试！");
        }

        DoSaveListRequest.CustomPageItemDto customPageItem = request.getCustomPageItem();
        if (customPageItem == null) {
            return ApiResponse.fail("数据发生错误，请重试！");
        }

        List<Long> mallIdList = request.getMallIdList();
        if (mallIdList == null || mallIdList.isEmpty()) {
            return ApiResponse.fail("请选择商场！");
        }

        if (customPageItem.getId() != null && customPageItem.getId() > 0) {
            return ApiResponse.fail("仅支持新增操作！");
        }

        try {
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();

            List<CustomPageItem> customList = new ArrayList<>();
            for (Long mallId : mallIdList) {
                CustomPageItem entity = new CustomPageItem();
                entity.setCss(customPageItem.getCss());
                entity.setJs(customPageItem.getJs());
                entity.setHtml(customPageItem.getHtml());
                entity.setName(customPageItem.getName());
                entity.setUsedForType(customPageItem.getUsedForType());
                entity.setMallID(mallId);
                entity.setStatus(1);
                entity.setCreatorID(userId);
                entity.setCreator(userName);
                entity.setUpdatorID(userId);
                entity.setUpdator(userName);
                entity.setCreateTime(now);
                entity.setUpdateTime(now);
                customList.add(entity);
            }

            customPageItemRepo.insertBatch(customList);
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("批量保存失败", ex);
            return ApiResponse.fail("批量保存失败：" + ex.getMessage());
        }
    }

    @GetMapping("ShowMallList")
    @Operation(summary = "显示商场列表")
    public ApiResponse<ShowMallListResponse> showMallList() {
        try {
            ShowMallListResponse response = new ShowMallListResponse();

            // 查询所有商场
            List<Mall> mallList = mallRepository.findAll();

            // 按集团分组
            Map<Long, List<Mall>> groupMap = mallList.stream()
                    .collect(Collectors.groupingBy(mall -> mall.getGroupID() != null ? mall.getGroupID() : 0L));

            List<ShowGroupMallModel> mallGroupList = new ArrayList<>();
            for (Map.Entry<Long, List<Mall>> entry : groupMap.entrySet()) {
                ShowGroupMallModel showGroupMallModel = new ShowGroupMallModel();
                showGroupMallModel.setGroupID(entry.getKey());

                List<GroupMallModel> mallModelList = new ArrayList<>();
                String groupName = "未分组";

                for (Mall item : entry.getValue()) {
                    GroupMallModel groupMallModel = new GroupMallModel();
                    groupMallModel.setMallID(item.getId());
                    groupMallModel.setMallName(item.getName());
                    mallModelList.add(groupMallModel);

                    if (item.getGroupID() != null && item.getGroupID() > 0 && item.getGroupName() != null) {
                        groupName = item.getGroupName();
                    }
                }

                showGroupMallModel.setGroupName(groupName);
                showGroupMallModel.setGroupMallModelList(mallModelList);
                mallGroupList.add(showGroupMallModel);
            }

            response.setMallGroupList(mallGroupList);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取商场列表失败", ex);
            return ApiResponse.fail("获取商场列表失败: " + ex.getMessage());
        }
    }

    // ============== 转换方法 ==============

    private CustomPageItemListViewResponse.CustomPageItemDto convertToListViewDto(CustomPageItem entity) {
        CustomPageItemListViewResponse.CustomPageItemDto dto = new CustomPageItemListViewResponse.CustomPageItemDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setName(entity.getName());
        dto.setStatus(entity.getStatus());
        dto.setUsedForType(entity.getUsedForType());
        dto.setSort(entity.getPageAsseID() != null ? entity.getPageAsseID().intValue() : 0);

        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        if (entity.getCreateTime() != null) {
            dto.setCreateTime(entity.getCreateTime().format(formatter));
        }
        if (entity.getUpdateTime() != null) {
            dto.setUpdateTime(entity.getUpdateTime().format(formatter));
        }

        return dto;
    }

    private CustomPageItemEditResponse.CustomPageItemDto convertToEditDto(CustomPageItem entity) {
        CustomPageItemEditResponse.CustomPageItemDto dto = new CustomPageItemEditResponse.CustomPageItemDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setName(entity.getName());
        dto.setStatus(entity.getStatus());
        dto.setUsedForType(entity.getUsedForType());
        dto.setSort(entity.getPageAsseID() != null ? entity.getPageAsseID().intValue() : 0);

        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        if (entity.getCreateTime() != null) {
            dto.setCreateTime(entity.getCreateTime().format(formatter));
        }
        if (entity.getUpdateTime() != null) {
            dto.setUpdateTime(entity.getUpdateTime().format(formatter));
        }

        return dto;
    }

    private CustomPageItemAddResponse.CustomPageItemDto convertToAddDto(CustomPageItem entity) {
        CustomPageItemAddResponse.CustomPageItemDto dto = new CustomPageItemAddResponse.CustomPageItemDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setName(entity.getName());
        dto.setStatus(entity.getStatus());
        dto.setUsedForType(entity.getUsedForType());
        dto.setSort(entity.getPageAsseID() != null ? entity.getPageAsseID().intValue() : 0);

        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        if (entity.getCreateTime() != null) {
            dto.setCreateTime(entity.getCreateTime().format(formatter));
        }
        if (entity.getUpdateTime() != null) {
            dto.setUpdateTime(entity.getUpdateTime().format(formatter));
        }

        return dto;
    }
}
