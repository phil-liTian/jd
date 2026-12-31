package com.jd.mallcoo.tuan.common.upload;

import cn.hutool.core.io.FileUtil;
import cn.hutool.core.io.IORuntimeException;
import cn.hutool.core.lang.Tuple;
import cn.hutool.core.util.RandomUtil;
import cn.hutool.core.util.ZipUtil;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.alibaba.excel.write.style.column.LongestMatchColumnWidthStyleStrategy;
import com.jd.mallcoo.tuan.common.enums.AuthTypeEnum;
import com.jd.mallcoo.tuan.common.exception.BizException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;
import org.springframework.web.multipart.MultipartFile;

import java.io.*;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.Charset;
import java.nio.file.Path;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 文件下载
 *
 * @author zhangzhiheng19
 */
@Service
public class FileService {

    @Value("${upload.url:#{null}}")
    private String uploadUrl;

    @Value("${upload.folder:#{null}}")
    private String uploadFolder;

    @Autowired
    private UploadUtil uploadUtil;

    private static final Logger logger = LoggerFactory.getLogger(FileService.class);

    public String generateExcel(List<?> list, Class<?> clazz, String fileNameDesc) {
        try {
            var tempDir = getTempDir(fileNameDesc);
            var fileName = getExcelFileName(1, tempDir, fileNameDesc);
            var excelWriter = getExcelWriter(fileName, clazz);
            var writeSheet = getWriteSheet();
            excelWriter.write(list, writeSheet);
            // 写excel完成
            excelWriter.finish();
            // 将生成的文件打包成zip压缩包
            var zipUrl = fileZip(tempDir);
            // 上传zip压缩包到oss
            var fileRes = uploadFileToOss(zipUrl);
            if (StringUtils.hasText(fileRes.getErr())) {
                throw new Exception(fileRes.getErr());
            }
            return fileRes.getFullPath();
        } catch (Exception e) {
            logger.error("生成excel失败", e);
            throw new BizException(e.getMessage());
        }
    }

    /**
     * 从远程http地址下载文件
     *
     * @param fileHttpUrl 文件http地址
     * @param fileName    生成的文件名
     * @param tempDir     临时文件夹名
     * @return
     * @throws Exception
     */
    public File downloadFile(String fileHttpUrl, String fileName, String tempDir) throws IOException {

        //定义一个URL对象，就是你想下载的文件的URL地址
        URL url = new URL(fileHttpUrl);
        //打开连接
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        //设置请求方式为"GET"
        conn.setRequestMethod("GET");
        //超时响应时间为10秒
        conn.setConnectTimeout(10 * 1000);
        //通过输入流获取数据
        InputStream is = conn.getInputStream();
        //得到进制数据，以二进制封装得到数据，具有通用性
        byte[] data = readInputStream(is);
        //创建一个文件对象用来保存文件
        File file = new File(getSystemPath() + getFileSeparator() + tempDir + getFileSeparator() + fileName);
        File parentFile = file.getParentFile();

        // 创建父级目录
        if (!parentFile.exists()) {
            parentFile.mkdirs();
        }

        // 创建文件
        if (!file.exists() && !file.createNewFile()) {
            return null;
        }

        //创建输出流
        try (FileOutputStream outStream = new FileOutputStream(file)) {
            //写入数据
            outStream.write(data);
        } catch (FileNotFoundException e) {
            file = null;
            logger.error("FileNotFoundException", e);
        } catch (IOException e) {
            file = null;
            logger.error("IOException", e);
        }

        return file;
    }

    private byte[] readInputStream(InputStream inStream) throws IOException {

        ByteArrayOutputStream outStream = new ByteArrayOutputStream();
        //创建一个Buffer字符串
        byte[] buffer = new byte[1024];
        //每次读取的字符串长度，如果为-1，代表全部读取完毕
        int len;
        //使用一个输入流从buffer里把数据读取出来
        while ((len = inStream.read(buffer)) != -1) {
            //用输出流往buffer里写入数据，中间参数代表从哪个位置开始读，len代表读取的长度
            outStream.write(buffer, 0, len);
        }
        //关闭输入流
        inStream.close();
        //把outStream里的数据写入内存
        return outStream.toByteArray();
    }

    /**
     * 获取系统用户目录
     *
     * @return
     */
    private String getSystemPath() {

        return System.getProperty("user.dir");
    }

    /**
     * 获取系统文件分隔符
     *
     * @return
     */
    private String getFileSeparator() {

        return System.getProperty("file.separator");
    }

