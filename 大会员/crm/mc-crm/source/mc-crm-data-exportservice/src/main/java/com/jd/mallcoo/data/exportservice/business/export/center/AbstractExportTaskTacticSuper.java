package com.jd.mallcoo.data.exportservice.business.export.center;

import cn.hutool.core.util.RandomUtil;
import cn.hutool.core.util.StrUtil;
import cn.hutool.core.util.ZipUtil;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.write.builder.ExcelWriterSheetBuilder;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.alibaba.excel.write.metadata.fill.FillConfig;
import com.jd.mallcoo.crm.common.utils.FileUtil;
import com.jd.mallcoo.crm.enums.CommonEnum;
import com.jd.mallcoo.crm.enums.FieldTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.CascaderConverter;
import com.jd.mallcoo.crm.mp.export.converters.MultiSelectConverter;
import com.jd.mallcoo.crm.mp.export.converters.RegionConverter;
import com.jd.mallcoo.crm.mp.export.converters.SingleSelectConverter;
import com.jd.mallcoo.crm.mp.repository.UserInfoFieldSettingRepository;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.UserInfoFieldSetting;
import com.jd.mallcoo.data.exportservice.config.UploadConfig;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.InputStream;
import java.lang.reflect.Field;
import java.lang.reflect.InvocationHandler;
import java.lang.reflect.Proxy;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;

@Component
public abstract class AbstractExportTaskTacticSuper {

    @Resource
    private UserInfoFieldSettingRepository userInfoFieldSettingRepository;

    @Value("${crm.filepath}")
    private String dirFilepath;

    @Autowired
    private UploadUtil uploadUtil;

    @Autowired
    private UploadConfig uploadConfig;

    /**
     * 是否使用OSS文件存储
     */
    @Value("${useOss:false}")
    private boolean useOss;

    @Value("${cloud.deploy:false}")
    private boolean cloud;

    protected volatile Integer writeCount = 50000;

    private Logger logger = LoggerFactory.getLogger(AbstractExportTaskTacticSuper.class);

    protected abstract void handling(ExportTask task);

    protected String getFilePath(String taskName) {
        String timeString = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        int randomInt = RandomUtil.randomInt(1000, 9999);
        String filePath = String.format("temp/%s%s%s", taskName, timeString, randomInt);
        return filePath;
    }

    protected String getFileName(int fileNum, String filePath, String taskName) {
        File file = new File(this.dirFilepath, filePath);
        if (!file.exists()) {
            file.mkdirs();
        }
        String fileName = String.format("%s/%s-[%s].xlsx", file.getAbsolutePath(), taskName, fileNum);
        return fileName;
    }

    protected ExcelWriter getExcelWriter(String fileName, Class<?> classtype) {
        return EasyExcel.write(fileName, classtype).build();
    }

    protected ExcelWriter getExcelWriter(String fileName) {
        return EasyExcel.write(fileName).build();
    }

    protected WriteSheet getWriteSheet() {
        return EasyExcel.writerSheet("sheet1").build();
    }

    protected WriteSheet getWriteSheet(Class<?> classType) {
        return EasyExcel.writerSheet("sheet1").head(classType).build();
    }

    protected WriteSheet getWriteSheet(List<List<String>> headers, List<Converter> converters) {
        ExcelWriterSheetBuilder builder = EasyExcel.writerSheet("sheet1").head(headers);
        if (!CollectionUtils.isEmpty(converters)) {
            converters.forEach(converter -> builder.registerConverter(converter));
        }
        return builder.build();
    }

    protected <T> void SaveFile(List<T> list, int fileNum, String filePath, String taskName, Class<?> classtype) throws FileNotFoundException {
        SaveFile(list, "sheet1", fileNum, filePath, taskName, classtype);
    }

    protected <T> void SaveFile(List<T> list, String sheetName, int fileNum, String filePath, String taskName, Class<?> classtype) throws FileNotFoundException {
        // 创建临时文件夹
        //File tempPath = new File(ResourceUtils.getURL("classpath:").getPath());
        //File tempPath = new File(this.dirFilepath);
        //var path = URLDecoder.decode(tempPath.getPath(), StandardCharsets.UTF_8);
        File file = new File(this.dirFilepath, filePath);
        if (!file.exists()) {
            file.mkdirs();
        }
        String fileName = String.format("%s/%s-[%s].xlsx", file.getAbsolutePath(), taskName, fileNum);

        if (classtype == null) {
            EasyExcel.write(fileName).sheet(sheetName).doWrite(list);
        } else {
            EasyExcel.write(fileName, classtype).sheet(sheetName).doWrite(list);
        }
    }

    public void saveMultiSheet(Map<String, List<List<Object>>> dataMap, String filePath, String taskName) {
        File file = new File(this.dirFilepath, filePath);
        if (!file.exists()) {
            file.mkdirs();
        }
        String fileName = String.format("%s/%s-[%s].xlsx", file.getAbsolutePath(), taskName, 1);

        ExcelWriter excelWriter = EasyExcel.write(fileName).build();
        dataMap.forEach((sheetName, list) -> {
            WriteSheet writeSheet = EasyExcel.writerSheet(sheetName).build();
            excelWriter.write(list, writeSheet);
        });
        excelWriter.finish();
    }

