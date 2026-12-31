package com.phil.learning.day01;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.StringReader;

/** 异常分层、捕获顺序、finally、资源关闭顺序与 suppressed 异常。 */
public class ExceptionDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 06 异常体系与资源管理 ===");
        showTryCatchFinally();
        showCheckedException();
        showTryWithResources();
        showSuppressedException();
    }

    private static void showTryCatchFinally() {
        try {
            int number = Integer.parseInt("不是数字"); // 断点：观察控制流直接跳到 catch
            System.out.println(number);              // 本次不会执行
        } catch (NumberFormatException e) {           // 更具体的异常必须先捕获
            System.out.println("捕获 NumberFormatException：输入不能转换为整数");
        } catch (RuntimeException e) {
            System.out.println("捕获其他运行时异常：" + e.getClass().getSimpleName());
        } finally {
            System.out.println("finally：当前示例无论成功或异常都会执行");
            // 不要在 finally 中 return，它可能覆盖原来的返回值或异常。
        }
    }

    private static void showCheckedException() {
        try {
            validateName(" ");                       // checked 异常必须捕获或通过 throws 声明
        } catch (InvalidNameException e) {
            System.out.println("捕获自定义受检异常：" + e.getMessage());
        }
    }

    private static void validateName(String name) throws InvalidNameException {
        if (name == null || name.isBlank()) {
            throw new InvalidNameException("用户名不能为空"); // throw 抛出一个异常对象
        }
    }

    private static void showTryWithResources() {
        // 使用内存文本，调试时无需准备磁盘文件；BufferedReader 实现 AutoCloseable。
        try (BufferedReader reader = new BufferedReader(new StringReader("第一行\n第二行"))) {
            String line;
            while ((line = reader.readLine()) != null) {
                System.out.println("读取：" + line);
            }
        } catch (IOException e) {
            throw new IllegalStateException("读取失败", e); // 保留原始 cause
        }
        System.out.println("try-with-resources：reader 已自动关闭");
    }

    private static void showSuppressedException() {
        try (TraceResource first = new TraceResource("资源 A", false);
             TraceResource second = new TraceResource("资源 B", true)) {
            System.out.println("业务处理中，准备抛出异常");
            throw new IOException("业务读取失败");
        } catch (IOException e) {
            // 断点：观察 e、e.getSuppressed()，业务异常保留为主异常。
            System.out.println("主异常：" + e.getMessage());
            for (Throwable suppressed : e.getSuppressed()) {
                System.out.println("suppressed：" + suppressed.getMessage());
            }
        }
    }

    public static class InvalidNameException extends Exception {
        private static final long serialVersionUID = 1L;

        public InvalidNameException(String message) {
            super(message);
        }
    }

    private static class TraceResource implements AutoCloseable {
        private final String name;
        private final boolean failOnClose;

        private TraceResource(String name, boolean failOnClose) {
            this.name = name;
            this.failOnClose = failOnClose;
            System.out.println("打开：" + name);
        }

        @Override
        public void close() throws IOException {
            System.out.println("关闭：" + name); // 后声明的 B 先关闭，A 后关闭
            if (failOnClose) {
                throw new IOException(name + "关闭失败");
            }
        }
    }
}
