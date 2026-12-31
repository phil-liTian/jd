package com.jd.mallcoo.open.mpex.web.controllers;

import com.jd.mallcoo.open.core.mongo.open.service.MpOAuthService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author fanweihua3
 */
@RestController
public class BaseController {

    @Autowired
    protected MpOAuthService mpOAuthService;
}
