package com.jd.mallcoo.open.api.web.controllers.bi.v1;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.bi.MallTagModel;
import com.jd.mallcoo.open.api.web.model.bi.MallTagsParam;
import com.jd.mallcoo.open.api.web.model.bi.SegmentModel;
import com.jd.mallcoo.open.api.web.model.bi.SegmentParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.bi.BIProjectService;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import java.util.concurrent.ExecutionException;

/**
 * BI数据 - Project
 * @author converted from C#
 */
@Api(tags = "BI数据 - Project")
@RestController
@RequestMapping("BI/Project/V1")
public class BIProjectController extends BaseController {

    @Autowired
    private BIProjectService biProjectService;

    private static final String BASIC_INFO = "BasicInfo";


    /**
     * 项目标签列表查询 (一年3次)
     */
    @ApiOperation("项目标签列表查询")
    @PostMapping("/Get/MallTags")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<List<MallTagModel>> getMallTags(@RequestBody MallTagsParam param)
            throws ExecutionException, InterruptedException {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<MallTagModel>) null);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<MallTagModel>) null);
        }

        return biProjectService.getMallTags(param, basicInfo.getMallID()).get();
    }

    /**
     * 项目标签人数查询
     */
    @ApiOperation("项目标签人数查询")
    @PostMapping("/Get/Segment")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<SegmentModel> getSegment(@RequestBody SegmentParam param)
            throws ExecutionException, InterruptedException {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return biProjectService.getSegment(param).get();
    }
}
