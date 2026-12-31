package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.service.OrganizationService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author xingyuyang
 * @date 20211203
 */
@RestController
@RequestMapping("/organization")
@Validated
public class OrganizationController {

    @Autowired
    private OrganizationService organizationService;

    /**
     * 同步集团组织
     * @param period period null:2分钟   1：当天   2：一月内  9：所有
     */
    @RequestMapping(value = "/syncGroup", method = {RequestMethod.GET, RequestMethod.POST})
    public void syncGroup(Integer period){
        organizationService.syncGroup(period);
    }

    /**
     * 同步项目组织
     * @param period period null:2分钟   1：当天   2：一月内  9：所有
     */
    @RequestMapping(value = "/syncMall", method = {RequestMethod.GET, RequestMethod.POST})
    public void syncMall(Integer period){
        organizationService.syncMall(period);
    }
}
