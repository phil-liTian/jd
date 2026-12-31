package com.jd.paas.custom.common.utils;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.alibaba.excel.ExcelWriter;
import com.jd.paas.custom.common.annotation.ExcelAttribute;
import com.jd.paas.custom.common.enums.CommonEnum;
import org.apache.commons.io.FileUtils;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.tuple.Pair;
import org.apache.poi.hssf.usermodel.HSSFCellStyle;
import org.apache.poi.hssf.usermodel.HSSFRichTextString;
import org.apache.poi.hssf.usermodel.HSSFWorkbook;
import org.apache.poi.ss.usermodel.*;
import org.apache.poi.ss.util.CellRangeAddress;
import org.apache.poi.xssf.usermodel.XSSFWorkbook;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.util.CollectionUtils;

import java.io.*;
import java.lang.reflect.Field;
import java.net.HttpURLConnection;
import java.net.URL;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.function.Consumer;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 17:39
 * @Desc excel辅助操作
 */
public class ExcelUtil {
    
    private static final Logger logger = LoggerFactory.getLogger(ExcelUtil.class);
    
    /**
     * 从URL同步读取Excel文件并解析为List<Map<String, Object>>
     *
     * @param excelUrl Excel文件URL
     * @return 解析结果列表
     */
    public static List<Map<String, Object>> readExcelFromUrl(String excelUrl) {
        if (StringUtils.isBlank(excelUrl)) {
            return Collections.emptyList();
        }
        
        try (InputStream inputStream = getInputStreamFromUrl(excelUrl)) {
            if (inputStream == null) {
                return Collections.emptyList();
            }
            
            List<Map<String, Object>> resultList = new ArrayList<>();
            EasyExcel.read(inputStream)
                    .registerReadListener(new AnalysisEventListener<Map<String, Object>>() {
                        @Override
                        public void invoke(Map<String, Object> data, AnalysisContext context) {
                            resultList.add(data);
                        }
                        
                        @Override
                        public void doAfterAllAnalysed(AnalysisContext context) {
                            logger.info("Excel解析完成，共解析{}条数据", resultList.size());
                        }
                    }).sheet().doRead();
            
            return resultList;
        } catch (Exception e) {
            logger.error("从URL读取Excel文件失败: {}", excelUrl, e);
            return Collections.emptyList();
        }
    }
    
    /**
     * 从URL异步读取Excel文件并解析为List<Map<String, Object>>
     *
     * @param excelUrl Excel文件URL
     * @param callback 回调函数，处理解析结果
     */
    public static void readExcelFromUrlAsync(String excelUrl, Consumer<List<Map<String, Object>>> callback) {
        if (StringUtils.isBlank(excelUrl) || callback == null) {
            return;
        }
        
        ExecutorService executor = Executors.newSingleThreadExecutor();
        CompletableFuture.supplyAsync(() -> readExcelFromUrl(excelUrl), executor)
                .thenAccept(callback)
                .exceptionally(ex -> {
                    logger.error("异步读取Excel文件失败: {}", excelUrl, ex);
                    return null;
                })
                .whenComplete((v, e) -> executor.shutdown());
    }
    
    /**
     * 从URL同步读取Excel文件并解析为指定类型的对象列表
     *
     * @param excelUrl Excel文件URL
     * @param clazz    目标类型
     * @param <T>      泛型参数
     * @return 解析结果列表
     */
    public static <T> List<T> readExcelFromUrl(String excelUrl, Class<T> clazz) {
        if (StringUtils.isBlank(excelUrl) || clazz == null) {
            return Collections.emptyList();
        }
        
        try (InputStream inputStream = getInputStreamFromUrl(excelUrl)) {
            if (inputStream == null) {
                return Collections.emptyList();
            }
            
            List<T> resultList = new ArrayList<>();
            EasyExcel.read(inputStream, clazz, new AnalysisEventListener<T>() {
                @Override
                public void invoke(T data, AnalysisContext context) {
                    resultList.add(data);
                }
                
                @Override
                public void doAfterAllAnalysed(AnalysisContext context) {
                    logger.info("Excel解析完成，共解析{}条数据", resultList.size());
                }
            }).sheet().doRead();
            
            return resultList;
        } catch (Exception e) {
            logger.error("从URL读取Excel文件失败: {}", excelUrl, e);
            return Collections.emptyList();
        }
    }
    
