package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author yuanchengman
 * @date 2021-01-25
 */
@RestController
public class HomeController {
    @GetMapping("/test/invoke")
    public BizResult invoke() {
        return new BizResult(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
    }
}
