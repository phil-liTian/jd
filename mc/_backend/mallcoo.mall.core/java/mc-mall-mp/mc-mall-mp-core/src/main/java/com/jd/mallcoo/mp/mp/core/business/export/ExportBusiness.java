package com.jd.mallcoo.mp.mp.core.business.export;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.BasicDataRepo;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.net.URLDecoder;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 导出业务服务
 * 对应C#: Mc.Mall.MP.Business.Export.ExportBusiness
 */
@Service
public class ExportBusiness {

    @Autowired
    private BasicDataRepo basicDataRepository;

    /**
     * 获取文件内容
     */
    public void getFileContent(HttpServletResponse response, String downloadUrl) {
        if (downloadUrl.startsWith("//")) {
            downloadUrl = "https:" + downloadUrl;
        }

        try {
            URL url = new URL(downloadUrl);
            
            if (url.getHost().contains("mallcoo")) {
                // 使用OSS下载
                // TODO: 实现OSS下载逻辑
            } else {
                String path = url.getPath();
                String fileName = path.substring(path.lastIndexOf("/") + 1);
                String type = fileName.substring(fileName.lastIndexOf("."));
                
                String alias = getQueryParameter(url.getQuery(), "alias");
                if (alias != null && !alias.isEmpty()) {
                    fileName = URLDecoder.decode(alias, "UTF-8");
                }
                
                HttpURLConnection connection = (HttpURLConnection) url.openConnection();
                connection.setRequestMethod("GET");
                connection.setDoInput(true);
                
                response.setContentType("application/octet-stream");
                response.setHeader("Content-Disposition", "attachment;filename=" + fileName);
                response.setHeader("Content-Length", String.valueOf(connection.getContentLength()));
                
                try (InputStream inputStream = connection.getInputStream()) {
                    inputStream.transferTo(response.getOutputStream());
                }
            }
        } catch (Exception e) {
            throw new RuntimeException("文件下载失败", e);
        }
    }

    /**
     * 获取导出Excel类型字典
     */
    public Map<Integer, String> getExportExcelTypeDict() {
        Map<Integer, String> dic = new HashMap<>();
        List<BasicData> list = basicDataRepository.getBasicDataList("19");

        if (list != null && !list.isEmpty()) {
            return list.stream()
                    .sorted(Comparator.comparingLong(BasicData::getSortNum))
                    .collect(Collectors.toMap(
                            it -> Integer.parseInt(it.getCode()),
                            BasicData::getName,
                            (existing, replacement) -> existing
                    ));
        }
        return dic;
    }

    private String getQueryParameter(String query, String param) {
        if (query == null || query.isEmpty()) {
            return null;
        }
        String[] pairs = query.split("&");
        for (String pair : pairs) {
            String[] keyValue = pair.split("=", 2);
            if (keyValue.length == 2 && keyValue[0].equals(param)) {
                return keyValue[1];
            }
        }
        return null;
    }
}
