package com.jdd.mallcoo.risk.control.mp.web.filter;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.framework.utils.SpringContextUtil;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import javax.servlet.ReadListener;
import javax.servlet.ServletInputStream;
import javax.servlet.ServletRequest;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletRequestWrapper;
import java.io.*;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.util.Enumeration;
import java.util.HashMap;
import java.util.Map;
import java.util.Vector;

/**
 * 自定义request wrapper
 *
 * @author yuanchengman
 * @date 2021-07-01
 */
public class MyRequestWrapper extends HttpServletRequestWrapper {

    private static final Logger LOGGER = LoggerFactory.getLogger(MyRequestWrapper.class);

    private Map<String, String[]> params = new HashMap<>();

    /**
     * 存储body数据的容器
     */
    private byte[] body;

    public MyRequestWrapper(HttpServletRequest request) {
        super(request);

        //将参数表，赋予给当前的Map以便于持有request中的参数
        this.params.putAll(request.getParameterMap());

        //接下来的request使用这个
        String bodyStr = getBodyString(request);
        this.body = bodyStr.getBytes(StandardCharsets.UTF_8);

        this.customReplace();
    }

    @Override
    public Enumeration<String> getParameterNames() {
        return new Vector<>(params.keySet()).elements();
    }

    @Override
    public String getParameter(String name) {
        String[] values = params.get(name);
        if (values == null || values.length == 0) {
            return null;
        }
        return values[0];
    }

    @Override
    public String[] getParameterValues(String name) {
        String[] values = params.get(name);
        if (values == null || values.length == 0) {
            return null;
        }
        return values;
    }

    @Override
    public BufferedReader getReader() throws IOException {
        return new BufferedReader(new InputStreamReader(getInputStream()));
    }

    @Override
    public ServletInputStream getInputStream() throws IOException {

        final ByteArrayInputStream inputStream = new ByteArrayInputStream(body);

        return new ServletInputStream() {
            @Override
            public int read() throws IOException {
                return inputStream.read();
            }

            @Override
            public boolean isFinished() {
                return false;
            }

            @Override
            public boolean isReady() {
                return false;
            }

            @Override
            public void setReadListener(ReadListener readListener) {
            }
        };
    }

    /**
     * 自定义替换参数（包含get request paramter和post request body）
     */
    public void customReplace() {
        String groupIdKey = "groupId";
        String projectIdKey = "projectId";

        //自动填充url上的groupId
        if (!params.isEmpty()) {


            //URL参数上有groupId、projectId，但groupId没有值
            if (params.containsKey(groupIdKey) && params.containsKey(projectIdKey)) {
                String[] groupIdArray = params.get(groupIdKey);
                String[] projectIdArray = params.get(projectIdKey);

                if (StrUtil.isEmpty(groupIdArray[0]) && StrUtil.isNotEmpty(projectIdArray[0])) {
                    String groupId = getGroupIdByProjectId(Long.valueOf(projectIdArray[0]));
                    params.put(groupIdKey, new String[]{groupId});
                }
            }
        }

        if (body.length == 0) {
            return;
        }

        //自动填充body中的groupId
        String bodyStr = StrUtil.str(body, StandardCharsets.UTF_8);
        Object parse = JSON.parse(bodyStr);
        if (parse instanceof JSONArray) {

        } else if (parse instanceof JSONObject) {
            JSONObject jsonObject = JSONObject.parseObject(bodyStr);
            if (jsonObject != null) {
                if (jsonObject.containsKey(groupIdKey) && jsonObject.containsKey(projectIdKey)) {
                    Object groupIdObj = jsonObject.get(groupIdKey);
                    Object projectObj = jsonObject.get(projectIdKey);
                    if ((groupIdObj == null || StrUtil.EMPTY.equals(groupIdObj)) && projectObj != null && !StrUtil.EMPTY.equals(projectObj)) {
                        String groupId = getGroupIdByProjectId(Long.valueOf(projectObj.toString()));
                        jsonObject.put(groupIdKey, groupId);
                        body = jsonObject.toJSONString().getBytes(StandardCharsets.UTF_8);
                    }
                }
            }
        }
    }

    /**
     * 获取请求Body
     *
     * @param request request
     * @return String
     */
    public String getBodyString(final ServletRequest request) {
        try {
            return inputStream2String(request.getInputStream());
        } catch (IOException e) {
            LOGGER.error("", e);
            throw new RuntimeException(e);
        }
    }

    /**
     * 获取请求Body
     *
     * @return String
     */
    public String getBodyString() {
        final InputStream inputStream = new ByteArrayInputStream(body);

        return inputStream2String(inputStream);
    }

    /**
     * 将inputStream里的数据读取出来并转换成字符串
     *
     * @param inputStream inputStream
     * @return String
     */
    private String inputStream2String(InputStream inputStream) {
        StringBuilder sb = new StringBuilder();
        BufferedReader reader = null;

        try {
            reader = new BufferedReader(new InputStreamReader(inputStream, Charset.defaultCharset()));
            String line;
            while ((line = reader.readLine()) != null) {
                sb.append(line);
            }
        } catch (IOException e) {
            LOGGER.error("", e);
            throw new RuntimeException(e);
        } finally {
            if (reader != null) {
                try {
                    reader.close();
                } catch (IOException e) {
                    LOGGER.error("", e);
                }
            }
        }

        return sb.toString();
    }

    private String getGroupIdByProjectId(Long projectId) {
        ProjectDataService projectService = SpringContextUtil.getBean(ProjectDataService.class);
        Project project = projectService.getById(projectId);
        return project == null ? "" : project.getGroupId().toString();
    }
}