    /**
     * 从URL异步读取Excel文件并解析为指定类型的对象列表
     *
     * @param excelUrl Excel文件URL
     * @param clazz    目标类型
     * @param callback 回调函数，处理解析结果
     * @param <T>      泛型参数
     */
    public static <T> void readExcelFromUrlAsync(String excelUrl, Class<T> clazz, Consumer<List<T>> callback) {
        if (StringUtils.isBlank(excelUrl) || clazz == null || callback == null) {
            return;
        }
        
        ExecutorService executor = Executors.newSingleThreadExecutor();
        CompletableFuture.supplyAsync(() -> readExcelFromUrl(excelUrl, clazz), executor)
                .thenAccept(callback)
                .exceptionally(ex -> {
                    logger.error("异步读取Excel文件失败: {}", excelUrl, ex);
                    return null;
                })
                .whenComplete((v, e) -> executor.shutdown());
    }
    
    /**
     * 从URL读取Excel文件并解析指定sheet为指定类型的对象列表
     *
     * @param excelUrl  Excel文件URL
     * @param sheetNo   sheet索引，从0开始
     * @param clazz     目标类型
     * @param <T>       泛型参数
     * @return 解析结果列表
     */
    public static <T> List<T> readExcelFromUrl(String excelUrl, int sheetNo, Class<T> clazz) {
        if (StringUtils.isBlank(excelUrl) || clazz == null || sheetNo < 0) {
            return Collections.emptyList();
        }
        
        try (InputStream inputStream = getInputStreamFromUrl(excelUrl)) {
            if (inputStream == null) {
                return Collections.emptyList();
            }
            
            List<T> resultList = new ArrayList<>();
            EasyExcel.read(inputStream, clazz, new AnalysisEventListener<T>() {
                @Override
                public void invoke(T data, AnalysisContext context) {
                    resultList.add(data);
                }
                
                @Override
                public void doAfterAllAnalysed(AnalysisContext context) {
                    logger.info("Excel解析完成，共解析{}条数据", resultList.size());
                }
            }).sheet(sheetNo).doRead();
            
            return resultList;
        } catch (Exception e) {
            logger.error("从URL读取Excel文件失败: {}", excelUrl, e);
            return Collections.emptyList();
        }
    }
    
    /**
     * 从URL读取Excel文件并解析指定sheet名称为指定类型的对象列表
     *
     * @param excelUrl  Excel文件URL
     * @param sheetName sheet名称
     * @param clazz     目标类型
     * @param <T>       泛型参数
     * @return 解析结果列表
     */
    public static <T> List<T> readExcelFromUrl(String excelUrl, String sheetName, Class<T> clazz) {
        if (StringUtils.isBlank(excelUrl) || clazz == null || StringUtils.isBlank(sheetName)) {
            return Collections.emptyList();
        }
        
        try (InputStream inputStream = getInputStreamFromUrl(excelUrl)) {
            if (inputStream == null) {
                return Collections.emptyList();
            }
            
            List<T> resultList = new ArrayList<>();
            EasyExcel.read(inputStream, clazz, new AnalysisEventListener<T>() {
                @Override
                public void invoke(T data, AnalysisContext context) {
                    resultList.add(data);
                }
                
                @Override
                public void doAfterAllAnalysed(AnalysisContext context) {
                    logger.info("Excel解析完成，共解析{}条数据", resultList.size());
                }
            }).sheet(sheetName).doRead();
            
            return resultList;
        } catch (Exception e) {
            logger.error("从URL读取Excel文件失败: {}", excelUrl, e);
            return Collections.emptyList();
        }
    }
    
