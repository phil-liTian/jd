package com.jd.mallcoo.crm.web.filter;

import cn.hutool.core.collection.ListUtil;
import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.crm.repository.UserRepository;
import com.jd.mallcoo.framework.utils.SpringContextUtil;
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
import java.util.*;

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
        try {
            String refIdKey = "userRefId";
            String userIdKey = "userId";

            //自动填充url上的groupId
            if (!params.isEmpty()) {
                //URL参数上有refId
                if (params.containsKey(refIdKey)) {
                    Long groupId = getGroupId(params);
                    if (groupId == null) {
                        LOGGER.error("customReplace 尝试将get参数userRefId转换成userId失败，未获取到groupId。");
                    }

                    String[] refIdArray = params.get(refIdKey);

                    if (StrUtil.isEmpty(refIdArray[0])) {
                        String userId = getUserIdByRefId(groupId, refIdArray[0]);
                        params.put(userIdKey, new String[]{userId});
                    }
                }
            }

            if (body.length == 0) {
                return;
            }

            String bodyStr = StrUtil.str(body, StandardCharsets.UTF_8);
            Object parse = JSON.parse(bodyStr);
            if (parse instanceof JSONArray) {

            } else if (parse instanceof JSONObject) {
                JSONObject jsonObject = JSONObject.parseObject(bodyStr);
                if (jsonObject != null) {
                    if (jsonObject.containsKey(refIdKey)) {
                        Object refIdObj = jsonObject.get(refIdKey);
                        Object userIdObj = jsonObject.get(userIdKey);

                        // userId 字段有值，则优先使用。
                        if (userIdObj != null && !"0".equals(userIdObj.toString())) {
                            return;
                        }

                        if (refIdObj != null && !StrUtil.EMPTY.equals(refIdObj)) {
                            String refIdStr = refIdObj.toString();
                            Long groupId = getGroupId(jsonObject);
                            String userId = getUserIdByRefId(groupId, refIdStr);

                            jsonObject.put(userIdKey, userId);
                            body = jsonObject.toJSONString().getBytes(StandardCharsets.UTF_8);
                        }
                    }
                }
            }
        } catch (Exception e) {
            LOGGER.error("refId转换userId异常", e);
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

    private String getUserIdByRefId(Long groupId, String refId) {
        UserRepository userRepo = SpringContextUtil.getBean(UserRepository.class);
        User user = userRepo.getUserByRefId(groupId, refId);
        return user == null ? "0" : String.valueOf(user.getId());
    }

    private Long getGroupId(Map<String, String[]> params) {
        List<String> groupIdKeyList = ListUtil.of("groupId", "groupID", "GroupId", "GroupID");
        for (String groupIdKey : groupIdKeyList) {
            if (params.containsKey(groupIdKey)) {
                String[] strings = params.get(groupIdKey);
                if (strings != null && strings.length >= 1) {
                    return Long.valueOf(strings[0]);
                }
            }
        }

        Long projectId = getProjectId(params);
        if (projectId != null) {
            ProjectRepository projectRepo = SpringContextUtil.getBean(ProjectRepository.class);
            Project project = projectRepo.getMallById(projectId);
            if (project != null) {
                return project.getGroupId();
            }
        }
        return null;
    }

    private Long getProjectId(Map<String, String[]> params) {
        List<String> projectIdKeyList = ListUtil.of("projectId", "projectID", "ProjectId", "ProjectID");
        for (String projectIdKey : projectIdKeyList) {
            if (params.containsKey(projectIdKey)) {
                String[] strings = params.get(projectIdKey);
                if (strings != null && strings.length >= 1) {
                    return Long.valueOf(strings[0]);
                }
            }
        }
        return null;
    }

    private Long getGroupId(JSONObject jsonObject) {
        List<String> groupIdKeyList = ListUtil.of("groupId", "groupID", "GroupId", "GroupID");
        for (String groupIdKey : groupIdKeyList) {
            if (jsonObject.containsKey(groupIdKey)) {
                Object obj = jsonObject.get(groupIdKey);
                if (obj != null) {
                    long groupId = Long.parseLong(obj.toString());
                    if (groupId > 0L) {
                        return groupId;
                    }
                }
            }
        }

        Long projectId = getProjectId(jsonObject);
        if (projectId != null) {
            ProjectRepository projectRepo = SpringContextUtil.getBean(ProjectRepository.class);
            Project project = projectRepo.getMallById(projectId);
            if (project != null) {
                return project.getGroupId();
            }
        }

        return null;
    }

    private Long getProjectId(JSONObject jsonObject) {
        List<String> projectIdKeyList = ListUtil.of("projectId", "projectID", "ProjectId", "ProjectID");
        for (String projectIdKey : projectIdKeyList) {
            if (jsonObject.containsKey(projectIdKey)) {
                Object obj = jsonObject.get(projectIdKey);
                if (obj != null) {
                    return Long.valueOf(obj.toString());
                }
            }
        }
        return null;
    }
}
