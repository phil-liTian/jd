package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.export.*;
import com.jd.mallcoo.mp.host.mp.contract.response.export.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.export.ExportBusiness;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ExportExcelRepo;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 导出管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ExportController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Export/")
@Tag(name = "导出管理")
public class ExportController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ExportController.class);

    @Autowired
    private ExportExcelRepo exportExcelRepository;

    @Autowired
    private ExportBusiness exportBusiness;

    /**
     * 导出Excel列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("ExportExcelList")
    @Operation(summary = "导出Excel列表")
    @CheckPermission(Permission.EXPORT_EXCEL_LIST)
    public ApiResponse<ExportExcelListResponse> exportExcelList(@ModelAttribute ExportExcelListRequest request) {
        try {
            ExportExcelListResponse response = new ExportExcelListResponse();

            // 获取导出类型字典
            response.setExportExcelTypeDict(exportBusiness.getExportExcelTypeDict());

            // 如果传入了商场ID，添加到结果
            if (request.getMallID() != null) {
                response.setMallID(request.getMallID());
            } else {
                // 使用当前用户的商场ID
                Long currentMallId = getCurrentMallId();
                if (currentMallId != null) {
                    response.setMallID(currentMallId);
                }
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取导出Excel列表失败", ex);
            return ApiResponse.fail("获取导出Excel列表失败: " + ex.getMessage());
        }
    }

    /**
     * 导出Excel列表视图
     *
     * @param request 请求参数
     * @return 列表数据
     */
    @GetMapping("ExportExcelListView")
    @Operation(summary = "导出Excel列表视图")
    @CheckPermission(Permission.EXPORT_EXCEL_LIST)
    public ApiResponse<ExportExcelListViewResponse> exportExcelListView(@ModelAttribute ExportExcelListViewRequest request) {
        try {
            ExportExcelListViewResponse response = new ExportExcelListViewResponse();

            // 获取导出类型字典
            response.setExportExcelTypeDict(exportBusiness.getExportExcelTypeDict());

            // 如果没有传入商场ID，使用当前用户的商场ID
            Long mallid = request.getMallid();
            if (mallid == null) {
                mallid = getCurrentMallId();
            }

            // 获取当前用户ID
            Long userId = getCurrentUserId();

            // 解析时间参数
            LocalDateTime startTime = parseDateTime(request.getExportintimestart());
            LocalDateTime endTime = parseDateTime(request.getExportintimeend());

            // 查询列表和�数
            ExportExcelStatus exportExcelStatus = CommonEnum.getEnum(request.getExportexcelstatus(), ExportExcelStatus.class);
            List<ExportExcel> list = exportExcelRepository.getList(
                    userId, mallid, request.getExportexceltype(), startTime, endTime, exportExcelStatus, null, request.getPageIndex(), request.getPageSize());
            long count = exportExcelRepository.getCount(
                    userId, mallid, request.getExportexceltype(), startTime, endTime, exportExcelStatus, null);

            // 生成分页
            String pager = generatePager(request.getPageIndex(), request.getPageSize(), (int) count, request.getJsFunc());

            response.setList(list);
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取导出Excel列表视图失败", ex);
            return ApiResponse.fail("获取导出Excel列表视图失败: " + ex.getMessage());
        }
    }

    /**
     * 集团导出Excel列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("ExportExcelGroup")
    @Operation(summary = "集团导出Excel列表")
    @CheckPermission(Permission.EXPORT_EXCEL_GROUP_LIST)
    public ApiResponse<ExportExcelGroupResponse> exportExcelGroup(@ModelAttribute ExportExcelGroupRequest request) {
        try {
            ExportExcelGroupResponse response = new ExportExcelGroupResponse();

            // 获取导出类型字典
            response.setExportExcelTypeDict(exportBusiness.getExportExcelTypeDict());

            // 如果传入了集团ID，添加到结果
            if (request.getMgroupID() != null) {
                response.setMgroupID(request.getMgroupID());
            } else {
                // 使用当前用户的集团ID
                CMSUserDTO identity = getCurrentUser();
                if (identity != null && identity.getGroupIdList() != null) {
                    response.setMgroupID(identity.getGroupIdList().get(0));
                }
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团导出Excel列表失败", ex);
            return ApiResponse.fail("获取集团导出Excel列表失败: " + ex.getMessage());
        }
    }

    /**
     * 集团导出Excel列表视图
     *
     * @param request 请求参数
     * @return 列表数据
     */
    @GetMapping("ExportExcelGroupListView")
    @Operation(summary = "集团导出Excel列表视图")
    @CheckPermission(Permission.EXPORT_EXCEL_GROUP_LIST)
    public ApiResponse<ExportExcelGroupListViewResponse> exportExcelGroupListView(@ModelAttribute ExportExcelGroupListViewRequest request) {
        try {
            ExportExcelGroupListViewResponse response = new ExportExcelGroupListViewResponse();

            // 如果没有传入集团ID，使用当前用户的集团ID
            Long mgroupID = request.getMgroupID();
            if (mgroupID == null) {
                CMSUserDTO identity = getCurrentUser();
                if (identity != null && identity.getGroupIdList() !=null) {
                    mgroupID = identity.getGroupIdList().get(0);
                }
            }

            // 获取当前用户ID
            Long userId = getCurrentUserId();

            // 解析时间参数
            LocalDateTime startTime = parseDateTime(request.getExportintimestart());
            LocalDateTime endTime = parseDateTime(request.getExportintimeend());

            // 查询列表和�数（集团查询时，mallID为null
            ExportExcelStatus exportExcelStatus = CommonEnum.getEnum(request.getExportexcelstatus(), ExportExcelStatus.class);

            List<ExportExcel> list = exportExcelRepository.getList(
                    userId, null, request.getExportexceltype(), startTime, endTime, exportExcelStatus, mgroupID, request.getPageIndex(), request.getPageSize());
            long count = exportExcelRepository.getCount(
                    userId, null, request.getExportexceltype(), startTime, endTime, exportExcelStatus, mgroupID);

            // 生成分页
            String pager = generatePager(request.getPageIndex(), request.getPageSize(), (int) count, request.getJsFunc());

            response.setList(list);
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团导出Excel列表视图失败", ex);
            return ApiResponse.fail("获取集团导出Excel列表视图失败: " + ex.getMessage());
        }
    }

    /**
     * 下载文件
     *
     * @param id 导出ID
     * @param response HTTP响应
     */
    @GetMapping("DownLoadFile")
    @Operation(summary = "下载文件")
    @CheckPermission(Permission.EXPORT_EXCEL_LIST)
    public void downLoadFile(@RequestParam("id") Long id, HttpServletResponse response) {
        try {
            // 获取导出记录
            ExportExcel export = exportExcelRepository.findById(id);

            if (export == null) {
                response.setStatus(HttpServletResponse.SC_NOT_FOUND);
                return;
            }

            // 限制用户下载权限 - 只能下载自己的导出文
            Long currentUserId = getCurrentUserId();
            if (currentUserId == null || !currentUserId.equals(export.getUid())) {
                response.setStatus(HttpServletResponse.SC_FORBIDDEN);
                return;
            }

            // 下载文件
            if (export.getDownloadUrl() != null && !export.getDownloadUrl().isEmpty()) {
                String downloadUrl = export.getDownloadUrl().replace("http:", "");
                exportBusiness.getFileContent(response, downloadUrl);
            } else {
                response.setStatus(HttpServletResponse.SC_NOT_FOUND);
            }
        } catch (Exception e) {
            logger.error("下载导出文件失败", e);
            response.setStatus(HttpServletResponse.SC_INTERNAL_SERVER_ERROR);
        }
    }

    /**
     * 解析日期时间字符
     *
     * @param dateTimeStr 日期时间字符
     * @return LocalDateTime对象
     */
    private LocalDateTime parseDateTime(String dateTimeStr) {
        if (dateTimeStr == null || dateTimeStr.isEmpty()) {
            return null;
        }
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            return LocalDateTime.parse(dateTimeStr, formatter);
        } catch (Exception e) {
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
                return LocalDateTime.parse(dateTimeStr + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            } catch (Exception ex) {
                return null;
            }
        }
    }

    /**
     * 生成分页HTML
     *
     * @param pageIndex 当前页码
     * @param pageSize 每页大小
     * @param totalCount 总记录数
     * @param jsFunc JS回调函数
     * @return 分页HTML字符
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (jsFunc == null || jsFunc.isEmpty()) {
            jsFunc = "goToPage";
        }

        int totalPages = (int) Math.ceil((double) totalCount / pageSize);
        if (totalPages <= 1) {
            return "";
        }

        StringBuilder pager = new StringBuilder();
        pager.append("<div class=\"pager\"\u003e");

        // 上一
        if (pageIndex > 1) {
            pager.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(pageIndex - 1)))
                    .append("\"\u003e上一</a\u003e");
        }

        // 页码
        int startPage = Math.max(1, pageIndex - 5);
        int endPage = Math.min(totalPages, pageIndex + 5);

        if (startPage > 1) {
            pager.append("<a href=\"javascript:").append(jsFunc.replace("{0}", "1")).append("\"\u003e1</a\u003e");
            if (startPage > 2) {
                pager.append("<span\u003e...</span\u003e");
            }
        }

        for (int i = startPage; i <= endPage; i++) {
            if (i == pageIndex) {
                pager.append("<span class=\"current\"\u003e").append(i).append("</span\u003e");
            } else {
                pager.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(i)))
                        .append("\"\u003e").append(i).append("</a\u003e");
            }
        }

        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                pager.append("<span\u003e...</span\u003e");
            }
            pager.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(totalPages)))
                    .append("\"\u003e").append(totalPages).append("</a\u003e");
        }

        // 下一
        if (pageIndex < totalPages) {
            pager.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(pageIndex + 1)))
                    .append("\"\u003e下一</a\u003e");
        }

        pager.append("</div\u003e");
        return pager.toString();
    }
}