    /**
     * 从URL获取输入流
     *
     * @param urlString URL字符串
     * @return 输入流
     */
    private static InputStream getInputStreamFromUrl(String urlString) {
        try {
            if(urlString.contains("?"))
            {
                urlString = urlString+="&authType=3";
            }
            else{
                urlString = urlString+="?authType=3";
            }
            URL url = new URL(urlString);
            HttpURLConnection connection = (HttpURLConnection) url.openConnection();
            connection.setRequestMethod("GET");
            connection.setConnectTimeout(3000);
            connection.setReadTimeout(10000);
            connection.addRequestProperty("SSOCookie","ec051478-0f40-41fb-8377-6c013baba427");
            connection.connect();
            
            if (connection.getResponseCode() == HttpURLConnection.HTTP_OK) {
                return new BufferedInputStream(connection.getInputStream());
            } else {
                logger.error("获取URL内容失败，HTTP状态码: {}", connection.getResponseCode());
                return null;
            }
        } catch (IOException e) {
            logger.error("获取URL内容失败: {}", urlString, e);
            return null;
        }
    }
    /**
     * 分批写入数据到Excel文件
     *
     * @param filePath 输出文件路径
     * @param sheetName sheet名称
     * @param headClass 表头类
     * @param dataConsumer 数据消费者，用于分批提供数据
     * @param <T> 数据类型
     */
    public static <T> void writeExcel(String filePath, String sheetName, Class<T> headClass, Consumer<Consumer<List<T>>> dataConsumer) {
        ExcelWriter excelWriter = null;
        try {
            excelWriter = EasyExcel.write(filePath, headClass).build();
            WriteSheet writeSheet = EasyExcel.writerSheet(sheetName).build();
            
            final ExcelWriter finalExcelWriter = excelWriter;
            dataConsumer.accept(data -> {
                finalExcelWriter.write(data, writeSheet);
            });
        } finally {
            if (excelWriter != null) {
                excelWriter.finish();
            }
        }
    }


    public static  final  String XLSX="xlsx";
    public static  final  String XLS="xls";
    /**
     * 创建表格
     *
     * @param list
     * @param headers
     * @return
     */
    public static Workbook createWorkBook(List<List<Object>> list, List<String> headers, String fileType) {
        // 创建excel工作簿
        Workbook wb = new HSSFWorkbook();// 在内存中只保留100行记录,超过100就将之前的存储到磁盘里
        if(fileType.compareTo(XLSX) == 0){
            wb = new XSSFWorkbook();
        }
        // 创建第一个sheet（页），并命名
        Sheet sheet = wb.createSheet("sheet1");
        // 手动设置列宽。第一个参数表示要为第几列设；，第二个参数表示列的宽度，n为列高的像素数。
        for (int i = 0; i < headers.size(); i++) {
            sheet.setColumnWidth(i, (int) (35.7 * 150));
        }
        // 创建第一行
        Row row = sheet.createRow(0);
        var cellStyle = wb.createCellStyle();
        cellStyle.setAlignment(HorizontalAlignment.CENTER);
        //设置列名
        for (int i = 0; i < headers.size(); i++) {
            Cell cell = row.createCell(i);
            cell.setCellValue(headers.get(i));
            cell.setCellStyle(cellStyle);
        }
        //设置每行每列的值
        for (int i = 0; i < list.size(); i++) {
            // Row 行,Cell 方格 , Row 和 Cell 都是从0开始计数的
            // 创建一行，在页sheet上
            Row row1 = sheet.createRow(i + 1);
            var obj = list.get(i);
            // 在row行上创建一个方格
            for (int j = 0; j < obj.size(); j++) {
                Cell cell = row1.createCell(j);
                cell.setCellValue(list.get(i).get(j) == null ? "" : list.get(i).get(j).toString());
                cell.setCellStyle(cellStyle);
            }
        }
        return wb;
    }

