package com.jd.mallcoo.tuan.common.upload;

import com.jd.mallcoo.tuan.common.enums.AuthTypeEnum;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.core.io.Resource;
import org.springframework.http.*;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.stereotype.Component;
import org.springframework.util.StreamUtils;
import org.springframework.util.StringUtils;
import org.springframework.web.client.RequestCallback;
import org.springframework.web.client.RestTemplate;
import org.springframework.web.util.UriComponents;
import org.springframework.web.util.UriComponentsBuilder;

import java.io.*;
import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.Charset;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Component
public class DownLoadUtil {
    private static final String SECRET = "ec051478-0f40-41fb-8377-6c013baba427";

    private final String CONTENT_LENGTH = "Content-Length";

    private final Charset UTF8 = Charset.forName("UTF-8");

    //private static final RestTemplate  restTemplate = new RestTemplate();

    private RestTemplate restTemplate(Integer readTimeout ) {

        SimpleClientHttpRequestFactory factory = new SimpleClientHttpRequestFactory();

        factory.setConnectTimeout(600000);

        if(readTimeout!=null&&readTimeout>0) {
            factory.setReadTimeout(readTimeout);
        }else {
            factory.setReadTimeout(600000);
        }

        return new RestTemplate(factory);

    }
    /**
     * 下载文件（返回byte数组）
     *
     * @param downloadUrl  下载地址（全地址）
     * @param authType     认证类型
     * @return
     * @throws IOException
     */
    public byte[] getContent(String downloadUrl, AuthTypeEnum authType, Integer timeout) throws IOException {
        try {
            RestTemplate  restTemplate = restTemplate(timeout);
            Map map = new HashMap();
            map.put("authType", authType.getCode());
            downloadUrl = appendUrl(downloadUrl, map);
            //设置Cookie
            HttpHeaders headers = new HttpHeaders();
            if (AuthTypeEnum.SECRET.equals(authType)) {
                headers.set("SSOCookie", SECRET);
            } else {
                // 添加Cookie
                String cookie = CookieUtil.getCookieValue( authType);
                if (!StringUtils.isEmpty(cookie)) {
                    headers.set("Cookie", cookie);
                } else {
                    return null;
                }
            }
            HttpEntity<String> entity = new HttpEntity(null, headers);//将请求头传入请求体种
            ResponseEntity<Resource> in = restTemplate.exchange(downloadUrl, HttpMethod.GET, entity, Resource.class);
            //获取请求中的输入流
            InputStream is = in.getBody().getInputStream();
            ByteArrayOutputStream baos = new ByteArrayOutputStream();
            int len = 0;
            byte[] b = new byte[1024];
            while ((len = is.read(b, 0, b.length)) != -1) {
                baos.write(b, 0, len);
            }
            byte[] buffer = baos.toByteArray();
            return buffer;
        } catch (Exception ex) {
            throw ex;
        }
    }

    /**
     * 下载文件（直接下载）
     *
     * @param downloadUrl  下载地址（全地址）
     * @param authType     认证类型
     * @throws IOException
     */
    public void download(String downloadUrl, AuthTypeEnum authType,Integer timeout) {
        try {
            HttpServletResponse response = CookieUtil.getResponse();
            RestTemplate  restTemplate = restTemplate(timeout);
            UriComponents uriComponents = UriComponentsBuilder.fromHttpUrl(downloadUrl).build();
            //region 获取文件名文件类型
            String[] segments = uriComponents.getPath().split("/");
            String fileName = segments[segments.length - 1];
            String alias = uriComponents.getQueryParams().getFirst("alias");
            if (!StringUtils.isEmpty(alias)) {
                if (!StringUtils.isEmpty(alias)) {
                    fileName = URLDecoder.decode(alias, UTF8);
                }
            }
            final String finalFileName = URLEncoder.encode(fileName, UTF8);
            //endregion
            Map map = new HashMap();
            map.put("authType", authType.getCode());
            downloadUrl = appendUrl(downloadUrl, map);
            //设置Cookie
            HttpHeaders headers = new HttpHeaders();
            if (AuthTypeEnum.SECRET.equals(authType)) {
                headers.set("SSOCookie", SECRET);
            } else {
                // 添加Cookie
                String cookie = CookieUtil.getCookieValue( authType);
                if (!StringUtils.isEmpty(cookie)) {
                    headers.set("Cookie", cookie);
                } else {
                    return;
                }
            }
            RequestCallback requestCallback = restRequest -> {
                restRequest.getHeaders()
                        .setAccept(Arrays.asList(MediaType.APPLICATION_OCTET_STREAM, MediaType.ALL));
                restRequest.getHeaders().addAll(headers);
            };
            //对响应进行流式处理而不是将其全部加载到内存中
            restTemplate.execute(downloadUrl, HttpMethod.GET, requestCallback, clientHttpResponse -> {
                //设置HTTP响应头
                response.reset();//重置 响应头
                response.setContentType("application/octet-stream");//告知浏览器下载文件，而不是直接打开，浏览器默认为打开
                response.addHeader("Content-Disposition", "attachment;filename=\"" + finalFileName + "\"");//下载文件的名称
                List<String> responseContentLength = clientHttpResponse.getHeaders().get(CONTENT_LENGTH);
                if (responseContentLength != null && responseContentLength.size() > 0) {
                    response.addHeader(CONTENT_LENGTH, responseContentLength.get(0));
                }
                StreamUtils.copy(clientHttpResponse.getBody(), response.getOutputStream());
                return null;
            });
        } catch (Exception ex) {
            throw ex;
        }
    }

    private static String appendUrl(String url, Map map) {
        String newUrl = url;
        if (map != null && map.size() > 0) {
            StringBuilder param = new StringBuilder();
            map.forEach((key, value) -> {
                param.append(key + "=" + value + "&");
            });
            String paramStr = param.toString();
            paramStr = paramStr.substring(0, paramStr.length() - 1);
            if (newUrl.indexOf("?") >= 0) {
                newUrl += "&" + paramStr;
            } else {
                newUrl += "?" + paramStr;
            }
        }
        return newUrl;
    }
}