    /**
     * 填充模板
     *
     * @param list                数据源
     * @param sheetName           sheetName
     * @param templateInputStream 模板inputStream
     * @param map                 特殊的填充字段
     * @param fileNum             文件数量
     * @param filePath            文件路径
     * @param taskName            任务名称
     * @param <T>
     */
    protected <T> void fill(List<T> list, String sheetName, InputStream templateInputStream, Map<String, Object> map, int fileNum, String filePath, String taskName) {
        File file = new File(this.dirFilepath, filePath);
        if (!file.exists()) {
            file.mkdirs();
        }
        String fileName = String.format("%s/%s-[%s].xlsx", file.getAbsolutePath(), taskName, fileNum);

        ExcelWriter excelWriter = EasyExcel.write(fileName).withTemplate(templateInputStream).build();
        WriteSheet writeSheet = EasyExcel.writerSheet(sheetName).build();

        FillConfig fillConfig = FillConfig.builder().forceNewRow(Boolean.FALSE).build();
        excelWriter.fill(list, fillConfig, writeSheet);
        excelWriter.fill(map, writeSheet);
        excelWriter.finish();
    }

    protected <T> void fill(Map<String, Object> dataMap, InputStream templateInputStream, Map<String, Object> fillMap, int fileNum, String filePath, String taskName) {
        if (dataMap == null || dataMap.size() == 0) {
            return;
        }

        File file = new File(this.dirFilepath, filePath);
        if (!file.exists()) {
            file.mkdirs();
        }
        String fileName = String.format("%s/%s-[%s].xlsx", file.getAbsolutePath(), taskName, fileNum);

        ExcelWriter excelWriter = EasyExcel.write(fileName).withTemplate(templateInputStream).build();

        dataMap.forEach((sheetName, data) -> {
            WriteSheet writeSheet = EasyExcel.writerSheet(sheetName).build();
            FillConfig fillConfig = FillConfig.builder().forceNewRow(Boolean.FALSE).build();
            excelWriter.fill(data, fillConfig, writeSheet);
            excelWriter.fill(fillMap, writeSheet);
        });
        excelWriter.finish();
    }

    public String FileZip(String filePath) throws FileNotFoundException {
        String zipUrl;
        File file = new File(this.dirFilepath, filePath);
        if (file.exists()) {
            ZipUtil.zip(file.getPath());
            zipUrl = filePath + ".zip";
            //　删除临时excel文件
            FileUtil.deleteDir(file);

            //使用本地磁盘存储文件
            if (!useOss) {
                return zipUrl;
            }

            String fullZipFilePath = dirFilepath + "/" + zipUrl;
            FileRes fileRes;
            try {
                fileRes = uploadUtil.uploadFile(uploadConfig.getUrl(), uploadConfig.getFolder(), fullZipFilePath, AuthTypeEnum.SECRET);
                return fileRes.getFullPath();
            } catch (Exception e) {
                logger.error("uploadFile exception.", e);
            } finally {
                cn.hutool.core.io.FileUtil.del(fullZipFilePath);
            }
        }

        return StrUtil.EMPTY;

    }

    /**
     * 重写ExcelProperty注释的value值
     *
     * @param groupId
     * @param clazz
     * @return
     */
    protected Class<?> rebuildExcelPropertyValue(long groupId, Class<?> clazz) {
        try {
            List<UserInfoFieldSetting> userInfoFieldSettings = userInfoFieldSettingRepository.getListByGroupId(groupId);

            List<Field> fields = new ArrayList<>();
            Class tempClazz = clazz;
            while (tempClazz != null) {
                fields.addAll(new ArrayList<>(Arrays.asList(tempClazz.getDeclaredFields())));
                tempClazz = tempClazz.getSuperclass();
            }

            for (Field field : fields) {
                if (field.isAnnotationPresent(ExcelIgnore.class)) {
                    continue;
                }

                ExcelProperty annotation = field.getAnnotation(ExcelProperty.class);
                if (annotation != null) {
                    UserInfoFieldSetting setting = userInfoFieldSettings.stream()
                            .filter(t -> t.getCodeName().equals(field.getName()))
                            .findFirst().orElse(null);
                    if (setting != null) {
                        InvocationHandler ih = Proxy.getInvocationHandler(annotation);
                        Field annotationField = ih.getClass().getDeclaredField("memberValues");
                        annotationField.setAccessible(true);
                        Map memberValues = (Map) annotationField.get(ih);
                        String[] newValues = new String[1];
                        newValues[0] = setting.getDisplayName();
                        memberValues.put("value", newValues);

                        buildConverter(setting.getFieldType(), memberValues);
                    }
                }
            }

        } catch (NoSuchFieldException e) {
            logger.error("rebuildExcelPropertyValue 异常", e);
        } catch (IllegalAccessException e) {
            logger.error("rebuildExcelPropertyValue 异常", e);
        }

        return clazz;
    }

    /**
     * 构建自定论转换器
     *
     * @param fieldType
     * @param memberValues
     */
    private void buildConverter(int fieldType, Map memberValues) {
        String converterString = "converter";

        try {
            FieldTypeEnum fieldTypeEnum = CommonEnum.getEnum(fieldType, FieldTypeEnum.class);

            switch (fieldTypeEnum) {
                case SELECT:
                    memberValues.put(converterString, SingleSelectConverter.class);
                    break;
                case SELECT_MULTI:
                    memberValues.put(converterString, MultiSelectConverter.class);
                    break;
                case REGION:
                    memberValues.put(converterString, RegionConverter.class);
                    break;
                case CASCADER:
                    memberValues.put(converterString, CascaderConverter.class);
                    break;
                default:
                    break;
            }
        } catch (Exception e) {
            logger.error("buildConverter 异常", e);
        }
    }
}