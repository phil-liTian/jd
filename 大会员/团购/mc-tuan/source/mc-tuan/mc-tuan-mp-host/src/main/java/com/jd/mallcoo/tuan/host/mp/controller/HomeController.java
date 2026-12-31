package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.Map;

@RestController
@RequestMapping("Home/")
public class HomeController extends BaseController {

    @Value("${url.config.Site_Upload}")
    private String siteUpload;
    @Value("${url.config.Site_i1}")
    private String siteI1;

    /**
     * 获取图片上传配置路径
     */
    @PostMapping("GetPicUploadConfig")
    @Operation(summary = "获取图片上传配置路径")
    public ResultVO<Map<String, String>> getPicUploadConfig() {

        Map<String, String> result = new HashMap<>();
        result.put("UploadBasePath", siteUpload);
        result.put("DynamicImagePath", siteI1);

        return ResultVOUtil.success(result);
    }
}