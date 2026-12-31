package com.jd.mallcoo.track.test;

import com.jd.mallcoo.track.common.web.UrlModel;
import com.jd.mallcoo.track.common.web.UrlUtil;
import org.junit.jupiter.api.Test;

import java.net.MalformedURLException;

import static org.junit.jupiter.api.Assertions.*;

public class UrlTest {

    @Test
    void hostPathParse() {
        var candidate = "https://www.domain.com/console/instance/list?_random_=1720180655164";
        var expect = "www.domain.com/console/instance/list";
        var result = UrlUtil.tryParseHostPath(candidate);
        assertEquals(expect, result);
    }

    @Test
    void hostPathParseReturnRawUrlWhenException() {
        var candidate = "htts://www.domain.com/console/instance/list?_random_=1720180655164";
        var result = UrlUtil.tryParseHostPath(candidate);
        assertEquals(candidate, result);
    }

    @Test
    void sortQuery() {
        var candidate = "http://example.com/page?b=1&a=2#section2";
        var expect = "http://example.com/page?a=2&b=1#section2";
        var result = UrlUtil.sortQuery(candidate);
        assertEquals(expect, result);
    }

    @Test
    void sortQueryReturnRawUrlWhenHasNoQuery() {
        var candidate = "http://example.com/page#section2";
        var result = UrlUtil.sortQuery(candidate);
        assertEquals(candidate, result);
    }

    @Test
    void sortQueryWhenQueryValueIsNotComplete() {
        var candidate = "http://example.com/page?b=1&a=2&x#section2";
        var expect = "http://example.com/page?a=2&b=1&x#section2";
        var result = UrlUtil.sortQuery(candidate);
        assertEquals(expect, result);
    }

    @Test
    void sortQueryWhenQueryKeyIsNotComplete() {
        var candidate = "http://example.com/page?b=1&a=2&#section2";
        var expect = "http://example.com/page?a=2&b=1#section2";
        var result = UrlUtil.sortQuery(candidate);
        assertEquals(expect, result);
    }

    @Test
    void sortQueryWhenOnlyPathIsCollect() {
        var candidate = "page?b=1&a=2#section2";
        var expect = "page?a=2&b=1#section2";
        var result = UrlUtil.sortQuery(candidate);
        assertEquals(expect, result);
    }

    @Test
    void sortQueryWhenParaHasFullUrlQuery() throws MalformedURLException {
        var candidate = "https://views/promotion/index/index?IsNew=true&t=1&mallId=10008&orderF=5&pageUrl=https://m-t.mallcoo.cn/a/hui/10008/promotion/index?t=1&orderF=5&IsNew=true";
        var urlModel = new UrlModel(candidate);
    }
}
