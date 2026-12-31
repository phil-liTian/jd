package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.SysfuncUsage;
import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.AppAdvertisementEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.AppAdvertisementListResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.AppAdvertisementListViewResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.AppAdvertisementSaveResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.CheckAdvertisementNameGroupResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.CheckAdvertisementNameResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.CheckStartTimeGroupResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.CheckStartTimeResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.GroupAppAdvertisementEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.GroupAppAdvertisementListResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.GroupAppAdvertisementListViewResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.advertisement.GroupAppAdvertisementSaveResponse;
import com.jd.mallcoo.mp.common.client.mall.MallClient;
import com.jd.mallcoo.mp.common.client.mall.dto.request.GetSysfunctionUrlRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.APPAdvertisementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ProjectAppRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.app.APPAdvertisement;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectApp;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.format.annotation.DateTimeFormat;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 广告控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.AdvertisementController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Advertisement/")
@Tag(name = "广告管理")
public class AdvertisementController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(AdvertisementController.class);

    @Autowired
    private APPAdvertisementRepo appAdvertisementRepo;

    @Autowired
    private ProjectAppRepo projectAppRepo;

    @Autowired
    private SysfuncBusiness sysfuncBusiness;

    @Autowired
    private MallClient mallClient;

    /**
     * APP广告列表
     *
     * @return 广告列表页面
     */
    @GetMapping("APPAdvertisementList")
    @Operation(summary = "APP广告列表")
    @CheckPermission(Permission.APP_ADVERTISEMENT_LIST)
    public ApiResponse<AppAdvertisementListResponse> appAdvertisementList() {
        AppAdvertisementListResponse response = new AppAdvertisementListResponse();
        Long mallID = getCurrentMallId();
        response.setMallID(mallID);
        return ApiResponse.success(response);
    }

    /**
     * APP广告列表视图
     *
     * @param mallid 商场ID
     * @param advertisementname 广告名称
     * @param starttime 开始时间
     * @param endtime 结束时间
     * @param status 状态
     * @param jsFunc JS回调函数
     * @param pageIndex 页码
     * @param pageSize 页大小
     * @return 广告列表数据
     */
    @GetMapping("APPAdvertisementListView")
    @Operation(summary = "APP广告列表视图")
    @CheckPermission(Permission.APP_ADVERTISEMENT_LIST)
    public ApiResponse<AppAdvertisementListViewResponse> appAdvertisementListView(
            @RequestParam(required = false) Long mallid,
            @RequestParam(required = false) String advertisementname,
            @RequestParam(required = false) LocalDateTime starttime,
            @RequestParam(required = false) LocalDateTime endtime,
            @RequestParam(required = false) Integer status,
            @RequestParam(required = false) String jsFunc,
            @RequestParam(defaultValue = "1") Integer pageIndex,
            @RequestParam(defaultValue = "10") Integer pageSize) {

        AppAdvertisementListViewResponse response = new AppAdvertisementListViewResponse();

        if (mallid == null) {
            mallid = getCurrentMallId();
        }

        try {
            List<APPAdvertisement> list = appAdvertisementRepo.getList(
                    mallid, null, advertisementname, starttime, endtime, status, pageIndex, pageSize);

            long count = appAdvertisementRepo.getCount(
                    mallid, null, advertisementname, starttime, endtime, status);

            response.setList(list.stream().map(this::convertToAdvertisementDto).collect(Collectors.toList()));

            AppAdvertisementListViewResponse.PagerDto pager = new AppAdvertisementListViewResponse.PagerDto();
            pager.setPageIndex(pageIndex);
            pager.setPageSize(pageSize);
            pager.setTotalCount(count);
            pager.setTotalPages((int) Math.ceil((double) count / pageSize));
            pager.setPagerHtml(generatePager(pageIndex, pageSize, (int) count, jsFunc));
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP广告列表失败", ex);
            return ApiResponse.fail("获取APP广告列表失败: " + ex.getMessage());
        }
    }

    /**
     * APP广告编辑
     *
     * @param id 广告ID
     * @return 广告编辑页面
     */
    @GetMapping("APPAdvertisementEdit")
    @Operation(summary = "APP广告编辑")
    public ApiResponse<AppAdvertisementEditResponse> appAdvertisementEdit(@RequestParam(required = false) Long id) {
        AppAdvertisementEditResponse response = new AppAdvertisementEditResponse();

        try {
            if (id != null && id > 0) {
                APPAdvertisement advertisement = appAdvertisementRepo.findById(id);
                if (advertisement != null) {
                    response.setAppAdvertisement(convertToEditAdvertisementDto(advertisement));
                }
            }
            response.setMallID(getCurrentMallId());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP广告编辑页面失败", ex);
            return ApiResponse.fail("获取APP广告编辑页面失败: " + ex.getMessage());
        }
    }

    /**
     * 检测广告名称是否已经存在
     *
     * @param mall_id 商场ID
     * @param advertisementName 广告名称
     * @param ID 广告ID
     * @return 检测结果
     */
    @GetMapping("CheckAdvertisementName")
    @Operation(summary = "检测广告名称是否已经存在")
    @CheckPermission(Permission.APP_ADVERTISEMENT_EDIT)
    public ApiResponse<CheckAdvertisementNameResponse> checkAdvertisementName(
            @RequestParam Long mall_id,
            @RequestParam String advertisementName,
            @RequestParam Long ID) {
        try {
            APPAdvertisement entity = appAdvertisementRepo.findByMallIDAndAdvertisementNameAndStatusAndIdNot(
                    mall_id, advertisementName, Status.Normal.getCode(), ID);
            return ApiResponse.success(entity == null ? CheckAdvertisementNameResponse.success() : CheckAdvertisementNameResponse.fail());
        } catch (Exception ex) {
            logger.error("检测广告名称失败", ex);
            return ApiResponse.fail("检测广告名称失败: " + ex.getMessage());
        }
    }

    /**
     * 检测广告时间
     *
     * @param mall_id 商场ID
     * @param startTime 开始时间
     * @param endTime 结束时间
     * @param ID 广告ID
     * @param operate 操作类型
     * @return 检测结果
     */
    @GetMapping("CheckStartTime")
    @Operation(summary = "检测广告时间")
    @CheckPermission(Permission.APP_ADVERTISEMENT_EDIT)
    public ApiResponse<CheckStartTimeResponse> checkStartTime(
            @RequestParam Long mall_id,
            @RequestParam @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime startTime,
            @RequestParam @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime endTime,
            @RequestParam Long ID,
            @RequestParam String operate) {
        try {
            boolean isValid;
            if (ID > 0) {
                APPAdvertisement entityUp = appAdvertisementRepo.findFirstByMallIDAndStatusAndIdGreaterThan(
                        mall_id, Status.Normal.getCode(), ID);
                APPAdvertisement entityDown = appAdvertisementRepo.findFirstByMallIDAndStatusAndIdLessThan(
                        mall_id, Status.Normal.getCode(), ID);

                if (entityUp != null && entityDown != null) {
                    isValid = endTime.isBefore(entityUp.getStartTime()) && startTime.isAfter(entityDown.getEndTime());
                } else if (entityUp != null && entityDown == null) {
                    isValid = endTime.isBefore(entityUp.getStartTime());
                } else if (entityUp == null && entityDown != null) {
                    isValid = startTime.isAfter(entityDown.getEndTime());
                } else {
                    isValid = true;
                }
            } else {
                APPAdvertisement entity = appAdvertisementRepo.findFirstByMallIDAndStatusAndIdNot(
                        mall_id, Status.Normal.getCode(), ID);
                if (entity != null) {
                    isValid = startTime.isAfter(entity.getEndTime());
                } else {
                    isValid = true;
                }
            }
            return ApiResponse.success(isValid ? CheckStartTimeResponse.success() : CheckStartTimeResponse.fail());
        } catch (Exception ex) {
            logger.error("检测广告时间失败", ex);
            return ApiResponse.fail("检测广告时间失败: " + ex.getMessage());
        }
    }

    /**
     * 广告-新增/编辑
     *
     * @param formData 表单数据
     * @param resListData 资源列表数据
     * @return 操作结果
     */
    @PostMapping("DoSaveAdvertisement")
    @Operation(summary = "保存广告")
    @CheckPermission(Permission.APP_ADVERTISEMENT_EDIT)
    public ApiResponse<AppAdvertisementSaveResponse> doSaveAdvertisement(
            @RequestParam String formData,
            @RequestParam(required = false) String resListData) {

        try {
            if (formData == null || formData.isEmpty()) {
                return ApiResponse.success(AppAdvertisementSaveResponse.fail("表单数据不能为空"));
            }

            APPAdvertisement model = JsonUtil.string2Obj(formData, APPAdvertisement.class);

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            if (model.getId() > 0) {
                APPAdvertisement advertisement = appAdvertisementRepo.findById(model.getId());
                if(advertisement == null)
                    return ApiResponse.fail("广告不存在");
                advertisement.setAdvertisementName(model.getAdvertisementName());
                advertisement.setAdvertisementPhoto(model.getAdvertisementPhoto());
                advertisement.setAdvertisementType(model.getAdvertisementType());
                advertisement.setAnimationEffects(model.getAnimationEffects());
                advertisement.setBgColor(model.getBgColor());
                advertisement.setStartTime(model.getStartTime());
                advertisement.setEndTime(model.getEndTime());
                advertisement.setUpdateTime(LocalDateTime.now());
                advertisement.setUpdator(userName);
                advertisement.setUpdatorID(userId);

                if (resListData != null && !resListData.isEmpty()) {
                    SysfunctionRes resList = JsonUtil.string2Obj(resListData, SysfunctionRes.class);
                    resList.setUsage(SysfuncUsage.APP_ADVERTISEMENT.getCode());

                    if (resList.getCmsType() == 0) {
                        sysfuncBusiness.delSysfunctionRes(advertisement.getSysfunctionResID(), userId, userName);
                        advertisement.setSysfunctionResID(0L);
                        advertisement.setUrl("");
                    } else {
                        sysfuncBusiness.updateSysfunctionRes(resList, userId, userName);
                        advertisement.setSysfunctionResID(resList.getId());

                        GetSysfunctionUrlRequest urlRequest = new GetSysfunctionUrlRequest();
                        urlRequest.setMallID(model.getMallID());
                        urlRequest.setSysfunctionResID(resList.getId());

                        ResultVO<SysfunctionModel> urlResult = mallClient.getSysfunctionUrl(urlRequest);
                        if (urlResult != null && urlResult.code == 0 && urlResult.data != null) {
                            String url = resList.getCmsType() == CmsType.Sysfunc.getCode() ?
                                    "https:" + urlResult.data.getUrl() : urlResult.data.getUrl();
                            advertisement.setUrl(url);
                        } else {
                            advertisement.setUrl("");
                        }
                    }
                }

                appAdvertisementRepo.save(advertisement);
            } else {
                model.setCreateTime(LocalDateTime.now());
                model.setUpdateTime(LocalDateTime.now());
                model.setCreatorID(userId);
                model.setCreator(userName);
                model.setUpdatorID(userId);
                model.setUpdator(userName);
                model.setStatus(Status.Normal.getCode());

                if (resListData != null && !resListData.isEmpty()) {
                    SysfunctionRes resList = JsonUtil.string2Obj(resListData, SysfunctionRes.class);
                    resList.setUsage(SysfuncUsage.APP_ADVERTISEMENT.getCode());

                    if (resList.getCmsType() == 0) {
                        model.setSysfunctionResID(0L);
                        model.setUrl("");
                    } else {
                        sysfuncBusiness.updateSysfunctionRes(resList, userId, userName);
                        model.setSysfunctionResID(resList.getId());

                        GetSysfunctionUrlRequest urlRequest = new GetSysfunctionUrlRequest();
                        urlRequest.setMallID(model.getMallID());
                        urlRequest.setSysfunctionResID(resList.getId());

                        ResultVO<SysfunctionModel> urlResult = mallClient.getSysfunctionUrl(urlRequest);
                        if (urlResult != null && urlResult.code == 0 && urlResult.data != null) {
                            String url = resList.getCmsType() == CmsType.Sysfunc.getCode() ?
                                    "https:" + urlResult.data.getUrl() : urlResult.data.getUrl();
                            model.setUrl(url);
                        } else {
                            model.setUrl("");
                        }
                    }
                }

                appAdvertisementRepo.save(model);
            }

            return ApiResponse.success(AppAdvertisementSaveResponse.success());
        } catch (Exception ex) {
            logger.error("保存广告失败", ex);
            return ApiResponse.success(AppAdvertisementSaveResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 修改广告状态为删除
     *
     * @param ID 广告ID
     * @return 操作结果
     */
    @PostMapping("ChangeDeleteStatus")
    @Operation(summary = "删除广告")
    @CheckPermission(Permission.APP_ADVERTISEMENT_EDIT)
    public ApiResponse<Boolean> changeDeleteStatus(@RequestParam Integer ID) {
        try {
            APPAdvertisement obj = appAdvertisementRepo.findById(Long.valueOf(ID));

            if (obj != null) {
                Long userId = getCurrentUserId();
                String userName = getCurrentUserName();

                obj.setStatus(Status.Deleted.getCode());
                obj.setUpdateTime(LocalDateTime.now());
                obj.setUpdatorID(userId);
                obj.setUpdator(userName);

                appAdvertisementRepo.save(obj);
                return ApiResponse.success(true);
            }
            return ApiResponse.success(false);
        } catch (Exception ex) {
            logger.error("删除广告失败", ex);
            return ApiResponse.fail("删除广告失败: " + ex.getMessage());
        }
    }

    /**
     * 启用广告
     *
     * @param ID 广告ID
     * @return 操作结果
     */
    @PostMapping("ChangeEnabledStatus")
    @Operation(summary = "启用广告")
    @CheckPermission(Permission.APP_ADVERTISEMENT_EDIT)
    public ApiResponse<Boolean> changeEnabledStatus(@RequestParam Integer ID) {
        try {
            APPAdvertisement obj = appAdvertisementRepo.findById(Long.valueOf(ID));

            if (obj != null) {
                Long userId = getCurrentUserId();
                String userName = getCurrentUserName();

                obj.setStatus(Status.Normal.getCode());
                obj.setUpdateTime(LocalDateTime.now());
                obj.setUpdatorID(userId);
                obj.setUpdator(userName);

                appAdvertisementRepo.save(obj);
                return ApiResponse.success(true);
            }
            return ApiResponse.success(false);
        } catch (Exception ex) {
            logger.error("启用广告失败", ex);
            return ApiResponse.fail("启用广告失败: " + ex.getMessage());
        }
    }

    /**
     * 禁用广告
     *
     * @param ID 广告ID
     * @return 操作结果
     */
    @PostMapping("ChangeDisabledStatus")
    @Operation(summary = "禁用广告")
    @CheckPermission(Permission.APP_ADVERTISEMENT_EDIT)
    public ApiResponse<Boolean> changeDisabledStatus(@RequestParam Integer ID) {
        try {
            APPAdvertisement obj = appAdvertisementRepo.findById(Long.valueOf(ID));

            if (obj != null) {
                Long userId = getCurrentUserId();
                String userName = getCurrentUserName();

                obj.setStatus(Status.Freezed.getCode());
                obj.setUpdateTime(LocalDateTime.now());
                obj.setUpdatorID(userId);
                obj.setUpdator(userName);

                appAdvertisementRepo.save(obj);
                return ApiResponse.success(true);
            }
            return ApiResponse.success(false);
        } catch (Exception ex) {
            logger.error("禁用广告失败", ex);
            return ApiResponse.fail("禁用广告失败: " + ex.getMessage());
        }
    }

    // ==================== 集团商场APP广告 ====================

    /**
     * 集团APP广告列表
     *
     * @return 广告列表页面
     */
    @GetMapping("GroupAPPAdvertisementList")
    @Operation(summary = "集团APP广告列表")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_LIST)
    public ApiResponse<GroupAppAdvertisementListResponse> groupAppAdvertisementList() {
        GroupAppAdvertisementListResponse response = new GroupAppAdvertisementListResponse();
        response.setHasPermission(true);
        return ApiResponse.success(response);
    }

    /**
     * 集团APP广告列表视图
     *
     * @param advertisementname 广告名称
     * @param starttime 开始时间
     * @param endtime 结束时间
     * @param status 状态
     * @param jsFunc 回调方法
     * @param pageIndex 页码
     * @param pageSize 页大小
     * @return 广告列表数据
     */
    @GetMapping("GroupAPPAdvertisementListView")
    @Operation(summary = "集团APP广告列表视图")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_LIST)
    public ApiResponse<GroupAppAdvertisementListViewResponse> groupAppAdvertisementListView(
            @RequestParam(required = false) String advertisementname,
            @RequestParam(required = false) LocalDateTime starttime,
            @RequestParam(required = false) LocalDateTime endtime,
            @RequestParam(required = false) Integer status,
            @RequestParam(required = false, defaultValue = "") String jsFunc,
            @RequestParam(required = false, defaultValue = "1") Integer pageIndex,
            @RequestParam(required = false, defaultValue = "10") Integer pageSize) {

        GroupAppAdvertisementListViewResponse response = new GroupAppAdvertisementListViewResponse();

        try {
            List<Long> projectappidlist = null;

            if (!isInnerUser() && !isSuperAdmin()) {
                List<Long> mallIDList = getCurrentUserMallIDList();
                if (mallIDList != null && !mallIDList.isEmpty()) {
                    List<ProjectApp> palist = projectAppRepo.getList(mallIDList);
                    response.setProjectAppList(palist.stream().map(this::convertToProjectAppDto).collect(Collectors.toList()));
                    if (palist != null && !palist.isEmpty()) {
                        projectappidlist = palist.stream().map(ProjectApp::getId).collect(Collectors.toList());
                    }
                } else {
                    return ApiResponse.success(response);
                }
            } else {
                List<ProjectApp> palist = projectAppRepo.findByStatus(Status.Normal.getCode());
                response.setProjectAppList(palist.stream().map(this::convertToProjectAppDto).collect(Collectors.toList()));
            }

            List<APPAdvertisement> list = appAdvertisementRepo.getList(
                    null, projectappidlist, advertisementname, starttime, endtime, status, pageIndex, pageSize);

            long count = appAdvertisementRepo.getCount(
                    null, projectappidlist, advertisementname, starttime, endtime, status);

            response.setList(list.stream().map(this::convertToGroupAdvertisementDto).collect(Collectors.toList()));

            GroupAppAdvertisementListViewResponse.PagerDto pager = new GroupAppAdvertisementListViewResponse.PagerDto();
            pager.setPageIndex(pageIndex);
            pager.setPageSize(pageSize);
            pager.setTotalCount(count);
            pager.setTotalPages((int) Math.ceil((double) count / pageSize));
            pager.setPagerHtml(generatePager(pageIndex, pageSize, (int) count, jsFunc));
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团APP广告列表失败", ex);
            return ApiResponse.fail("获取集团APP广告列表失败: " + ex.getMessage());
        }
    }

    /**
     * 集团APP广告编辑
     *
     * @param id 广告ID
     * @return 广告编辑页面
     */
    @GetMapping("GroupAPPAdvertisementEdit")
    @Operation(summary = "集团APP广告编辑")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<GroupAppAdvertisementEditResponse> groupAppAdvertisementEdit(@RequestParam(required = false) Long id) {
        GroupAppAdvertisementEditResponse response = new GroupAppAdvertisementEditResponse();

        try {
            if (id != null && id > 0) {
                APPAdvertisement advertisement = appAdvertisementRepo.findById(id);
                if (advertisement != null) {
                    response.setAppAdvertisement(convertToGroupEditAdvertisementDto(advertisement));
                }
            }

            if (!isInnerUser() && !isSuperAdmin()) {
                List<Long> mallIDList = getCurrentUserMallIDList();
                if (mallIDList != null && !mallIDList.isEmpty()) {
                    List<ProjectApp> palist = projectAppRepo.getList(mallIDList);
                    response.setProjectAppList(palist.stream().map(this::convertToGroupProjectAppDto).collect(Collectors.toList()));
                }
            } else {
                List<ProjectApp> palist = projectAppRepo.findByStatus(Status.Normal.getCode());
                response.setProjectAppList(palist.stream().map(this::convertToGroupProjectAppDto).collect(Collectors.toList()));
            }

            response.setMallID(getCurrentMallId());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团APP广告编辑页面失败", ex);
            return ApiResponse.fail("获取集团APP广告编辑页面失败: " + ex.getMessage());
        }
    }

    /**
     * 检测集团广告名称是否已经存在
     *
     * @param advertisementName 广告名称
     * @param ID 广告ID
     * @return 检测结果
     */
    @GetMapping("CheckAdvertisementName_Group")
    @Operation(summary = "检测集团广告名称是否已存在")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<CheckAdvertisementNameGroupResponse> checkAdvertisementNameGroup(
            @RequestParam String advertisementName,
            @RequestParam Long ID) {
        try {
            APPAdvertisement entity = appAdvertisementRepo.findByProjectAppIDGreaterThanAndAdvertisementNameAndStatusAndIdNot(
                    0L, advertisementName, Status.Normal.getCode(), ID);
            return ApiResponse.success(entity == null ? CheckAdvertisementNameGroupResponse.success() : CheckAdvertisementNameGroupResponse.fail());
        } catch (Exception ex) {
            logger.error("检测集团广告名称失败", ex);
            return ApiResponse.fail("检测集团广告名称失败: " + ex.getMessage());
        }
    }

    /**
     * 检测集团广告时间
     *
     * @param startTime 开始时间
     * @param endTime 结束时间
     * @param ID 广告ID
     * @param operate 操作类型
     * @return 检测结果
     */
    @GetMapping("CheckStartTime_Group")
    @Operation(summary = "检测集团广告时间")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<CheckStartTimeGroupResponse> checkStartTimeGroup(
            @RequestParam @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime startTime,
            @RequestParam @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime endTime,
            @RequestParam Long ID,
            @RequestParam String operate) {
        try {
            boolean isValid;
            if (ID > 0) {
                APPAdvertisement entityUp = appAdvertisementRepo.findFirstByProjectAppIDGreaterThanAndStatusAndIdGreaterThan(
                        0L, Status.Normal.getCode(), ID);
                APPAdvertisement entityDown = appAdvertisementRepo.findFirstByProjectAppIDGreaterThanAndStatusAndIdLessThan(
                        0L, Status.Normal.getCode(), ID);

                if (entityUp != null && entityDown != null) {
                    isValid = endTime.isBefore(entityUp.getStartTime()) && startTime.isAfter(entityDown.getEndTime());
                } else if (entityUp != null && entityDown == null) {
                    isValid = endTime.isBefore(entityUp.getStartTime());
                } else if (entityUp == null && entityDown != null) {
                    isValid = startTime.isAfter(entityDown.getEndTime());
                } else {
                    isValid = true;
                }
            } else {
                APPAdvertisement entity = appAdvertisementRepo.findFirstByProjectAppIDGreaterThanAndStatusAndIdNot(
                        0L, Status.Normal.getCode(), ID);
                if (entity != null) {
                    isValid = startTime.isAfter(entity.getEndTime());
                } else {
                    isValid = true;
                }
            }
            return ApiResponse.success(isValid ? CheckStartTimeGroupResponse.success() : CheckStartTimeGroupResponse.fail());
        } catch (Exception ex) {
            logger.error("检测集团广告时间失败", ex);
            return ApiResponse.fail("检测集团广告时间失败: " + ex.getMessage());
        }
    }

    /**
     * 集团广告-新增/编辑
     *
     * @param formData 表单数据
     * @return 操作结果
     */
    @PostMapping("DoSaveAdvertisement_Group")
    @Operation(summary = "保存集团广告")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<GroupAppAdvertisementSaveResponse> doSaveAdvertisementGroup(@RequestParam String formData) {
        try {
            if (formData == null || formData.isEmpty()) {
                return ApiResponse.success(GroupAppAdvertisementSaveResponse.fail("表单数据不能为空"));
            }

            APPAdvertisement model = JsonUtil.string2Obj(formData, APPAdvertisement.class);

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            if (model.getId() > 0) {
                APPAdvertisement advertisement = appAdvertisementRepo.findById(model.getId());
                if (advertisement == null) {
                    return ApiResponse.fail("广告不存在");
                }
                advertisement.setAdvertisementName(model.getAdvertisementName());
                advertisement.setAdvertisementPhoto(model.getAdvertisementPhoto());
                advertisement.setAdvertisementType(model.getAdvertisementType());
                advertisement.setAnimationEffects(model.getAnimationEffects());
                advertisement.setBgColor(model.getBgColor());
                advertisement.setStartTime(model.getStartTime());
                advertisement.setEndTime(model.getEndTime());
                advertisement.setUpdateTime(LocalDateTime.now());
                advertisement.setUpdator(userName);
                advertisement.setUpdatorID(userId);
                advertisement.setUrl(model.getUrl());
                advertisement.setProjectAppID(model.getProjectAppID());

                appAdvertisementRepo.save(advertisement);
            } else {
                model.setCreateTime(LocalDateTime.now());
                model.setUpdateTime(LocalDateTime.now());
                model.setCreatorID(userId);
                model.setCreator(userName);
                model.setUpdatorID(userId);
                model.setUpdator(userName);
                model.setStatus(Status.Normal.getCode());

                appAdvertisementRepo.save(model);
            }

            return ApiResponse.success(GroupAppAdvertisementSaveResponse.success());
        } catch (Exception ex) {
            logger.error("保存集团广告失败", ex);
            return ApiResponse.success(GroupAppAdvertisementSaveResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 删除集团广告
     *
     * @param ID 广告ID
     * @return 操作结果
     */
    @PostMapping("ChangeDeleteStatus_Group")
    @Operation(summary = "删除集团广告")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<Boolean> changeDeleteStatusGroup(@RequestParam Integer ID) {
        try {
            APPAdvertisement obj = appAdvertisementRepo.findById(Long.valueOf(ID));

            if (obj != null) {
                Long userId = getCurrentUserId();
                String userName = getCurrentUserName();

                obj.setStatus(Status.Deleted.getCode());
                obj.setUpdateTime(LocalDateTime.now());
                obj.setUpdatorID(userId);
                obj.setUpdator(userName);

                appAdvertisementRepo.save(obj);
                return ApiResponse.success(true);
            }
            return ApiResponse.success(false);
        } catch (Exception ex) {
            logger.error("删除集团广告失败", ex);
            return ApiResponse.fail("删除集团广告失败: " + ex.getMessage());
        }
    }

    /**
     * 启用集团广告
     *
     * @param ID 广告ID
     * @return 操作结果
     */
    @PostMapping("ChangeEnabledStatus_Group")
    @Operation(summary = "启用集团广告")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<Boolean> changeEnabledStatusGroup(@RequestParam Integer ID) {
        try {
            APPAdvertisement obj = appAdvertisementRepo.findById(Long.valueOf(ID));

            if (obj != null) {
                Long userId = getCurrentUserId();
                String userName = getCurrentUserName();

                obj.setStatus(Status.Normal.getCode());
                obj.setUpdateTime(LocalDateTime.now());
                obj.setUpdatorID(userId);
                obj.setUpdator(userName);

                appAdvertisementRepo.save(obj);
                return ApiResponse.success(true);
            }
            return ApiResponse.success(false);
        } catch (Exception ex) {
            logger.error("启用集团广告失败", ex);
            return ApiResponse.fail("启用集团广告失败: " + ex.getMessage());
        }
    }

    /**
     * 禁用集团广告
     *
     * @param ID 广告ID
     * @return 操作结果
     */
    @PostMapping("ChangeDisabledStatus_Group")
    @Operation(summary = "禁用集团广告")
    @CheckPermission(Permission.GROUP_APP_ADVERTISEMENT_EDIT)
    public ApiResponse<Boolean> changeDisabledStatusGroup(@RequestParam Integer ID) {
        try {
            APPAdvertisement obj = appAdvertisementRepo.findById(Long.valueOf(ID));

            if (obj != null) {
                Long userId = getCurrentUserId();
                String userName = getCurrentUserName();

                obj.setStatus(Status.Freezed.getCode());
                obj.setUpdateTime(LocalDateTime.now());
                obj.setUpdatorID(userId);
                obj.setUpdator(userName);

                appAdvertisementRepo.save(obj);
                return ApiResponse.success(true);
            }
            return ApiResponse.success(false);
        } catch (Exception ex) {
            logger.error("禁用集团广告失败", ex);
            return ApiResponse.fail("禁用集团广告失败: " + ex.getMessage());
        }
    }

    // ==================== 辅助方法 ====================

    private AppAdvertisementListViewResponse.AppAdvertisementDto convertToAdvertisementDto(APPAdvertisement entity) {
        AppAdvertisementListViewResponse.AppAdvertisementDto dto = new AppAdvertisementListViewResponse.AppAdvertisementDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setProjectAppID(entity.getProjectAppID());
        dto.setAdvertisementName(entity.getAdvertisementName());
        dto.setAdvertisementType(entity.getAdvertisementType());
        dto.setStartTime(entity.getStartTime());
        dto.setEndTime(entity.getEndTime());
        dto.setAnimationEffects(entity.getAnimationEffects());
        dto.setUrl(entity.getUrl());
        dto.setAdvertisementPhoto(entity.getAdvertisementPhoto());
        dto.setBgColor(entity.getBgColor());
        dto.setStatus(entity.getStatus());
        dto.setCreateTime(entity.getCreateTime());
        dto.setCreator(entity.getCreator());
        dto.setUpdateTime(entity.getUpdateTime());
        dto.setUpdator(entity.getUpdator());
        return dto;
    }

    private AppAdvertisementEditResponse.AppAdvertisementDto convertToEditAdvertisementDto(APPAdvertisement entity) {
        AppAdvertisementEditResponse.AppAdvertisementDto dto = new AppAdvertisementEditResponse.AppAdvertisementDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setProjectAppID(entity.getProjectAppID());
        dto.setAdvertisementName(entity.getAdvertisementName());
        dto.setAdvertisementType(entity.getAdvertisementType());
        dto.setStartTime(entity.getStartTime());
        dto.setEndTime(entity.getEndTime());
        dto.setAnimationEffects(entity.getAnimationEffects());
        dto.setSysfunctionResID(entity.getSysfunctionResID());
        dto.setUrl(entity.getUrl());
        dto.setAdvertisementPhoto(entity.getAdvertisementPhoto());
        dto.setBgColor(entity.getBgColor());
        dto.setStatus(entity.getStatus());
        dto.setCreateTime(entity.getCreateTime());
        dto.setCreatorID(entity.getCreatorID());
        dto.setCreator(entity.getCreator());
        dto.setUpdateTime(entity.getUpdateTime());
        dto.setUpdatorID(entity.getUpdatorID());
        dto.setUpdator(entity.getUpdator());
        return dto;
    }

    private GroupAppAdvertisementListViewResponse.AppAdvertisementDto convertToGroupAdvertisementDto(APPAdvertisement entity) {
        GroupAppAdvertisementListViewResponse.AppAdvertisementDto dto = new GroupAppAdvertisementListViewResponse.AppAdvertisementDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setProjectAppID(entity.getProjectAppID());
        dto.setAdvertisementName(entity.getAdvertisementName());
        dto.setAdvertisementType(entity.getAdvertisementType());
        dto.setStartTime(entity.getStartTime());
        dto.setEndTime(entity.getEndTime());
        dto.setAnimationEffects(entity.getAnimationEffects());
        dto.setUrl(entity.getUrl());
        dto.setAdvertisementPhoto(entity.getAdvertisementPhoto());
        dto.setBgColor(entity.getBgColor());
        dto.setStatus(entity.getStatus());
        dto.setCreateTime(entity.getCreateTime());
        dto.setCreator(entity.getCreator());
        dto.setUpdateTime(entity.getUpdateTime());
        dto.setUpdator(entity.getUpdator());
        return dto;
    }

    private GroupAppAdvertisementListViewResponse.ProjectAppDto convertToProjectAppDto(ProjectApp entity) {
        GroupAppAdvertisementListViewResponse.ProjectAppDto dto = new GroupAppAdvertisementListViewResponse.ProjectAppDto();
        dto.setId(entity.getId());
        dto.setName(entity.getName());
        dto.setProjectConfigID(entity.getProjectConfigID());
        return dto;
    }

    private GroupAppAdvertisementEditResponse.AppAdvertisementDto convertToGroupEditAdvertisementDto(APPAdvertisement entity) {
        GroupAppAdvertisementEditResponse.AppAdvertisementDto dto = new GroupAppAdvertisementEditResponse.AppAdvertisementDto();
        dto.setId(entity.getId());
        dto.setMallID(entity.getMallID());
        dto.setProjectAppID(entity.getProjectAppID());
        dto.setAdvertisementName(entity.getAdvertisementName());
        dto.setAdvertisementType(entity.getAdvertisementType());
        dto.setStartTime(entity.getStartTime());
        dto.setEndTime(entity.getEndTime());
        dto.setAnimationEffects(entity.getAnimationEffects());
        dto.setSysfunctionResID(entity.getSysfunctionResID());
        dto.setUrl(entity.getUrl());
        dto.setAdvertisementPhoto(entity.getAdvertisementPhoto());
        dto.setBgColor(entity.getBgColor());
        dto.setStatus(entity.getStatus());
        dto.setCreateTime(entity.getCreateTime());
        dto.setCreatorID(entity.getCreatorID());
        dto.setCreator(entity.getCreator());
        dto.setUpdateTime(entity.getUpdateTime());
        dto.setUpdatorID(entity.getUpdatorID());
        dto.setUpdator(entity.getUpdator());
        return dto;
    }

    private GroupAppAdvertisementEditResponse.ProjectAppDto convertToGroupProjectAppDto(ProjectApp entity) {
        GroupAppAdvertisementEditResponse.ProjectAppDto dto = new GroupAppAdvertisementEditResponse.ProjectAppDto();
        dto.setId(entity.getId());
        dto.setName(entity.getName());
        dto.setProjectConfigID(entity.getProjectConfigID());
        return dto;
    }

    private String generatePager(int pageIndex, int pageSize, int count, String jsFunc) {
         int totalPages = (int) Math.ceil((double) count / pageSize);
        return String.format("Page %d of %d (Total: %d)", pageIndex, totalPages, count);
    }
}
