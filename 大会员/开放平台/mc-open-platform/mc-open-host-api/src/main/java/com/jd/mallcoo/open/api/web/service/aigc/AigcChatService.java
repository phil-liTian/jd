package com.jd.mallcoo.open.api.web.service.aigc;

import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.open.api.web.model.aigc.*;
import com.jd.mallcoo.open.api.web.util.aigc.ChatResponseUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import javax.net.ssl.*;
import java.io.*;
import java.net.HttpURLConnection;
import java.net.URL;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.security.cert.X509Certificate;

/**
 * AIGC 会话服务
 */
@Slf4j
@Service
public class AigcChatService {

    @Value("${aigc.service.url}")
    private String serviceAigcUrl;

    @Value("${aigc.service.timeout:90}")
    private int timeout;

    private static final String METHOD = "scenario/v2/chat";

    private final ObjectMapper objectMapper;

    public AigcChatService() {
        this.objectMapper = new ObjectMapper();
        this.objectMapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
    }

    /**
     * 获取会话
     *
     * @param outputStream 输出流
     * @param requestBody  请求体
     * @param traceId      追踪ID
     * @param orderID      订单ID
     */
    public void chat(OutputStream outputStream, GetChatRequest requestBody, String traceId, Long orderID) {
        try {
            String requestJson = objectMapper.writeValueAsString(requestBody);

            try (BufferedWriter writer = new BufferedWriter(new OutputStreamWriter(outputStream, StandardCharsets.UTF_8))) {
                // 禁用SSL证书验证
                disableSslVerification();

                String urlString = serviceAigcUrl + METHOD;
                URL url = new URL(urlString);
                HttpURLConnection connection = (HttpURLConnection) url.openConnection();

                connection.setRequestMethod("POST");
                connection.setRequestProperty("Content-Type", "application/json");
                connection.setDoOutput(true);
                connection.setConnectTimeout(timeout * 1000);
                connection.setReadTimeout(timeout * 1000);

                // 记录请求日志
                setLog(requestBody.getMallID(), requestJson, "", traceId);

                // 发送请求
                try (OutputStream os = connection.getOutputStream()) {
                    byte[] input = requestJson.getBytes(StandardCharsets.UTF_8);
                    os.write(input, 0, input.length);
                }

                // 读取响应
                StringBuilder stringBuilder = new StringBuilder();
                try (BufferedReader reader = new BufferedReader(
                        new InputStreamReader(connection.getInputStream(), StandardCharsets.UTF_8))) {

                    String line;
                    while ((line = reader.readLine()) != null) {
                        stringBuilder.append(line);
                        String response = getResponse(line, orderID);
                        writer.write(response);
                        writer.newLine();
                        writer.flush();
                    }

                    // 记录响应日志
                    setLog(requestBody.getMallID(), requestJson, stringBuilder.toString(), traceId);

                } catch (IOException e) {
                    log.error("读取响应流异常", e);
                    handleException(writer, e, requestBody.getMallID(), requestJson, traceId, orderID);
                }

            } catch (IOException e) {
                log.error("写入输出流异常", e);
            }

        } catch (Exception e) {
            log.error("Chat服务异常", e);
        }
    }

    /**
     * 处理异常
     */
    private void handleException(BufferedWriter writer, Exception ex, Long mallID,
                                 String requestJson, String traceId, Long orderID) {
        try {
            ChatModel model = new ChatModel();
            model.setFinish(true);
            model.setMsg(ex.getMessage());
            model.setOrderID(orderID);

            setLog(mallID, requestJson, objectMapper.writeValueAsString(model), traceId, false);

            String errorResponse = objectMapper.writeValueAsString(
                ChatResponseUtil.error(-1, ex.getMessage(), model)
            );
            String encodedResponse = URLEncoder.encode(errorResponse, StandardCharsets.UTF_8.toString());

            writer.write(encodedResponse);
            writer.newLine();
            writer.flush();
        } catch (IOException e) {
            log.error("处理异常失败", e);
        }
    }

    /**
     * 获取成功响应内容
     *
     * @param jsonStr JSON字符串
     * @param orderID 订单ID
     * @return 响应字符串
     */
    public String getResponse(String jsonStr, Long orderID) {
        try {
            JavaResponse<ChatModel> javaResponse = objectMapper.readValue(
                jsonStr,
                objectMapper.getTypeFactory().constructParametricType(
                    JavaResponse.class, ChatModel.class
                )
            );

            ChatModel model = new ChatModel();

            if (javaResponse.getM() != 1 || javaResponse.getD().getBizCode() != 1) {
                model.setFinish(true);
                ChatResponse<ChatModel> response = ChatResponseUtil.error(-1, javaResponse.getD().getMsg(), model);
                return objectMapper.writeValueAsString(response);
            } else {
                model = javaResponse.getD().getData();
                if (model != null) {
                    model.setOrderID(orderID);
                }
                ChatResponse<ChatModel> response = ChatResponseUtil.success(model);
                return objectMapper.writeValueAsString(response);
            }
        } catch (Exception e) {
            log.error("解析响应异常: {}", jsonStr, e);
            ChatModel model = new ChatModel();
            model.setFinish(true);
            model.setMsg("解析响应失败: " + e.getMessage());
            ChatResponse<ChatModel> response = ChatResponseUtil.error(-1, "解析响应失败", model);
            try {
                return objectMapper.writeValueAsString(response);
            } catch (Exception ex) {
                return "{\"code\":-1,\"message\":\"解析响应失败\"}";
            }
        }
    }

    /**
     * 添加日志
     *
     * @param mallId  商场ID
     * @param req     请求
     * @param res     响应
     * @param traceId 追踪ID
     * @param isOk    是否成功
     */
    private void setLog(Long mallId, String req, String res, String traceId, boolean isOk) {
        // TODO: 实现日志记录逻辑
        if (!isOk) {
            log.error("AIGC调用失败 - MallID: {}, TraceID: {}, Request: {}, Response: {}",
                mallId, traceId, req, res);
        } else {
            log.info("AIGC调用 - MallID: {}, TraceID: {}", mallId, traceId);
        }
    }

    /**
     * 添加日志（默认成功）
     */
    private void setLog(Long mallId, String req, String res, String traceId) {
        setLog(mallId, req, res, traceId, true);
    }

    /**
     * 禁用SSL证书验证
     */
    private void disableSslVerification() {
        try {
            TrustManager[] trustAllCerts = new TrustManager[]{
                new X509TrustManager() {
                    public X509Certificate[] getAcceptedIssuers() {
                        return null;
                    }
                    public void checkClientTrusted(X509Certificate[] certs, String authType) {
                    }
                    public void checkServerTrusted(X509Certificate[] certs, String authType) {
                    }
                }
            };

            SSLContext sc = SSLContext.getInstance("SSL");
            sc.init(null, trustAllCerts, new java.security.SecureRandom());
            HttpsURLConnection.setDefaultSSLSocketFactory(sc.getSocketFactory());

            HostnameVerifier allHostsValid = (hostname, session) -> true;
            HttpsURLConnection.setDefaultHostnameVerifier(allHostsValid);
        } catch (Exception e) {
            log.error("禁用SSL验证失败", e);
        }
    }
}
