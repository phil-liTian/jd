package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.RemoveWeixinShareAppCacheRequest;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.weixinshare.WeixinShareAppChangeStatusRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.weixinshare.WeixinShareAppDoEditRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.weixinshare.WeixinShareAppListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.weixinshare.WeixinShareAppDoEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.weixinshare.WeixinShareAppEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.weixinshare.WeixinShareAppListResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.weixinshare.WeixinShareAppListViewResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.WeixinShareAppBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ProjectConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinShareAppRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinShareApp;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 微信分享应用控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.WeixinShareAppController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("WeixinShareApp/")
@Tag(name = "微信分享应用管理")
public class WeixinShareAppController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(WeixinShareAppController.class);
    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private WeixinShareAppRepo weixinShareAppRepo;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ProjectConfigRepo projectConfigRepo;

    @Autowired
    private WeixinShareAppBusiness weixinShareAppBusiness;

    @Autowired
    private OPServiceClient opServiceClient;

    /**
     * 微信分享应用列表
     *
     * @return 列表页面数据
     */
    @GetMapping("WeixinShareAppList")
    @Operation(summary = "微信分享应用列表")
    @CheckPermission(Permission.WEIXIN_SHARE_APP)
    public ApiResponse<WeixinShareAppListResponse> weixinShareAppList() {
        WeixinShareAppListResponse response = new WeixinShareAppListResponse();

        try {
            // 获取正常状态的商场列表
            List<Mall> mallList = mallRepository.getList(
                org.springframework.data.mongodb.core.query.Criteria.where("Status").is(Status.Normal.getCode())
            );

            List<WeixinShareAppListResponse.MallSimpleDto> mallDtoList = mallList.stream()
                .map(mall -> {
                    WeixinShareAppListResponse.MallSimpleDto dto = new WeixinShareAppListResponse.MallSimpleDto();
                    dto.setId(mall.getId());
                    dto.setName(mall.getName());
                    return dto;
                })
                .collect(Collectors.toList());

            response.setMallList(mallDtoList);
        } catch (Exception ex) {
            logger.error("获取商场列表失败", ex);
            response.setMallList(new ArrayList<>());
        }

        return ApiResponse.success(response);
    }

    /**
     * 列表视图
     *
     * @param request 请求参数
     * @return 列表数据
     */
    @GetMapping("ListView")
    @Operation(summary = "列表视图")
    @CheckPermission(Permission.WEIXIN_SHARE_APP)
    public ApiResponse<WeixinShareAppListViewResponse> listView(
            @ModelAttribute WeixinShareAppListViewRequest request) {
        WeixinShareAppListViewResponse response = new WeixinShareAppListViewResponse();

        try {
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 10;
            String sf = request.getSf() != null ? request.getSf() : "ID";
            String sd = request.getSd() != null ? request.getSd() : "desc";

            // 查询总数
            long count = weixinShareAppRepo.getCount(request.getMallID(), request.getAppMallID());

            // 查询列表数据
            List<WeixinShareApp> list = weixinShareAppRepo.getList(
                request.getMallID(),
                request.getAppMallID(),
                sf,
                sd,
                pageIndex,
                pageSize
            );

            // 获取商场列表
            List<Mall> mallList = mallRepository.getList(
                org.springframework.data.mongodb.core.query.Criteria.where("Status").is(Status.Normal.getCode())
            );

            // 构建商场字典
            Map<Long, String> mallDict = mallList.stream()
                .collect(Collectors.toMap(Mall::getId, Mall::getName, (v1, v2) -> v1));

            // 构建项目字典
            Map<Long, String> prjDict = getProjectDict(mallList);

            // 转换DTO
            List<WeixinShareAppListViewResponse.WeixinShareAppDto> dtoList = list.stream()
                .map(item -> {
                    WeixinShareAppListViewResponse.WeixinShareAppDto dto = new WeixinShareAppListViewResponse.WeixinShareAppDto();
                    dto.setId(item.getId());
                    dto.setMallID(item.getMallID());
                    dto.setAppMallID(item.getAppMallID());
                    dto.setName(mallDict.getOrDefault(item.getAppMallID(), ""));
                    dto.setStatus(item.getStatus());
                    if (item.getCreateTime() != null) {
                        dto.setCreateTime(item.getCreateTime().format(DATE_TIME_FORMATTER));
                    }
                    if (item.getUpdateTime() != null) {
                        dto.setUpdateTime(item.getUpdateTime().format(DATE_TIME_FORMATTER));
                    }
                    return dto;
                })
                .collect(Collectors.toList());

            // 构建分页信息
            WeixinShareAppListViewResponse.PagerDto pager = new WeixinShareAppListViewResponse.PagerDto();
            pager.setPageIndex(pageIndex);
            pager.setPageSize(pageSize);
            pager.setTotalCount(count);
            pager.setTotalPages((int) Math.ceil((double) count / pageSize));

            response.setList(dtoList);
            response.setMallDict(mallDict);
            response.setPrjDict(prjDict);
            response.setPager(pager);

        } catch (Exception ex) {
            logger.error("查询列表数据失败", ex);
            response.setList(new ArrayList<>());
            response.setMallDict(new HashMap<>());
            response.setPrjDict(new HashMap<>());
            response.setPager(new WeixinShareAppListViewResponse.PagerDto());
        }

        return ApiResponse.success(response);
    }

    /**
     * 编辑微信分享应用
     *
     * @param id ID
     * @return 编辑页面数据
     */
    @GetMapping("WeixinShareAppEdit")
    @Operation(summary = "编辑微信分享应用")
    @CheckPermission(Permission.WEIXIN_SHARE_APP)
    public ApiResponse<WeixinShareAppEditResponse> weixinShareAppEdit(@RequestParam(required = false) Long id) {
        WeixinShareAppEditResponse response = new WeixinShareAppEditResponse();

        try {
            WeixinShareAppEditResponse.WeixinShareAppDto modelDto = new WeixinShareAppEditResponse.WeixinShareAppDto();

            if (id != null && id > 0) {
                // 获取模型数据
                WeixinShareApp model = weixinShareAppRepo.findById(id);
                if (model != null) {
                    modelDto.setId(model.getId());
                    modelDto.setMallID(model.getMallID());
                    modelDto.setAppMallID(model.getAppMallID());
                    modelDto.setStatus(model.getStatus());
                    if (model.getCreateTime() != null) {
                        modelDto.setCreateTime(model.getCreateTime().format(DATE_TIME_FORMATTER));
                    }
                    if (model.getUpdateTime() != null) {
                        modelDto.setUpdateTime(model.getUpdateTime().format(DATE_TIME_FORMATTER));
                    }
                }
            }

            response.setModel(modelDto);

            // 获取商场列表
            List<Mall> mallList = mallRepository.getList(
                org.springframework.data.mongodb.core.query.Criteria.where("Status").is(Status.Normal.getCode())
            );

            List<WeixinShareAppEditResponse.MallSimpleDto> mallDtoList = mallList.stream()
                .map(mall -> {
                    WeixinShareAppEditResponse.MallSimpleDto dto = new WeixinShareAppEditResponse.MallSimpleDto();
                    dto.setId(mall.getId());
                    dto.setName(mall.getName());
                    return dto;
                })
                .collect(Collectors.toList());

            response.setMallList(mallDtoList);

            // 获取商场名称
            String mallName = "";
            if (modelDto.getMallID() != null && modelDto.getMallID() > 0) {
                Mall mall = mallList.stream()
                    .filter(m -> m.getId().equals(modelDto.getMallID()))
                    .findFirst()
                    .orElse(null);
                if (mall != null) {
                    mallName = mall.getName();
                }
            }
            response.setMallName(mallName);

            // 获取项目配置列表
            List<ProjectConfig> prjConfigList = projectConfigRepo.getList();
            List<WeixinShareAppEditResponse.PrjConfigDto> prjConfigDtoList = prjConfigList.stream()
                .filter(pc -> pc.getStatus() != null && pc.getStatus() != Status.Deleted.getCode())
                .map(pc -> {
                    WeixinShareAppEditResponse.PrjConfigDto dto = new WeixinShareAppEditResponse.PrjConfigDto();
                    dto.setId(pc.getId());
                    dto.setName(pc.getName());
                    return dto;
                })
                .collect(Collectors.toList());

            response.setPrjConfigList(prjConfigDtoList);

            // 获取当前模型对应的项目配置
            ProjectConfig prjConfig;
            if (modelDto.getMallID() != null && modelDto.getMallID() > 0) {
                Long mallID = modelDto.getMallID();
                prjConfig = prjConfigList.stream()
                    .filter(pc -> pc.getIdList() != null && pc.getIdList().contains(mallID))
                    .findFirst()
                    .orElse(null);
            } else {
                prjConfig = null;
            }

            // 设置首选商场列表
            List<WeixinShareAppEditResponse.FirstMallDto> firstMallList = new ArrayList<>();
            if (prjConfig != null && prjConfig.getIdList() != null) {
                firstMallList = mallList.stream()
                    .filter(m -> prjConfig.getIdList().contains(m.getId()))
                    .map(m -> {
                        WeixinShareAppEditResponse.FirstMallDto dto = new WeixinShareAppEditResponse.FirstMallDto();
                        dto.setId(m.getId());
                        dto.setName(m.getName());
                        return dto;
                    })
                    .collect(Collectors.toList());
            }
            response.setFirstMallList(firstMallList);

            // 设置项目配置ID
            int prjConfigID = prjConfig != null ? prjConfig.getId().intValue() : 0;
            response.setPrjConfigID(prjConfigID);

        } catch (Exception ex) {
            logger.error("获取编辑数据失败", ex);
            response.setModel(new WeixinShareAppEditResponse.WeixinShareAppDto());
            response.setMallList(new ArrayList<>());
            response.setMallName("");
            response.setPrjConfigList(new ArrayList<>());
            response.setFirstMallList(new ArrayList<>());
            response.setPrjConfigID(0);
        }

        return ApiResponse.success(response);
    }

    /**
     * 保存编辑
     *
     * @param request 请求参数
     * @return 保存结果
     */
    @PostMapping("DoEdit")
    @Operation(summary = "保存编辑")
    @CheckPermission(Permission.WEIXIN_SHARE_APP)
    public ApiResponse<WeixinShareAppDoEditResponse> doEdit(@RequestBody WeixinShareAppDoEditRequest request) {
        try {
            if (request == null) {
                return ApiResponse.success(WeixinShareAppDoEditResponse.fail("参数有误"));
            }

            Long id = request.getId() != null ? request.getId() : 0L;
            Long mallID = request.getMallID() != null ? request.getMallID() : 0L;

            // 检查是否已存在
            boolean bExists = weixinShareAppRepo.exists(id, mallID);
            if (bExists) {
                return ApiResponse.success(WeixinShareAppDoEditResponse.fail("此商场已存在！"));
            }

            // 获取当前用户信息
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            if (userID == null) {
                return ApiResponse.success(WeixinShareAppDoEditResponse.fail("用户未登录"));
            }

            // 构建模型
            WeixinShareApp model = new WeixinShareApp();
            model.setId(id);
            model.setMallID(mallID);
            model.setAppMallID(request.getAppMallID());

            // 调用 WeixinShareAppBusiness 更新
            weixinShareAppBusiness.updateOne(model, userID, userName);

            // 调用 OPService 清除缓存
            RemoveWeixinShareAppCacheRequest cacheRequest = new RemoveWeixinShareAppCacheRequest();
            cacheRequest.setMallID(mallID);
            opServiceClient.removeWeixinShareAppCache(cacheRequest);

            return ApiResponse.success(WeixinShareAppDoEditResponse.success());
        } catch (Exception ex) {
            logger.error("保存微信分享应用失败", ex);
            return ApiResponse.success(WeixinShareAppDoEditResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 修改状态
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("ChangeStatus")
    @Operation(summary = "修改状态")
    @CheckPermission(Permission.WEIXIN_SHARE_APP)
    public ApiResponse<Boolean> changeStatus(@RequestBody WeixinShareAppChangeStatusRequest request) {
        try {
            if (request == null || request.getId() == null) {
                return ApiResponse.success(false);
            }

            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            if (userID == null) {
                return ApiResponse.success(false);
            }

            Integer status = request.getStatus();

            // Deleted = -1
            if (status != null && status == Status.Deleted.getCode()) {
                // 获取模型
                WeixinShareApp model = weixinShareAppRepo.findById(request.getId());
                if (model != null) {
                    // 调用 WeixinShareAppBusiness 删除
                    weixinShareAppBusiness.deleteAsync(request.getId(), userID, userName);

                    // 调用 OPService 清除缓存
                    RemoveWeixinShareAppCacheRequest cacheRequest = new RemoveWeixinShareAppCacheRequest();
                    cacheRequest.setMallID(model.getMallID());
                    opServiceClient.removeWeixinShareAppCache(cacheRequest);
                }
            }

            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("修改状态失败", ex);
            return ApiResponse.success(false);
        }
    }

    /**
     * 获取项目字典
     *
     * @param mallList 商场列表
     * @return 项目字典
     */
    private Map<Long, String> getProjectDict(List<Mall> mallList) {
        Map<Long, String> prjDict = new HashMap<>();

        try {
            // 获取项目配置列表
            List<ProjectConfig> prjList = projectConfigRepo.getList();

            for (Mall mall : mallList) {
                Long key = mall.getId();

                // 查找对应的项目
                String val = "";
                for (ProjectConfig prj : prjList) {
                    if (prj.getIdList() != null && prj.getIdList().contains(key)) {
                        val = prj.getName();
                        break;
                    }
                }
                prjDict.put(key, val);
            }
        } catch (Exception ex) {
            logger.error("获取项目字典失败", ex);
        }

        return prjDict;
    }
}