    /**
     * 导出数据流
     *
     * @param list
     * @param headers
     * @return
     */
    public static InputStream Export(List<List<Object>> list, List<String> headers, String fileType) throws IOException {
        var workbook = createWorkBook(list, headers, fileType);
        ByteArrayOutputStream bos = new ByteArrayOutputStream();
        try {
            workbook.write(bos);
            byte[] bytes = bos.toByteArray();
            InputStream inputStream = new ByteArrayInputStream(bytes);
            return inputStream;
        } catch (IOException e) {
            throw e;
        } finally {
            bos.close();
        }
    }

    /**
     * 导出数据流
     *
     * @param list
     * @param clazz
     * @return
     */
    public static <T extends Object> InputStream Export(List<T> list, Class<T> clazz, String fileType) throws IOException {
        var excelData = createExcelData(list, clazz);
        return Export(excelData.getLeft(), excelData.getRight(), fileType);
    }

    /**
     * 导出数据流
     *
     * @param list
     * @param clazz
     * @return
     */
    public static <T extends Object> InputStream ExportV2(List<T> list, Class<T> clazz) throws IOException {
        var excelData = createExcelDataV2(list, clazz);
        return Export(excelData.getLeft(), excelData.getRight(), XLS);
    }

    /**
     * 创建表格参数
     *
     * @return
     */
    public static <T extends Object> Pair<List<List<Object>>, List<String>> createExcelData(List<T> list, Class<T> clazz) {
        List<List<Object>> listResult = new ArrayList<List<Object>>();

        List<Field> excelFields = getSortFields(clazz);

        List<String> headers = new ArrayList<>();
        //endregion
        for (var item : list) {
            List<Object> objectList = new ArrayList<>();
            for (var fie : excelFields) {
                var type = fie.getType();
                var excelAttribute = fie.getAnnotation(ExcelAttribute.class);
                if (headers.size() < excelFields.size()) {
                    headers.add(excelAttribute.headerName());
                }
                try {
                    fie.setAccessible(true);
                    var objValue = fie.get(item);
                    if (objValue == null) {
                        objectList.add(excelAttribute.defaultValue());
                        continue;
                    }
                    //时间
                    if (StringUtils.isNotBlank(excelAttribute.dateTimeFormatString()) && type == LocalDateTime.class) {
                        DateTimeFormatter sdf = DateTimeFormatter.ofPattern(excelAttribute.dateTimeFormatString());
                        objValue = sdf.format((LocalDateTime) objValue);
                    }
                    //枚举
                    if ((excelAttribute.enumValueType() == 1 || excelAttribute.enumValueType() == 2) && excelAttribute.enumClazz().isEnum()) {
                        var code = (int) objValue;
                        var myEnum = Arrays.stream(excelAttribute.enumClazz().getEnumConstants())
                                .filter(t -> t.getCode() == code).findFirst().orElseThrow();
                        if (excelAttribute.enumValueType() == 1) {
                            objValue = myEnum.getCode();
                        } else if (excelAttribute.enumValueType() == 2) {
                            objValue = myEnum.getDesc();
                        }
                    }
                    objectList.add(objValue);
                } catch (Exception e) {
                    objectList.add("");
                }
            }
            listResult.add(objectList);
        }
        return Pair.of(listResult, headers);
    }

