package com.phil.learning.day04;

import java.time.Duration;

/** observe 模式保持进程存活 20 秒，方便在另一个终端执行诊断命令。 */
public class DiagnosticsDemo {
    public static void main(String[] args) throws InterruptedException {
        System.out.println("\n=== Day4 JVM 诊断命令 ===");
        long pid = ProcessHandle.current().pid();
        System.out.println("PID=" + pid);
        System.out.println("jps -l");
        System.out.println("jstat -gcutil " + pid + " 1000 5");
        System.out.println("jcmd " + pid + " VM.flags");
        System.out.println("jcmd " + pid + " GC.heap_info");
        System.out.println("jcmd " + pid + " Thread.print");
        if (args.length > 0 && args[0].equals("observe")) {
            System.out.println("保持存活 20 秒；现在可在另一终端使用以上 PID。");
            long deadline = System.nanoTime() + Duration.ofSeconds(20).toNanos();
            while (System.nanoTime() < deadline) Thread.sleep(1_000);
        } else {
            System.out.println("查看实时进程请运行 bash run.sh day4 observe；普通模式打印后退出。");
        }
    }
}
