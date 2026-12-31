package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.contract.request.SmsSenderConfigQueryRequest;
import com.jd.mallcoo.crm.contract.response.dto.SmsSenderConfigDTO;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.repository.SmsSenderConfigRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author yuanchengman
 * @date 2020-12-21
 */
@Api(tags = "短信通道配置")
@RestController
public class SmsSenderConfigController {
    @Autowired
    private SmsSenderConfigRepository smsSenderConfigRepository;

    @PostMapping("/getSmsSenderConfig")
    @ApiOperation("通过集团id或项目id查询短信通道配置")
    public BizResult<SmsSenderConfigDTO> getSmsSenderConfig(@RequestBody @Validated SmsSenderConfigQueryRequest request) {
        checkParam(request);
        SmsSenderConfigDTO dto = smsSenderConfigRepository.getSmsSenderConfig(request.getGroupId(), request.getProjectId());
        return new BizResult<>(dto);
    }

    private void checkParam(SmsSenderConfigQueryRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id或项目id不能全部为空");
        }
        if (request.getProjectId() == null) {
            request.setProjectId(0L);
        }
    }
}
