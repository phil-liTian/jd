package com.jd.mallcoo.custom.common.utils;

import cn.hutool.json.JSONObject;
import org.apache.commons.lang3.StringUtils;

import java.util.Arrays;
import java.util.List;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-08-11
 */
public class ExtendHelper {
    /**
     *获取json，或者xml节点的值
     * @param content
     * @param path
     * @return
     * @throws Exception
     */
    public static String getJsonXmlStringPath(String content, String path) throws Exception {
        try {
            var resultPath = "";
            if (path.contains("json|")) {
                List<String> t = Arrays.stream(path.replace("json|", "").split("\\.")).collect(Collectors.toList());
                JSONObject json=null;
                for (int i = 0; i < t.size(); i++) {
                    if (i == 0) {
                        if (t.get(i).contains("xml")) {
                            resultPath = getJsonXmlStringPath(content, t.get(i).replace("xml|", ""));
                            json = new JSONObject(resultPath);
                            if (json == null)
                            {
                                throw new Exception("");
                            }
                        }else{
                            json = new JSONObject(content);
                            if (json == null)
                            {
                                throw new Exception("");
                            }
                            resultPath = json.get(t.get(i)).toString();
                        }
                    }else{
                        json = new JSONObject(resultPath);
                        if (json == null)
                        {
                            throw new Exception("");
                        }
                        resultPath = json.get(t.get(i)).toString();
                    }
                }
            }else{
                if(path.contains("{0}"))
                {
                    var p = path.replace("{0}", ".*?");
                    Pattern pattern = Pattern.compile(p);
                    Matcher matcher = pattern.matcher(content);
                    for (int i = 0; i < path.length() - 2; i++)
                    {
                        if (path.charAt(i)== '{' && path.charAt(i + 1)== '0' && path.charAt(i + 2) == '}')
                        {
                            var head = path.substring(0, i);
                            var end = path.substring(i + 3);
                            var t = matcher.group().replace(head, "").replace(end, "");
                            return t;
                        }
                    }
                }else{
                    var tag = "<" + path + ">";
                    var tag1 = "</" + path + ">";
                    Pattern pattern = Pattern.compile(tag + ".*?" + tag1);
                    Matcher matcher = pattern.matcher(content);
                    resultPath = matcher.group().replace(tag, "").replace(tag1, "");
                    if (StringUtils.isEmpty(resultPath))
                    {
                        pattern = Pattern.compile(tag + "[\\w\\W]*" + tag1);
                        matcher = pattern.matcher(content);
                        resultPath = matcher.group().replace(tag, "").replace(tag1, "");
                    }
                    if (resultPath.contains("&"))
                    {
                        if (resultPath.contains("&quot;"))
                        {
                            resultPath = resultPath.replace("&quot;", "\"");
                        }
                        if (resultPath.contains("&apos;"))
                        {
                            resultPath = resultPath.replace("&apos;", "'");
                        }
                        if (resultPath.contains("&gt;"))
                        {
                            resultPath = resultPath.replace("&gt;", ">");
                        }
                        if (resultPath.contains("&lt;"))
                        {
                            resultPath = resultPath.replace("&lt;", "<");
                        }
                        if (resultPath.contains("&amp;"))
                        {
                            resultPath = resultPath.replace("&amp;", "&");
                        }
                    }
                }
            }
            return resultPath;
        }catch (Exception ex){
            throw ex;
        }
    }
}
