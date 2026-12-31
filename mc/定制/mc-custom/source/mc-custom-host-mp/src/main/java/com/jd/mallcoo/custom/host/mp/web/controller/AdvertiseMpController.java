package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.dto.advertise.DataBoardExportDTO;
import com.jd.mallcoo.custom.contract.dto.advertise.DataBoardMallExportDTO;
import com.jd.mallcoo.custom.contract.request.advertise.AdvertisePMSaveRequest;
import com.jd.mallcoo.custom.contract.request.advertise.DataBoardQueryRequest;
import com.jd.mallcoo.custom.contract.request.advertise.AdvertisePMQueryRequest;
import com.jd.mallcoo.custom.contract.response.advertise.AdvertisePMModifyLogResponse;
import com.jd.mallcoo.custom.contract.response.advertise.AdvertisePMResponse;
import com.jd.mallcoo.custom.contract.response.advertise.DataBoardResponse;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mpcore.service.custom.AdvertisePMService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.stream.Collectors;

/**
 * @Description 广告投放项目管理后台接口
 * @Author qianbingshun.1
 * @Date 2026/1/4 16:53
 **/
@RestController
@RequestMapping("/advertise")
@Api(tags = "广告投放项目管理后台接口")
public class AdvertiseMpController extends BaseController {

    @Autowired
    private AdvertisePMService advertisePMService;

    /**
     * 新增/编辑广告投放项目管理
     */
    @ApiOperation("新增/编辑广告投放项目管理")
    @PostMapping(value = "/save")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_MANAGEMENT)
    public BizResult<Long> saveAdvertisePM(@RequestBody AdvertisePMSaveRequest request) {
        return new BizResult<>(advertisePMService.saveAdvertisePM(request));
    }

    /**
     * 修改记录查询
     */
    @ApiOperation("广告投放项目管理修改记录查询")
    @GetMapping(value = "/getModifyLog")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_MANAGEMENT_VIEW)
    public BizResult<List<AdvertisePMModifyLogResponse>> getModifyLog(@RequestParam Long id) {
        return new BizResult<>(advertisePMService.getModifyLog(id));
    }

    /**
     * 广告投放项目管理列表查询
     */
    @ApiOperation("广告投放项目管理列表")
    @PostMapping(value = "/queryList")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_MANAGEMENT_VIEW)
    public BizResult<Pager<AdvertisePMResponse>> queryAdvertisePM(@RequestBody AdvertisePMQueryRequest request) {
        return new BizResult<>(advertisePMService.queryAdvertisePM(request));
    }

    /**
     * 根据ID查询单条数据详情
     */
    @ApiOperation("查询单条详情")
    @GetMapping(value = "/getById")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_MANAGEMENT_VIEW)
    public BizResult<AdvertisePMResponse> getById(@RequestParam Long id) {
        return new BizResult<>(advertisePMService.getById(id));
    }

    /**
     * 启用广告投放项目
     */
    @ApiOperation("启用广告投放项目")
    @GetMapping(value = "/enable")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_MANAGEMENT)
    public BizResult<Boolean> enable(@RequestParam Long id) {
        return new BizResult<>(advertisePMService.enable(id));
    }

    /**
     * 禁用广告投放项目
     */
    @ApiOperation("禁用广告投放项目")
    @GetMapping(value = "/disable")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_MANAGEMENT)
    public BizResult<Boolean> disable(@RequestParam Long id) {
        return new BizResult<>(advertisePMService.disable(id));
    }

    /**
     * 运营层数据看板查询
     */
    @ApiOperation("运营层数据看板查询")
    @PostMapping(value = "/dataBoardYyView")
    @CheckPermission(PermissionList.ADVERTISE_YY_DATA_BOARD_VIEW)
    public BizResult<Pager<DataBoardResponse>> dataBoardYyView(@RequestBody DataBoardQueryRequest request) {
        return new BizResult<>(advertisePMService.queryDataBoardData(request));
    }

    /**
     * 项目层数据看板查询
     */
    @ApiOperation("项目层数据看板查询")
    @PostMapping(value = "/dataBoardProjectView")
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_DATA_BOARD_VIEW)
    public BizResult<Pager<DataBoardResponse>> dataBoardProjectView(@RequestBody DataBoardQueryRequest request) {
        request.setProjectView(Boolean.TRUE);
        return new BizResult<>(advertisePMService.queryDataBoardData(request));
    }

    /**
     * 运营层数据看板导出
     */
    @ApiOperation("运营层数据看板导出")
    @PostMapping(value = "/dataBoardYyExport")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.ADVERTISE_YY_DATA_BOARD_EXPORT)
    public ResponseEntity<byte[]> dataBoardYyExport(@RequestBody DataBoardQueryRequest request) throws Exception {
        List<DataBoardExportDTO> dataList = advertisePMService.queryDataBoardExportData(request);
        return export(dataList, DataBoardExportDTO.class, "广告投放数据看板数据");
    }

    /**
     * 项目层数据看板导出
     */
    @ApiOperation("项目层数据看板导出")
    @PostMapping(value = "/dataBoardProjectExport")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.ADVERTISE_PROJECT_DATA_BOARD_EXPORT)
    public ResponseEntity<byte[]> dataBoardProjectExport(@RequestBody DataBoardQueryRequest request) throws Exception {
        request.setProjectView(Boolean.TRUE);
        List<DataBoardExportDTO> exportDataList = advertisePMService.queryDataBoardExportData(request);
        
        // 将 DataBoardExportDTO 转换为 DataBoardMallExportDTO
        List<DataBoardMallExportDTO> dataList = exportDataList.stream()
                .map(dto -> {
                    DataBoardMallExportDTO mallDto = new DataBoardMallExportDTO();
                    BeanUtils.copyProperties(dto, mallDto);
                    return mallDto;
                })
                .collect(Collectors.toList());
        
        return export(dataList, DataBoardMallExportDTO.class, "广告投放数据看板数据");
    }

}