    /**
     * 生成文件临时存储路径
     * 临时路径 temp/{taskName}{yyyyMMddHHmmss}{randomInt} 例如 temp/商户列表202208151117257177
     *
     * @param taskName 任务名称
     * @return
     */
    public String getTempDir(String taskName) {

        String timeString = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        int randomInt = RandomUtil.randomInt(1000, 9999);
        return String.format("temp/%s%s%s", taskName, timeString, randomInt);
    }

    /**
     * 生成excel文件名
     *
     * @param fileNum
     * @param tempDir
     * @param taskName
     * @return
     */
    public String getExcelFileName(int fileNum, String tempDir, String taskName) {

        File file = new File(getSystemPath(), tempDir);
        if (!file.exists()) {
            file.mkdirs();
        }
        return String.format("%s/%s-[%s].xlsx", file.getAbsolutePath(), taskName, fileNum);
    }

    public ExcelWriter getExcelWriter(String fileName, Class<?> classtype) {

        return EasyExcel.write(fileName, classtype)
                .registerWriteHandler(new LongestMatchColumnWidthStyleStrategy())
                .build();
    }

    public WriteSheet getWriteSheet() {

        return EasyExcel.writerSheet("sheet1").build();
    }

    /**
     * 将文件打包成zip文件
     *
     * @param tempDir 文件夹
     * @return
     * @throws IORuntimeException
     */
    public String fileZip(String tempDir) throws IORuntimeException {

        var zipUrl = "";
        var file = new File(getSystemPath(), tempDir);
        if (file.exists()) {
            ZipUtil.zip(file.getPath());
            zipUrl = tempDir + ".zip";
        }
        FileUtil.del(Path.of(tempDir));
        return zipUrl;
    }

    /**
     * 解压文件
     *
     * @return 解压后的文件
     */
    public File unzipFile(String filePath) {

        File unzipFile = null;
        var file = new File(filePath);
        if (file.exists()) {
            unzipFile = ZipUtil.unzip(filePath, Charset.forName("GBK"));
        }
        FileUtil.del(Path.of(filePath));
        return unzipFile;
    }

    /**
     * 上传文件到oss
     *
     * @param path 文件路径
     * @return
     */
    public Tuple uploadFileToOss(String path, int totalCount) {

        var fileRes = uploadUtil.uploadFile(this.uploadUrl, this.uploadFolder, path, AuthTypeEnum.SECRET);
        FileUtil.del(Path.of(path));
        if (StringUtils.hasText(fileRes.getErr())) {
            return new Tuple(false, fileRes.getErr());
        } else {
            var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(path).getName();
            return new Tuple(true, downLoadUrl, totalCount);
        }
    }

    /**
     * 上传文件到oss
     *
     * @param path 文件路径
     * @return
     */
    public FileRes uploadFileToOss(String path) {

        var fileRes = uploadUtil.uploadFile(this.uploadUrl, this.uploadFolder, path, AuthTypeEnum.SECRET);
        FileUtil.del(Path.of(path));
        return fileRes;
    }

    /**
     * 找出指定目录下的所有文件
     *
     * @param fileInput
     * @return
     */
    public void findFiles(File fileInput, List<File> allFileList) {

        // 获取文件列表
        File[] fileList = fileInput.listFiles();
        if (fileList != null && fileList.length > 0) {
            for (File file : fileList) {
                if (file.isDirectory()) {
                    // 递归处理文件夹
                    findFiles(file, allFileList);
                } else {
                    // 如果是文件则将其加入到文件数组中
                    allFileList.add(file);
                }
            }
        }
    }

    /**
     * 保存文件
     *
     * @param multipartFile 文件流
     * @param tempDir       自定义文件夹
     * @param fileName      文件名
     */
    public File saveFile(MultipartFile multipartFile, String tempDir, String fileName) throws IOException {

        //创建一个文件对象用来保存文件
        File file = new File(getSystemPath() + getFileSeparator() + tempDir + getFileSeparator() + fileName);
        File parentFile = file.getParentFile();

        // 创建父级目录
        if (!parentFile.exists()) {
            parentFile.mkdirs();
        }

        // 创建文件
        if (!file.exists() && !file.createNewFile()) {
            return null;
        }

        multipartFile.transferTo(file);
        return file;
    }

    public static void main(String[] args) throws Exception {

        FileService fileService = new FileService();
        var tempDir = fileService.getTempDir("商户列表");
        System.out.println(tempDir);
        System.out.println(fileService.getExcelFileName(1, tempDir, "商户列表"));
        fileService.downloadFile("https://i1-t.mallcoo.cn/sp_mall/7475d7de-80a0-484e-8d32-90876edcdebb.png", "123.png", tempDir);
        var zipPath = fileService.fileZip(tempDir);
        System.out.println(zipPath);
    }

}
