package com.jd.paas.custom.common.utils;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;
import com.alibaba.excel.write.style.column.LongestMatchColumnWidthStyleStrategy;
import com.jd.paas.custom.common.exception.BizException;
import org.apache.commons.lang3.StringUtils;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;

import java.io.*;
import java.net.URLEncoder;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.function.Consumer;
import java.util.function.Function;

public class EasyExcelUtils {
    /**
     * 日期格式化
     */
    private static final SimpleDateFormat DATE_FORMAT = new SimpleDateFormat("yyyyMMddHHmmss");
    
    /**
     * 默认一次性操作的最大行数
     */
    private static final int DEFAULT_MAX_ROW = 1000;

    /**
     * 一条条校验数据，达到指定条数后，若没有错误，将该批次数据保存；若校验有错，则清空集合重新往下读取。
     *
     * @param dataHandlerConsumer 数据处理器
     * @param maxRow              允许一次性保存数据的最大行数
     * @param <T>
     * @return
     */
    private static <T extends ImportValidate> AnalysisEventListener<T> getAnalysisEventListener2(Consumer<List<T>> dataHandlerConsumer, int maxRow) {
        return new AnalysisEventListener<T>() {
            private ArrayList<T> list = new ArrayList<>();

            @Override
            public void invoke(T t, AnalysisContext analysisContext) {
                Integer rowIndex = analysisContext.readRowHolder().getRowIndex();
                t.setRowIndex(rowIndex + 1);
                var msg = t.validate();
                if (StringUtils.isNotEmpty(msg)) {
                    throw new BizException(0, msg);
                }
                list.add(t);
                if (list.size() > maxRow) {
                    if (dataHandlerConsumer != null) {
                        dataHandlerConsumer.accept(list);
                    }
                    list.clear();
                }
            }

            @Override
            public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                if (list.isEmpty()) {
                    return;
                }

                // 执行数据操作
                if (dataHandlerConsumer != null) {
                    dataHandlerConsumer.accept(list);
                    list.clear();
                }
            }
        };
    }
    
    private static <T extends ImportValidate> AnalysisEventListener<T> getListener2(Consumer<List<T>> dataHandlerConsumer,  int maxRow) {
        return getAnalysisEventListener2(dataHandlerConsumer, maxRow);
    }
    
    private static <T extends ImportValidate> AnalysisEventListener<T> getListener2(Consumer<List<T>> dataHandlerConsumer) {
        return EasyExcelUtils.getListener2(dataHandlerConsumer,  DEFAULT_MAX_ROW);
    }
    
    public static <T extends ImportValidate> void handle2(InputStream inputStream, int sheetNo, int headRowNumber, Consumer<List<T>> dataHandler, Class<T> clazz) {
        AnalysisEventListener<T> listener = EasyExcelUtils.getListener2(dataHandler);
        EasyExcel.read(inputStream, clazz, listener).sheet(sheetNo).headRowNumber(headRowNumber).doRead();
    }

    /**
     * 导出Excel
     *
     * @param fileName 文件名
     * @param sheetName sheet名称
     * @param data 数据列表
     * @param clazz 数据类型
     * @param <T> 泛型
     * @return ResponseEntity
     * @throws IOException IO异常
     */
    public static <T> ResponseEntity<byte[]> exportExcel(String fileName, String sheetName, List<T> data, Class<T> clazz) throws IOException {
        // 添加时间戳到文件名
        String timestamp = DATE_FORMAT.format(new Date());
        String fullFileName = fileName + timestamp + ".xlsx";
        
        // 创建临时文件
        File tempFile = File.createTempFile("excel_export_", ".xlsx");
        
        // 写入数据到Excel文件
        EasyExcel.write(tempFile, clazz)
                .registerWriteHandler(new LongestMatchColumnWidthStyleStrategy())
                .sheet(sheetName)
                .doWrite(data);
        
        // 读取文件内容
        byte[] content = new byte[(int) tempFile.length()];
        try (FileInputStream fis = new FileInputStream(tempFile)) {
            fis.read(content);
        }
        
        // 删除临时文件
        tempFile.delete();
        
        // 设置HTTP响应头
        HttpHeaders headers = new HttpHeaders();
        headers.setContentType(MediaType.APPLICATION_OCTET_STREAM);
        String encodedFileName = URLEncoder.encode(fullFileName, "UTF-8").replaceAll("\\+", "%20");
        headers.setContentDispositionFormData("attachment", encodedFileName);
        
        return ResponseEntity.ok()
                .headers(headers)
                .body(content);
    }
}
