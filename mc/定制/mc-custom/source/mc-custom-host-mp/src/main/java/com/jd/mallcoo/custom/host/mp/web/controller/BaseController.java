package com.jd.mallcoo.custom.host.mp.web.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mpcore.service.BaseServiceInterface;
import com.jd.mallcoo.custom.mpcore.utils.CellMeta;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.poi.util.IOUtils;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.util.StringUtils;

import java.io.ByteArrayOutputStream;
import java.net.URLEncoder;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Date;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

public class BaseController {

    protected CMSUserDTO getCurrUser() {
        return AuthContextUtil.getCurrentUser();
    }

    protected <T, RequestT extends ICustomValidate> BizResult<T> getResult(BaseServiceInterface<RequestT, T> fun,
                                                                           RequestT request) {

        // if (request == null) {
        //     throw new BizException(0, "参数错误");
        // }
        // var errmsg = request.validate();
        // if (!StrUtil.isEmpty(errmsg)) {
        //     throw new BizException(0, errmsg);
        // }
        var result = fun.result(request);
        return new BizResult<>(result);
    }

    protected <T, RequestT extends BasePageRequestV2> ResponseEntity<byte[]> export(BaseServiceInterface<RequestT, T> fun, RequestT request, String fileName) throws Exception {
        request.cancelPage();
        var result = (Pager<T>) fun.result(request);
        Class c = null;
        if (!result.getData().isEmpty()) {
            c = result.getData().get(0).getClass();
        }
        return exportV2(result.getData(), c, fileName);
    }

    public <T> ResponseEntity<byte[]> export(List<T> list, Class<T> clazz, String excelName)
            throws Exception {
        var steam = ExcelUtil.Export(list, clazz, ExcelUtil.XLS);
        HttpHeaders header = new HttpHeaders();
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = excelName.concat(format.format(new Date()));
        var name = fileSuffix.concat(".xls");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xls", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (StringUtils.hasText(contentType) ? contentType : "application/x-download"));
        if (steam != null && steam.available() != 0) {
            header.add("Content-Length", String.valueOf(steam.available()));
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            byte[] bs = IOUtils.toByteArray(steam);
            return new ResponseEntity<>(bs, header, HttpStatus.OK);
        } else {
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
    }

    public <T> ResponseEntity<byte[]> exportXLSX(List<T> list, Class<T> clazz, String excelName)
            throws Exception {
        var steam = ExcelUtil.Export(list, clazz, ExcelUtil.XLSX);
        HttpHeaders header = new HttpHeaders();
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = excelName.concat(format.format(new Date()));
        var name = fileSuffix.concat(".xlsx");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xlsx", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (StringUtils.hasText(contentType) ? contentType : "application/x-download"));
        if (steam != null && steam.available() != 0) {
            header.add("Content-Length", String.valueOf(steam.available()));
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            byte[] bs = IOUtils.toByteArray(steam);
            return new ResponseEntity<>(bs, header, HttpStatus.OK);
        } else {
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
    }

    public <T> ResponseEntity<byte[]> exportV2(List<T> list, Class<T> clazz, String excelName)
            throws Exception {
        var steam = ExcelUtil.ExportV2(list, clazz);
        HttpHeaders header = new HttpHeaders();
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = excelName.concat(format.format(new Date()));
        var name = fileSuffix.concat(".xlsx");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xlsx", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (StringUtils.hasText(contentType) ? contentType : "application/x-download"));
        if (steam != null && steam.available() != 0) {
            header.add("Content-Length", String.valueOf(steam.available()));
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            byte[] bs = IOUtils.toByteArray(steam);
            return new ResponseEntity<>(bs, header, HttpStatus.OK);
        } else {
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
    }

    protected ResponseEntity<byte[]> exportV3(List<CellMeta> data, String excelName) throws Exception {
        HttpHeaders header = new HttpHeaders();
        var steam = ExcelUtil.ExportV3(data);
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = excelName.concat(format.format(new Date()));
        // ExportV3 生成的是 HSSF(.xls) 二进制内容，文件名必须使用 .xls 后缀，
        // 否则新版 Excel 报“文件格式或文件扩展名无效”无法打开
        var name = fileSuffix.concat(".xls");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xls", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (StringUtils.hasText(contentType) ? contentType : "application/x-download"));
        if (steam != null && steam.available() != 0) {
            header.add("Content-Length", String.valueOf(steam.available()));
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            byte[] bs = IOUtils.toByteArray(steam);
            return new ResponseEntity<>(bs, header, HttpStatus.OK);
        } else {
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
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


    protected <T, RequestT extends BasePageRequestV2> ResponseEntity<byte[]> easyExcelexport(BaseServiceInterface<RequestT, T> fun, RequestT request, String fileName) throws Exception {
        request.cancelPage();
        var result = (com.jd.mallcoo.contract.Pager<T>) fun.result(request);
        Class c = null;
        if (!result.getData().isEmpty()) {
            c = result.getData().get(0).getClass();
        }
        ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
        ExcelWriter excelWriter = EasyExcel.write(outputStream).build();
        WriteSheet writeSheet = EasyExcel.writerSheet("sheet1").head(c).build();
        excelWriter.write(result.getData(), writeSheet);
        excelWriter.finish();
        fileName += LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        // 创建ResponseEntity<byte[]>对象
        HttpHeaders headers = new HttpHeaders();
        headers.add("Content-Type", "application/x-download");
        headers.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(fileName, "UTF-8"));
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
