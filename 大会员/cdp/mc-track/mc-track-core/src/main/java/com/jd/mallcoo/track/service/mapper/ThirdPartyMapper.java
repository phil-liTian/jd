package com.jd.mallcoo.track.service.mapper;

import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.track.common.json.JSONObjectUtil;
import com.jd.mallcoo.track.service.mapper.Rule;
import com.jd.mallcoo.track.service.mapper.RuleCase;
import com.jd.mallcoo.track.service.mapper.RuleCondition;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.tuple.Pair;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.core.env.Environment;
import org.springframework.core.io.ClassPathResource;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;
import org.springframework.util.DigestUtils;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.nio.charset.StandardCharsets;
import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.concurrent.ConcurrentHashMap;
import java.util.stream.Collectors;

/**
 * 第三方数据映射器，负责根据规则配置文件转换第三方埋点数据。
 * <p>支持 JSON 数组和对象的转换，包括字段映射、条件判断、函数执行等功能。</p>
 */
@Component
public class ThirdPartyMapper {

    /**
     * 日志记录器
     */
    private final Logger logger = LoggerFactory.getLogger(ThirdPartyMapper.class);

    /**
     * Spring 环境配置
     */
    private final Environment environment;

    /**
     * 规则缓存，按规则资源名称分组存储
     */
    private final Map<String, List<Rule>> rulesMap = new ConcurrentHashMap<>();

    /**
     * 构造函数
     *
     * @param environment Spring 环境配置
     */
    public ThirdPartyMapper(Environment environment) {
        this.environment = environment;
    }

    /**
     * 根据规则配置文件转化 JSON 数组
     *
     * @param jsonArray    JSON 数据体
     * @param ruleResource 规则配置文件，.json 会自动拼接
     * @return 转化后的 JSON 数据体
     */
    public JSONArray mapJSONArray(JSONArray jsonArray, String ruleResource) {
        var mappedObjects = jsonArray.stream().map(jsonObject -> {
            try {
                return mapJSONObject((JSONObject) jsonObject, ruleResource);
            } catch (Exception e) {
                logger.warn(String.format("第三方埋点解析失败，mapJSONArray 无法转化 JSON，jsonObject：\n%s", jsonObject), e);
                return null;
            }
        }).collect(Collectors.toList());

        var mappedArray = new JSONArray();
        mappedArray.addAll(mappedObjects);
        return mappedArray;
    }

    /**
     * 根据规则配置文件转化 JSON 对象
     *
     * @param jsonObject   JSON 数据体
     * @param ruleResource 规则配置文件，.json 会自动拼接
     * @return 转化后的 JSON 数据体
     * @throws IOException IO 异常
     */
    public JSONObject mapJSONObject(JSONObject jsonObject, String ruleResource) throws IOException {
        var rules = getRules(ruleResource + ".json");
        var flattenObject = JSONObjectUtil.flatten(jsonObject);
        var mappedJson = new JSONObject();
        var mappedItems = rules.stream().filter(x -> isMatch(flattenObject, x))
                .map(x -> {
                    // 处理特殊格式（环境变量）的 to 值，如 $env.login_id
                    var processedTo = processEnvProperty(ruleResource, x.getTo());
                    return Pair.of(processedTo, evalRule(flattenObject, x));
                }).collect(
                        HashMap<String, Object>::new,
                        (map, pair) -> map.put(pair.getLeft(), pair.getRight()),
                        HashMap::putAll
                );
        mappedJson.putAll(mappedItems);
        if (mappedJson.containsKey("mark")) {
            var appId = mappedJson.containsKey("app_id") ? mappedJson.getString("app_id") : "";
            var pageHash = appId + mappedJson.getString("mark");
            mappedJson.put("page_hash", DigestUtils.md5DigestAsHex(pageHash.getBytes(StandardCharsets.UTF_8)));
        }

        mappedJson.put("origin", JSONObjectUtil.replaceKey(jsonObject, '$', '_').toJSONString());
        mappedJson.put("source", ruleResource);
        return mappedJson;
    }

    /**
     * 判断是否需要执行规则
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 是否需要执行
     */
    Boolean isMatch(JSONObject jsonObject, Rule rule) {
        if (CollectionUtils.isEmpty(rule.getConditions())) {
            return true;
        }

        return rule.getConditions().stream().allMatch(x -> x.getValues().contains(jsonObject.getString(x.getField())));
    }

    /**
     * 获取规则配置
     *
     * @param ruleResource 规则配置文件
     * @return 规则配置列表
     * @throws IOException IO 异常
     */
    List<Rule> getRules(String ruleResource) throws IOException {
        if (rulesMap.containsKey(ruleResource))
            return rulesMap.get(ruleResource);

        var reader = new BufferedReader(new InputStreamReader(new ClassPathResource(ruleResource).getInputStream(), StandardCharsets.UTF_8));
        var rawValue = reader.lines().collect(Collectors.joining());
        var rules = JsonUtil.json2List(rawValue, Rule.class);
        rulesMap.putIfAbsent(ruleResource, rules);

        return rules;
    }

