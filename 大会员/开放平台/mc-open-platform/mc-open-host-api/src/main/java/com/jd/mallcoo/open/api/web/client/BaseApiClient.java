package com.jd.mallcoo.open.api.web.client;

import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.*;
import org.springframework.web.client.RestTemplate;

import java.util.Map;

/**
 * 基础API客户端
 */
@Slf4j
public abstract class BaseApiClient {

    @Autowired
    protected RestTemplate restTemplate;

    @Autowired
    protected ObjectMapper objectMapper;

    /**
     * 获取服务基础URL
     */
    protected abstract String getBaseUrl();

    /**
     * POST请求
     */
    protected <T, R> R post(String path, T request, Class<R> responseType) {
        try {
            String url = getBaseUrl() + path;
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.APPLICATION_JSON);

            String requestBody = objectMapper.writeValueAsString(request);
            HttpEntity<String> entity = new HttpEntity<>(requestBody, headers);

            ResponseEntity<R> response = restTemplate.exchange(url, HttpMethod.POST, entity, responseType);
            return response.getBody();
        } catch (Exception ex) {
            log.error("API调用失败: path={}, error={}", path, ex.getMessage(), ex);
            throw new RuntimeException("API调用失败", ex);
        }
    }

    /**
     * GET请求
     */
    protected <R> R get(String path, Map<String, Object> params, Class<R> responseType) {
        try {
            StringBuilder url = new StringBuilder(getBaseUrl() + path);
            if (params != null && !params.isEmpty()) {
                url.append("?");
                params.forEach((k, v) -> url.append(k).append("=").append(v).append("&"));
            }

            ResponseEntity<R> response = restTemplate.getForEntity(url.toString(), responseType);
            return response.getBody();
        } catch (Exception ex) {
            log.error("API调用失败: path={}, error={}", path, ex.getMessage(), ex);
            throw new RuntimeException("API调用失败", ex);
        }
    }
}
