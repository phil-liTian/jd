package com.jd.mallcoo.autoupdate.utils;

import com.jd.mallcoo.autoupdate.domain.BooleanResult;
import org.slf4j.Logger;

import java.io.BufferedReader;
import java.io.Closeable;
import java.io.InputStreamReader;

/**
 * 执行shell命令
 *
 * @author liangjuntang
 */
public class ShellUtil {
    /**
     * 执行shell命令
     *
     * @param commands
     * @return
     * @throws Exception
     */
    public static BooleanResult executeCommand(String[] commands) throws Exception {
        Process process = null;
        Integer cmdExitValue = null;
        BufferedReader bufrIn = null;
        BufferedReader bufrError = null;
        StringBuilder shellResult = new StringBuilder();

        try {
            // 执行命令, 返回一个子进程对象（命令在子进程中执行）
            process = Runtime.getRuntime().exec(commands);

            // 方法阻塞, 等待命令执行完成（成功会返回0）
            cmdExitValue = process.waitFor();

            // 获取命令执行结果, 有两个结果: 正常的输出 和 错误的输出（PS: 子进程的输出就是主进程的输入）
            bufrIn = new BufferedReader(new InputStreamReader(process.getInputStream(), "UTF-8"));
            bufrError = new BufferedReader(new InputStreamReader(process.getErrorStream(), "UTF-8"));

            // 读取输出
            String line = null;
            while ((line = bufrIn.readLine()) != null) {
                shellResult.append(line).append('\n');
            }
            while ((line = bufrError.readLine()) != null) {
                shellResult.append(line).append('\n');
            }

        } finally {
            closeStream(bufrIn);
            closeStream(bufrError);

            // 销毁子进程
            if (process != null) {
                process.destroy();
            }
        }

        // 输出执行结果
        Boolean success = cmdExitValue == 0;
        String successTag = success ? "success" : "failure";
        String message = String.format("%n----脚本执行情况BEGIN（%s）----%n%s%n----脚本执行情况END----%n", successTag, shellResult.toString());
        BooleanResult result = new BooleanResult(success, message);

        // 返回执行结果
        return result;
    }

    private static void closeStream(Closeable stream) {
        if (stream != null) {
            try {
                stream.close();
            } catch (Exception e) {
                // nothing
            }
        }
    }
}
