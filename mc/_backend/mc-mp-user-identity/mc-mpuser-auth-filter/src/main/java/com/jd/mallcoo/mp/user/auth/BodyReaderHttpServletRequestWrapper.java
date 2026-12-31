package com.jd.mallcoo.mp.user.auth;

import com.alibaba.fastjson.JSONObject;
import com.google.common.base.Strings;
import org.apache.commons.io.IOUtils;

import javax.servlet.ReadListener;
import javax.servlet.ServletInputStream;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletRequestWrapper;
import java.io.BufferedReader;
import java.io.ByteArrayInputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.nio.charset.Charset;
import java.util.Locale;

public class BodyReaderHttpServletRequestWrapper extends HttpServletRequestWrapper {

    private String bodyStr;
    private JSONObject jsonBody;

    public BodyReaderHttpServletRequestWrapper(HttpServletRequest request) throws IOException {
        super(request);
        bodyStr = new String(IOUtils.toByteArray(request.getInputStream()), Charset.forName("UTF-8"));
        jsonBody = JSONObject.parseObject(bodyStr.toLowerCase(Locale.ROOT));
    }

    @Override
    public String getParameter(String key) {
        var s = super.getParameter(key);
        if (Strings.isNullOrEmpty(s) && jsonBody != null) {
            var v = jsonBody.get(key.toLowerCase(Locale.ROOT));
            if (v != null) {
                s = v.toString();
            }
        }
        return s;
    }

    @Override
    public ServletInputStream getInputStream() throws IOException {
        final ByteArrayInputStream in = new ByteArrayInputStream(bodyStr.getBytes(Charset.forName("UTF-8")));
        return new ServletInputStream() {
            @Override
            public int read() {
                return in.read();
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

    @Override
    public BufferedReader getReader() throws IOException {
        return new BufferedReader(new InputStreamReader(this.getInputStream()));
    }
}
