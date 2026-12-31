package com.jd.mallcoo.mp.user.passport.web.controllers;


import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/test")
public class TestController {
    @RequestMapping(value = "/invoke", method = {RequestMethod.GET, RequestMethod.POST})
    public String supplierUserInsert() {
        return "OK";
    }
}

