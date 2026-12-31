package com.example.demo.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.io.IOException;

@Tag(name = "重定向", description = "浏览器访问后跳转到指定地址")
@RestController
@RequestMapping("/api/redirect")
public class RedirectController {

    @Operation(summary = "跳转到商城店铺列表")
    @GetMapping("/shop-list")
    public void shopList(HttpServletResponse response) throws IOException {
        response.sendRedirect("/shop-list.html?mallID=10008&groupID=4");
    }
}
