package com.jd.mallcoo.track.test;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.track.common.json.JSONObjectUtil;
import com.jd.mallcoo.track.service.mapper.Rule;
import org.apache.commons.lang3.tuple.Pair;
import org.junit.jupiter.api.Test;
import org.springframework.core.io.ClassPathResource;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.nio.charset.StandardCharsets;
import java.util.HashMap;
import java.util.stream.Collectors;

public class JsonFlattenTest {

    @Test
    void sensorsDataParse() {
        var jsonString = "{\"identities\":{\"$identity_cookie_id\":\"18fe6f893eacd-0de2da6cdc88408-1a525637-2073600-18fe6f893eb67c\",\"$identity_anonymous_id\":\"18fe6f893eacd-0de2da6cdc88408-1a525637-2073600-18fe6f893eb67c\"},\"distinct_id\":\"18fe6f893eacd-0de2da6cdc88408-1a525637-2073600-18fe6f893eb67c\",\"lib\":{\"$lib\":\"js\",\"$lib_method\":\"code\",\"$lib_version\":\"1.26.12\"},\"properties\":{\"$timezone_offset\":-480,\"$screen_height\":1080,\"$screen_width\":1920,\"$viewport_height\":387,\"$viewport_width\":1920,\"$lib\":\"js\",\"$lib_version\":\"1.26.12\",\"$latest_traffic_source_type\":\"直接流量\",\"$latest_search_keyword\":\"未取到值_直接打开\",\"$latest_referrer\":\"\",\"$referrer\":\"https://f.mbp.mallcoo.cn:9528/a/mbp/monitor/node\",\"$url\":\"https://f.mbp.mallcoo.cn:9528/a/mbp/monitor/node\",\"$url_path\":\"/a/mbp/monitor/node\",\"$title\":\"节点监控 - 猫酷研发平台\",\"$is_first_day\":false,\"$is_first_time\":false,\"$referrer_host\":\"f.mbp.mallcoo.cn\"},\"anonymous_id\":\"18fe6f893eacd-0de2da6cdc88408-1a525637-2073600-18fe6f893eb67c\",\"type\":\"track\",\"event\":\"$pageview\",\"time\":1718256472364,\"_track_id\":387342365,\"_flush_time\":1718256472365}";
        var jsonObject = JSON.parseObject(jsonString);
        var flattenedJson = JSONObjectUtil.flatten(jsonObject);

        System.out.println(flattenedJson.toJSONString());
    }

    @Test
    void sensorsRuleParse() throws IOException {
        var ruleResource = "sensorsdata.json";
        var reader = new BufferedReader(new InputStreamReader(new ClassPathResource(ruleResource).getInputStream(), StandardCharsets.UTF_8));
        var rawValue = reader.lines().collect(Collectors.joining());
        var rules = JsonUtil.json2List(rawValue, Rule.class);
        /* value=null时map在merge时会报错
         var mappedItems = rules.stream().map(x -> Pair.of(x.getTo(), null)).collect(Collectors.toMap(
                 Pair::getLeft,
                 Pair::getRight,
                 (existing, replacement) -> existing
         ));
        */

        var mappedItems = rules.stream().map(x -> Pair.of(x.getTo(), null)).collect(
                HashMap::new,
                (map, pair) -> map.put(pair.getLeft(), pair.getRight()),
                HashMap::putAll
        );
    }
}
