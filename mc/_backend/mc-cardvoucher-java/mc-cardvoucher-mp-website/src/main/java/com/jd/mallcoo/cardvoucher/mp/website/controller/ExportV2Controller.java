package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportTaskRequest;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.multimedia.upload.client.DownLoadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.io.IOException;

/**
 * 导出控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Export/V2")
@Tag(name = "导出管理")
public class ExportV2Controller extends BaseController {

    @Autowired
    private UserExportTaskService uetService;

    @Autowired
    private DownLoadUtil downLoadUtil;

    /**
     * 导出列表分页查询
     *
     * @param request 查询条件
     * @return 分页结果
     */
    @PostMapping("getList")
    @Operation(summary = "导出列表分页查询")
    public BizResult<ExportListResponse> getList(@RequestBody ExportTaskRequest request) {
        return uetService.getList(request);
    }

    /**
     * 下载文件
     *
     * @param id       任务ID
     * @param response HTTP响应
     * @throws IOException IO异常
     */
    @GetMapping("DownloadFile")
    @Operation(summary = "下载文件")
    public void downloadFile(@RequestParam Long id, HttpServletResponse response) throws IOException {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        UserExportTask uet = uetService.getByID(id, currentUser != null ? currentUser.getId() : 0L);

        downLoadUtil.download(uet.getDownloadUrl(), AuthTypeEnum.SECRET, null);
    }
}
