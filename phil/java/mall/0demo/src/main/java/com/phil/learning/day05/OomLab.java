package com.phil.learning.day05;

import java.io.InputStream;
import java.nio.ByteBuffer;
import java.nio.charset.StandardCharsets;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;

/** 显式运行的故障实验：始终在内存受限的子 JVM 中制造错误，父进程校验结果。 */
public class OomLab {
    private static final List<Object> RETAINED = new ArrayList<>();
    private static byte[] emergencyReserve;
    private static int depth;

    public static void main(String[] args) throws Exception {
        if (args.length == 2 && args[0].equals("--child")) {
            runChild(args[1]);
            return;
        }
        String scenario = args.length == 0 ? "help" : args[0];
        if (!List.of("heap", "direct", "metaspace", "stack").contains(scenario)) {
            System.out.println("传入 heap / direct / metaspace / stack，均在受限子 JVM 运行。");
            return;
        }
        List<String> command = new ArrayList<>();
        command.add(Path.of(System.getProperty("java.home"), "bin", "java").toString());
        command.add("-Dfile.encoding=UTF-8");
        command.add("-Xmx" + (scenario.equals("metaspace") ? "64m" : "32m"));
        command.add("-Xss256k");
        command.add("-XX:MaxDirectMemorySize=4m");
        command.add("-XX:MaxMetaspaceSize=16m");
        if (scenario.equals("heap")) {
            Path dump = Path.of(System.getProperty("java.io.tmpdir"), "day05-heap-" + System.nanoTime() + ".hprof");
            command.add("-XX:+HeapDumpOnOutOfMemoryError");
            command.add("-XX:HeapDumpPath=" + dump.toAbsolutePath());
            System.out.println("堆快照输出：" + dump.toAbsolutePath());
        }
        command.add("-cp");
        command.add(System.getProperty("java.class.path"));
        command.add(OomLab.class.getName());
        command.add("--child");
        command.add(scenario);
        System.out.println("\n=== Day5 独立故障实验：" + scenario + " ===");
        Process child = new ProcessBuilder(command).redirectErrorStream(true).start();
        try {
            // 子进程输出很少，先限时等待；超时会强制终止，不留下无限循环进程。
            if (!child.waitFor(25, TimeUnit.SECONDS)) throw new IllegalStateException("故障子进程超时");
            String output = new String(child.getInputStream().readAllBytes(), StandardCharsets.UTF_8);
            System.out.print(output);
            if (child.exitValue() != 42 || !output.contains("EXPECTED_ERROR:" + scenario)) {
                throw new IllegalStateException("未产生预期错误，退出码=" + child.exitValue());
            }
            System.out.println("父进程已确认预期错误，正常继续。");
        } finally {
            if (child.isAlive()) {
                child.destroyForcibly();
                child.waitFor(5, TimeUnit.SECONDS);
            }
        }
    }

    private static void runChild(String scenario) throws Exception {
        emergencyReserve = new byte[1024 * 1024]; // 出错后释放一点堆空间，方便打印诊断标记。
        try {
            switch (scenario) {
                case "heap" -> { while (true) RETAINED.add(new byte[1024 * 1024]); }
                case "direct" -> { while (true) RETAINED.add(ByteBuffer.allocateDirect(1024 * 1024)); }
                case "metaspace" -> exhaustMetaspace();
                case "stack" -> recurse();
                default -> throw new IllegalArgumentException(scenario);
            }
        } catch (OutOfMemoryError e) {
            emergencyReserve = null;
            if (scenario.equals("metaspace")) {
                // 实验已发生故障；清除类加载器保留链并请求卸载，给诊断和退出留出元空间。
                RETAINED.clear();
                System.gc();
            }
            String message = String.valueOf(e.getMessage());
            boolean expected = switch (scenario) {
                case "heap" -> message.contains("Java heap space");
                case "direct" -> message.contains("direct buffer memory");
                case "metaspace" -> message.contains("Metaspace");
                default -> false;
            };
            // 避免在元空间耗尽时首次链接字符串拼接调用点，再次分配类元数据。
            System.out.print("错误类型：OutOfMemoryError，消息：");
            System.out.println(message);
            if (expected) {
                System.out.print("EXPECTED_ERROR:");
                System.out.println(scenario);
                System.exit(42);
            }
            throw e;
        } catch (StackOverflowError e) {
            emergencyReserve = null;
            System.out.println("StackOverflowError，递归深度约 " + depth);
            if (scenario.equals("stack")) {
                System.out.println("EXPECTED_ERROR:stack");
                System.exit(42);
            }
            throw e;
        }
        throw new IllegalStateException("未触发预期故障");
    }

    private static void exhaustMetaspace() throws Exception {
        String name = "com.phil.learning.day05.MetaspacePayload";
        byte[] bytes;
        try (InputStream input = OomLab.class.getClassLoader().getResourceAsStream(name.replace('.', '/') + ".class")) {
            if (input == null) throw new IllegalStateException("缺少 MetaspacePayload.class");
            bytes = input.readAllBytes();
        }
        while (true) {
            PayloadLoader loader = new PayloadLoader();
            RETAINED.add(loader.define(name, bytes)); // 持有 Class，关联的加载器和元数据不能卸载。
        }
    }

    private static class PayloadLoader extends ClassLoader {
        private Class<?> define(String name, byte[] bytes) { return defineClass(name, bytes, 0, bytes.length); }
    }

    private static void recurse() {
        depth++;
        recurse(); // 只在受限子进程内运行；业务应给递归加终止条件或改为迭代。
    }
}