    /**
     * 创建表格参数 当数据为空时 仍然导出请求头
     *
     * @return
     */
    public static <T extends Object> Pair<List<List<Object>>, List<String>> createExcelDataV2(List<T> list, Class<T> clazz) {
        List<List<Object>> listResult = new ArrayList<List<Object>>();

        List<Field> excelFields = getSortFields(clazz);

        List<String> headers = new ArrayList<>();
        if (CollectionUtils.isEmpty(list)) {
            //仍然导出请求头
            for (var fie : excelFields) {
                var excelAttribute = fie.getAnnotation(ExcelAttribute.class);
                if (headers.size() < excelFields.size()) {
                    headers.add(excelAttribute.headerName());
                }
            }
        }
        //endregion
        for (var item : list) {
            List<Object> objectList = new ArrayList<>();
            for (var fie : excelFields) {
                var type = fie.getType();
                var excelAttribute = fie.getAnnotation(ExcelAttribute.class);
                if (headers.size() < excelFields.size()) {
                    headers.add(excelAttribute.headerName());
                }
                try {
                    fie.setAccessible(true);
                    var objValue = fie.get(item);
                    if (objValue == null) {
                        objectList.add(excelAttribute.defaultValue());
                        continue;
                    }
                    //时间
                    if (StringUtils.isNotBlank(excelAttribute.dateTimeFormatString()) && type == LocalDateTime.class) {
                        DateTimeFormatter sdf = DateTimeFormatter.ofPattern(excelAttribute.dateTimeFormatString());
                        objValue = sdf.format((LocalDateTime) objValue);
                    }
                    //枚举
                    if ((excelAttribute.enumValueType() == 1 || excelAttribute.enumValueType() == 2) && excelAttribute.enumClazz().isEnum()) {
                        var code = (int) objValue;
                        var myEnum = Arrays.stream(excelAttribute.enumClazz().getEnumConstants())
                                .filter(t -> t.getCode() == code).findFirst().orElseThrow();
                        if (excelAttribute.enumValueType() == 1) {
                            objValue = myEnum.getCode();
                        } else if (excelAttribute.enumValueType() == 2) {
                            objValue = myEnum.getDesc();
                        }
                    }
                    objectList.add(objValue);
                } catch (Exception e) {
                    objectList.add("");
                }
            }
            listResult.add(objectList);
        }
        return Pair.of(listResult, headers);
    }

