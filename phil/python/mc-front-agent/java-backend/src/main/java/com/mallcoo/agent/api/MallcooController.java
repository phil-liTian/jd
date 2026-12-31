package com.mallcoo.agent.api;

import com.fasterxml.jackson.databind.JsonNode;
import com.mallcoo.agent.service.MallcooClient;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/api/account")
public class MallcooController {
    private final MallcooClient mallcoo;

    public MallcooController(MallcooClient mallcoo) {
        this.mallcoo = mallcoo;
    }

    @PostMapping("/curr")
    public JsonNode current(HttpServletRequest request) {
        return mallcoo.currentAccount(request);
    }
}
