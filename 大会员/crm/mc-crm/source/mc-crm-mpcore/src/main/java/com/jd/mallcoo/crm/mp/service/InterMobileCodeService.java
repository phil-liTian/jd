package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.mp.contract.response.dto.MenuBoxDTO;
import com.jd.mallcoo.crm.mp.repository.InterMobileCodeRepository;
import com.jd.mallcoo.crm.pojo.InterMobileCode;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.io.ClassPathResource;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.List;

/**
 * 国际手机号服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@Service
public class InterMobileCodeService {
    private final Logger logger = LoggerFactory.getLogger(InterMobileCodeService.class);

    @Resource
    private InterMobileCodeRepository interMobileCodeRep;

    @Value(value = "classpath:internationalMobileCode.json")
    private org.springframework.core.io.Resource internationMobileCodeData;

    /**
     * 查询所有的国际手机号code
     * @return
     */
    public List<InterMobileCode> getAll() {
        var list= interMobileCodeRep.getAll();

        if(list.size()==0){
            list=initInterMobileCode();
        }
        return list;
    }

    /**
     * 初始化所有的国际手机号
     * @return
     */
    public List<InterMobileCode> initInterMobileCode(){
        List<InterMobileCode> list=new ArrayList<>();

        try{
            String dataJson = readInterMobileCodeDataJson();
            list= JsonUtil.json2List(dataJson, InterMobileCode.class);

            interMobileCodeRep.clearAllData();
            interMobileCodeRep.saveBatch(list);
        }
        catch (Exception exception){
            logger.warn(exception.getMessage());
        }

        return list;
    }

    //读取json文件
   /* private String readInterMobileCodeDataJson() throws IOException {
        File file = internationMobileCodeData.getFile();
        StringBuilder sb = new StringBuilder();
        Files.readAllLines(Paths.get(file.getAbsolutePath()), StandardCharsets.UTF_8)
                .stream().forEach(p -> sb.append(p));
        return sb.toString();
    }*/

    private String readInterMobileCodeDataJson() throws IOException {
        ClassPathResource classPathResource = new ClassPathResource("internationalMobileCode.json");
        try (InputStream inputStream = classPathResource.getInputStream();
             BufferedReader reader = new BufferedReader(new InputStreamReader(inputStream, StandardCharsets.UTF_8))) {
            StringBuilder sb = new StringBuilder();
            String line;
            while ((line = reader.readLine()) != null) {
                sb.append(line);
            }
            return sb.toString();
        }
    }
}
