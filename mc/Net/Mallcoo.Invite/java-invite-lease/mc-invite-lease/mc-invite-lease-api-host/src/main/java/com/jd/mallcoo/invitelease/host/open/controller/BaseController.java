package com.jd.mallcoo.invitelease.host.open.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;

import java.io.ByteArrayOutputStream;
import java.net.URLEncoder;
import java.util.List;

public class BaseController {

    protected CMSUserDTO getCurrUser() {
        return AuthContextUtil.getCurrentUser();
    }


    public <T> ResponseEntity<byte[]> easyExcelExport(List<T> list, Class<T> clazz, String excelName)
            throws Exception {

        ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
        ExcelWriter excelWriter = EasyExcel.write(outputStream).build();
        WriteSheet writeSheet = EasyExcel.writerSheet("sheet1").head(clazz).build();
        excelWriter.write(list, writeSheet);
        excelWriter.finish();

        // 创建ResponseEntity<byte[]>对象
        HttpHeaders headers = new HttpHeaders();
        headers.add("Content-Type", "application/x-download");
        headers.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(excelName, "UTF-8"));
        if (outputStream != null) {
            byte[] bytes = outputStream.toByteArray();
            headers.add("Content-Length", String.valueOf(bytes.length));
            return new ResponseEntity<>(bytes, headers, HttpStatus.OK);
        } else {
            String string = "数据为空";
            headers.add("Content-Length", "0");
            return new ResponseEntity<>(string.getBytes(), headers, HttpStatus.OK);
        }
    }

}
