package com.jd.mallcoo.crm.web.controllers;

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
    //public BizResult<Boolean> addApiInvokeTask(@RequestBody AddApiInvokeTaskRequest request) {
    //    BizResult<Boolean> result = new BizResult<>();
    //    MessageTypeEnum openApiEnum = MessageTypeEnum.getEnum(request.getApiType());
    //    boolean data = apiInvokeTaskBiz.insertTask(request.getGroupId(), request.getProjectId(), openApiEnum, request.getRequestStr());
    //    result.setData(data);
    //    return result;
    //}
}