    /**
     * 解析规则
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 规则执行结果
     */
    Object evalRule(JSONObject jsonObject, Rule rule) {
        if (rule.getFrom().stream().noneMatch(jsonObject::containsKey))
            return null;

        if (StringUtils.isNotBlank(rule.getFunction()))
            return evalFunc(jsonObject, rule);

        var key = rule.getFrom().stream().findFirst();
        return key.map(jsonObject::get).orElse(null);
    }

    /**
     * 处理特殊格式的配置值，如 $env.login_id
     *
     * @param ruleResource 规则配置文件名称，不带 .json 后缀
     * @param to           配置值
     * @return 处理后的值
     */
    private String processEnvProperty(String ruleResource, String to) {
        if (to == null || !to.startsWith("$env.")) {
            return to;
        }

        var propertyKey = String.format("%s.%s", ruleResource, StringUtils.removeStart(to, "$"));
        var propertyValue = environment.getProperty(propertyKey);
        return propertyValue == null ? to : propertyValue;
    }

    /**
     * 解析函数
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 函数执行结果
     */
    Object evalFunc(JSONObject jsonObject, Rule rule) {
        switch (rule.getFunction()) {
            case "MARK":
                return mark(jsonObject, rule);
            case "CONCAT":
                return concat(jsonObject, rule);
            case "TO_STRING":
                return toString(jsonObject, rule);
            case "CASE_WHEN":
                return caseWhen(jsonObject, rule);
            case "FROM_TIMESTAMP":
                return fromTimeStamp(jsonObject, rule);
        }

        throw new IllegalArgumentException(String.format("%s 函数解析异常", rule.getFunction()));
    }

    /**
     * 生成埋点标识，使用多个属性组合后进行 MD5 加密
     * <p>Web 端埋点需要处理 url，解析出 host 及 path，排除掉 query 部分</p>
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 加密后的内容
     */
    String mark(JSONObject jsonObject, Rule rule) {
        var urlProp = "properties.$url";
        var url = jsonObject.get(urlProp) != null ? jsonObject.get(urlProp).toString() : "";
        // var sortedUrl = UrlUtil.sortQuery(url);
        var sortedUrl = url;

        // 埋点标识移除协议，http:// https://
        sortedUrl = StringUtils.removeStart(sortedUrl, "http://");
        sortedUrl = StringUtils.removeStart(sortedUrl, "https://");

        var appIdProp = "properties.$app_id";
        var appId = rule.getFrom().contains(appIdProp) && jsonObject.get(appIdProp) != null ? jsonObject.get(appIdProp).toString() : "";
        if (StringUtils.isNotBlank(appId))
            sortedUrl = appId + "/" + sortedUrl;

        var items = rule.getFrom().stream()
                .filter(key -> !List.of(urlProp, appIdProp).contains(key))
                .map(key -> jsonObject.get(key) != null ? jsonObject.get(key).toString() : "")
                .collect(Collectors.toList());
        if (CollectionUtils.isEmpty(items))
            return sortedUrl;

        var positionHash = DigestUtils.md5DigestAsHex(String.join("_", items).getBytes(StandardCharsets.UTF_8));
        return sortedUrl + " $ " + positionHash;
    }

    /**
     * 时间戳转时间
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 时间格式为 yyyy-MM-dd HH:mm:ss
     */
    String fromTimeStamp(JSONObject jsonObject, Rule rule) {
        var timestamp = jsonObject.getLong(rule.getFrom().stream().findFirst().get());
        var dateTime = LocalDateTime.ofInstant(Instant.ofEpochMilli(timestamp), ZoneId.of("UTC+8"));
        var formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

        return dateTime.format(formatter);
    }

    /**
     * 转成字符串
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 转成后字符串
     */
    String toString(JSONObject jsonObject, Rule rule) {
        var value = jsonObject.get(rule.getFrom().stream().findFirst().get());
        return value != null ? value.toString() : null;
    }

    /**
     * 条件匹配
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 转成后字符串
     */
    Object caseWhen(JSONObject jsonObject, Rule rule) {
        var rawValue = jsonObject.getString(rule.getFrom().stream().findFirst().get());
        var fallback = rule.getCases().stream().filter(x -> StringUtils.isBlank(x.getWhen())).findFirst().get();
        var thenValue = rule.getCases().stream().filter(x -> Objects.equals(rawValue, x.getWhen())).findFirst();
        if (thenValue.isPresent())
            return thenValue.get().getThen();

        return fallback.get_else();
    }

    /**
     * 拼接字符串
     *
     * @param jsonObject JSON 数据体
     * @param rule       解析规则
     * @return 拼接后字符串
     */
    String concat(JSONObject jsonObject, Rule rule) {
        return rule.getFrom().stream()
                .map(x -> jsonObject.get(x) != null ? jsonObject.get(x).toString() : "")
                .collect(Collectors.joining("_"));
    }
}
