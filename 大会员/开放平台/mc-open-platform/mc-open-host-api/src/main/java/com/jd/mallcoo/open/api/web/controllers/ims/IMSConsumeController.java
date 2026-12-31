package com.jd.mallcoo.open.api.web.controllers.ims;

import com.jd.mallcoo.open.api.web.client.ims.response.GetConsumeRecordsResponse;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.ims.GetConsumeRecordListParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.ims.IMSConsumeService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * IMS消费数据
 */
@Slf4j
@RestController
@RequestMapping("/IMS/Consume/V1")
@Api(tags = "IMS消费数据接口")
public class IMSConsumeController extends BaseController {

    @Autowired
    private IMSConsumeService imsConsumeService;

    /**
     * 满赠追溯
     * 1年没访问量
     * @param param 参数
     * @return 消费记录响应
     */
    @PostMapping("/Get/ConsumeRecordList")
    @ApiOperation(value = "获取消费记录列表", notes = "满赠追溯，获取消费记录列表（1年没访问量）")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<GetConsumeRecordsResponse> getConsumeRecordList(@RequestBody @Validated GetConsumeRecordListParam param) {
        // 参数校验
        if (param == null || !StringUtils.hasText(param.getTradeID()) ||
            param.getEventBeginTime() == null || param.getEventEndTime() == null ||
            (!StringUtils.hasText(param.getMobile()) && !StringUtils.hasText(param.getMallCardNo()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (GetConsumeRecordsResponse) null);
        }

        // 调用服务获取消费记录
        return imsConsumeService.getConsumeRecords(basicInfo.getMallID(), param);
    }
}