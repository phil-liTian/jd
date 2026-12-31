package com.jd.mallcoo.crm.rest.controllers;

import io.swagger.annotations.Api;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping
@Api(tags = "异步任务")
public class ApiInvokeTaskController {

    //@Autowired
    //private ApiInvokeTaskBiz apiInvokeTaskBiz;
    //
    //@PostMapping("/addApiInvokeTask")
    //@ApiOperation("异步调用open平台接口")
    //public BizResult<Boolean> addApiInvokeTask(@RequestBody AddApiInvokeTaskRequest request) {
    //    BizResult<Boolean> result = new BizResult<>();
    //    MessageTypeEnum openApiEnum = MessageTypeEnum.getEnum(request.getApiType());
    //    boolean data = apiInvokeTaskBiz.insertTaskCore(request.getGroupId(), request.getProjectId(), openApiEnum, request.getRequestStr());
    //    result.setData(data);
    //    return result;
    //}
    //
    //@PostMapping("/addApiInvokeTaskSync")
    //@ApiOperation("同步调用open平台接口")
    //public BizResult<Boolean> addApiInvokeTaskSync(@RequestBody AddApiInvokeTaskRequest request) {
    //    BizResult<Boolean> result = new BizResult<>();
    //    MessageTypeEnum openApiEnum = MessageTypeEnum.getEnum(request.getApiType());
    //    boolean flag = apiInvokeTaskBiz.callApi(request.getGroupId(), request.getProjectId(), openApiEnum, request.getRequestStr());
    //    result.setData(flag);
    //    return result;
    //}
}
