package com.mallcoo.agent.service;

import com.mallcoo.agent.api.ApiException;
import com.fasterxml.jackson.databind.JsonNode;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Service;
import org.springframework.web.reactive.function.client.WebClient;

@Service
public class MallcooClient {
    private final String baseUrl;
    private final WebClient client;

    public MallcooClient(@Value("${agent.mallcoo.base-url}") String baseUrl, WebClient.Builder builder) {
        this.baseUrl = baseUrl.replaceAll("/$", "");
        this.client = builder.baseUrl(this.baseUrl).build();
    }

    public JsonNode currentAccount(HttpServletRequest request) {
        String rawCookie = request.getHeader(HttpHeaders.COOKIE);
        if (rawCookie == null || rawCookie.isBlank()) {
            rawCookie = request.getHeader("X-Mallcoo-Cookie");
        }
        try {
            WebClient.RequestBodySpec spec = client.post().uri("/api/pmsn/account/get/curr")
                    .header(HttpHeaders.ACCEPT, "application/json, text/plain, */*")
                    .header(HttpHeaders.ACCEPT_LANGUAGE, "zh-CN,zh;q=0.9")
                    .header(HttpHeaders.ORIGIN, baseUrl)
                    .header(HttpHeaders.REFERER, baseUrl + "/a/home/mall/list/")
                    .header(HttpHeaders.USER_AGENT, "Mozilla/5.0 Chrome/151.0.0.0 Safari/537.36");
            if (rawCookie != null && !rawCookie.isBlank()) {
                spec.header(HttpHeaders.COOKIE, rawCookie);
            }
            return spec.retrieve().bodyToMono(JsonNode.class).block();
        } catch (Exception exception) {
            throw new ApiException(HttpStatus.BAD_GATEWAY, "MallCoo 请求失败: " + exception.getMessage());
        }
    }

    public String requireUserId(HttpServletRequest request) {
        JsonNode response = currentAccount(request);
        JsonNode user = response == null ? null : response.path("d");
        if (user == null || user.isMissingNode() || user.isNull()) {
            throw new ApiException(HttpStatus.UNAUTHORIZED, "MallCoo 未登录或 cookie 已过期");
        }
        for (String field : new String[]{"ID", "UserId", "Name"}) {
            JsonNode value = user.get(field);
            if (value != null && !value.isNull() && !value.asText().isBlank()) {
                return value.asText();
            }
        }
        throw new ApiException(HttpStatus.UNAUTHORIZED, "MallCoo 未登录或 cookie 已过期");
    }
}
