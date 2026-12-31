package com.jd.mallcoo.track.rest.controllers;

import com.jd.mallcoo.track.service.pagevisit.PageVisitService;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;


@RestController
public class TestController {
    private PageVisitService pageVisitService;

    public TestController(PageVisitService pageVisitService) {
        this.pageVisitService = pageVisitService;
    }

    @GetMapping("/test/invoke")
    public String test() {
        return "ok.k8s";
    }
}