    /**
     * 获取排序之后的字段名称
     * @return
     */
    public static <T extends Object> List<Field> getSortFields(Class<T> clazz)
    {
        var field = clazz.getDeclaredFields();
        List<Field> excelFields = new ArrayList<>();
        //region 获取需要的字段
        if (field != null) {
            for (var fie : field) {
                var excelAttribute = fie.getAnnotation(ExcelAttribute.class);
                if (excelAttribute != null) {
                    excelFields.add(fie);
                }
            }
        }
        //endregion
        //region 排序
        Collections.sort(excelFields, new Comparator<Field>() {
            @Override
            public int compare(Field o1, Field o2) {
                var excelAttribute1 = o1.getAnnotation(ExcelAttribute.class);
                var excelAttribute2 = o2.getAnnotation(ExcelAttribute.class);
                return excelAttribute1.order() - excelAttribute2.order();
            }
        });
        return excelFields;
    }
    /**
     * 表格转化为List<object>
     */
    public static <T extends Object> List<Object> excelToObject(String path,String sheetName,int startIndex,Class<T> clazz) throws Exception {
        //region 获取文件后缀
        var lastIndex = path.lastIndexOf(".");
        if (lastIndex == -1) {
            throw new Exception("文件目录有误");
        }
        var fileExt = path.substring(lastIndex + 1);
        FileInputStream fis = new FileInputStream(new File(path));
        Workbook hb = null;
        if (fileExt.equals(XLS)) {
            hb = new HSSFWorkbook(fis);
        } else if (fileExt.equals(XLSX)) {
            hb = new XSSFWorkbook(fis);
        }
        Sheet sheet;
        if (StringUtils.isNotEmpty(sheetName)) {
            sheet = hb.getSheet(sheetName);
            if (sheet == null) {
                sheet = hb.getSheetAt(0);
            }
        } else {
            sheet = hb.getSheetAt(0);
        }
        //获取第一行
        int firstRow = sheet.getFirstRowNum();
        //获取最后一行
        int lastRow = sheet.getLastRowNum();
        if (startIndex > lastRow) {
            throw new Exception("该表格没有数据");
        }
        //endregion
        List<Field> excelFields = getSortFields(clazz);
        List<Object> result = new ArrayList<>();

        //循环行数依次获取列数
        for (int i = startIndex; i < lastRow + 1; i++) {
            //获取哪一行i
            Row row = sheet.getRow(i);
            if (row != null) {
                Object obj = clazz.getDeclaredConstructor().newInstance();
                //获取这一行的最后一列
                int lastCell = row.getLastCellNum();
                for (var fie : excelFields) {
                    fie.setAccessible(true);
                    var type = fie.getType();
                    var excelAttribute = fie.getAnnotation(ExcelAttribute.class);
                    if (excelAttribute.order() > lastCell) {
                        throw new Exception("第" + i + "行没有第" + excelAttribute.order() + "列");
                    }
                    Cell cell = row.getCell(excelAttribute.order());
                    if (cell == null) {
                        continue;
                    }
                    String strValue = getCellValue(cell);
                    try {
                        //时间
                        if (StringUtils.isNotBlank(excelAttribute.dateTimeFormatString()) && type == LocalDateTime.class) {
                            fie.set(obj, LocalDateTime.parse(strValue, DateTimeFormatter.ofPattern(excelAttribute.dateTimeFormatString())));
                        }
                        if ((excelAttribute.enumValueType() == 1 || excelAttribute.enumValueType() == 2) && excelAttribute.enumClazz().isEnum()) {
                            CommonEnum myEnum = null;
                            if (excelAttribute.enumValueType() == 2) {
                                myEnum = Arrays.stream(excelAttribute.enumClazz().getEnumConstants())
                                        .filter(t -> t.getDesc().equals(strValue)).findFirst().orElseThrow();
                            }
                            if (excelAttribute.enumValueType() == 1) {
                                myEnum = Arrays.stream(excelAttribute.enumClazz().getEnumConstants())
                                        .filter(t -> t.getCode() == Integer.parseInt(strValue)).findFirst().orElseThrow();
                            }
                            if (myEnum != null) {
                                fie.set(obj, myEnum.getCode());
                            }
                        } else {
                            fie.set(obj, strValue);
                        }


                    } catch (Exception ex) {
                        throw new Exception("第" + i + "行解析失败:" + ex.getMessage());
                    }

                }
                result.add(obj);
            }
        }
        return result;
    }

    /**
     * 获取cell的值
     * @return
     */
    private static String getCellValue(Cell cell) {
        var cellType = cell.getCellTypeEnum();
        if (cellType == CellType.NUMERIC) {
            DataFormatter dataFormatter = new DataFormatter();
            dataFormatter.addFormat("###########", null);
            return dataFormatter.formatCellValue(cell);
        } else {
            return cell.toString();
        }
    }





    public static InputStream ExportV3(List<CellMeta> data) throws IOException {
        var book = cellMetaToWorkBook(data, "");
        return workBooKAsStream(book);
    }

    public static InputStream workBooKAsStream(Workbook workbook) throws IOException {
        ByteArrayOutputStream bos = new ByteArrayOutputStream();
        try {
            workbook.write(bos);
            byte[] bytes = bos.toByteArray();
            InputStream inputStream = new ByteArrayInputStream(bytes);
            return inputStream;
        } catch (IOException e) {
            throw e;
        } finally {
            bos.close();
        }
    }

