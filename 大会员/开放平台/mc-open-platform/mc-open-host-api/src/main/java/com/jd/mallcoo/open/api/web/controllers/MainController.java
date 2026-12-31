package com.jd.mallcoo.open.api.web.controllers;

import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.OpenApiRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.open.core.mongo.open.service.ApiConfigService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import javax.servlet.http.HttpServletRequest;

/**
 * @author fanweihua3
 */
@Api(tags = "接口主入口")
@RestController
@RequestMapping("/Main/**")
public class MainController {

    @Autowired
    private ApiConfigService apiConfigService;

    /**
     * @param data
     * @return
     * @throws Exception
     */
    @RequestMapping(method = {RequestMethod.POST})
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public OpenApiResponse invoke(@RequestBody Object data, HttpServletRequest request) {

        OpenApiRequest openApiRequest = new OpenApiRequest();
        openApiRequest.setData(data);
        openApiRequest.setUrl(request.getRequestURI());
        return apiConfigService.invoke(openApiRequest);
    }

}