    public static Workbook cellMetaToWorkBook(List<CellMeta> data, String sheetName) {
        if (StringUtils.isEmpty(sheetName)) {
            sheetName = "sheet1";
        }
        // 创建excel工作簿
        HSSFWorkbook wb = new HSSFWorkbook();// 在内存中只保留100行记录,超过100就将之前的存储到磁盘里
        // 创建第一个sheet（页），并命名
        Sheet sheet = wb.createSheet(sheetName);
        HSSFCellStyle cellStyle = wb.createCellStyle();
        cellStyle.setAlignment(HorizontalAlignment.CENTER);
        cellStyle.setWrapText(true);
        var l = data.stream().map(CellMeta::getY).max((x, y) -> x.compareTo(y)).get();


        for (int i = 0; i <= l; i++) {
            sheet.setColumnWidth(i, (int) (35.7 * 150));
        }
        Map<Integer,Short> collwidth=new HashMap<Integer, Short>();
        for (var item : data) {
            if(item.getCellRange()!=null){
                //合并单元格
                var cell_rang= new CellRangeAddress(item.getX(),item.getX()+item.getCellRange().getRowCount(),item.getY(),item.getY()+item.getCellRange().getColCount());
                sheet.addMergedRegion(cell_rang);
            }
            var row = sheet.getRow(item.getX());
            if (row == null) {
                row = sheet.createRow(item.getX());
            }

            if(item.getHeight()>0){
                row.setHeight(item.getHeight());
            }
            var cell = row.getCell(item.getY());
            if (cell == null) {
                cell = row.createCell(item.getY());
            }
            if(item.getWitht()>0) {
                if (!collwidth.containsKey(item.getY()) || collwidth.get(item.getY()) < item.getWitht()) {
                    sheet.setColumnWidth(item.getY(), item.getWitht());
                    collwidth.put(item.getY(), item.getWitht());
                }
            }
            if(item.getCellStyle()!=null) {
                //设置单元格样式
                CellStyle custom_style = wb.createCellStyle();
                cell = item.getCellStyle().setStyle(cell, custom_style);
            }else {
                cell.setCellStyle(cellStyle);
            }
            switch (item.getType()) {
                case 0:
                    cell.setCellValue((String) item.getValue());
                    break;
                case 1:
                    cell.setCellValue((Boolean) item.getValue());
                    break;
                case 2:
                    cell.setCellValue((Double) item.getValue());
                    break;
                // case 3:
                //     cell.setCellValue((Date) item.getValue());
                // break;
                case 4:
                    cell.setCellValue((Calendar) item.getValue());
                    break;
                case 5:
                    cell.setCellValue(new HSSFRichTextString(item.getValue() + ""));
                    break;
                default:
                    cell.setCellValue(item.getValue() + "");
            }
        }
        return wb;
    }

    public static <T extends Object> List<CellMeta> initCellMetas(List<T> list, Class<T> clazz){
        return initCellMetas(list,clazz,0);
    }
    public static <T extends Object> List<CellMeta> initCellMetas(List<T> list, Class<T> clazz,int indexRow) {
        var excelData = createExcelData(list, clazz);
        List<CellMeta> metaData = new ArrayList<>();
        int index_cell = 0, index_row = indexRow;
        for (var item : excelData.getRight()) {
            metaData.add(new CellMeta(index_row, index_cell++, item, 0));
        }
        index_row++;
        for (var item : excelData.getLeft()) {
            index_cell = 0;
            for (var subItem : item) {
                metaData.add(new CellMeta(index_row, index_cell++, subItem, rObjType(subItem)));
            }
            index_row++;
        }
        return metaData;
    }

    public static int rObjType(Object o) {
        var type = o.getClass();
        if (type.equals(String.class)) {
            return 0;
        }
        if (type.equals(boolean.class)) {
            return 1;
        }
        if (type.equals(double.class)) {
            return 2;
        }
        if (type.equals(Date.class)) {
            return 3;
        }
        if (type.equals(Calendar.class)) {
            return 4;
        }
        if (type.equals(RichTextString.class)) {
            return 5;
        }
        return 6;

    }

    public static  void createFile(String path, InputStream stream) throws IOException {
        File file = new File(path);
        if(file.exists())
            return;
        if(!file.getParentFile().exists()){
            file.getParentFile().mkdirs();
        }
        file.createNewFile();
        FileUtils.copyToFile(stream, file);
    }

}





