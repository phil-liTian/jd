package com.phil.learning.day05;

/** Day5：可达性、引用、内存泄漏和独立进程 OOM 实验。 */
public class Day05Main {
    public static void main(String[] args) throws Exception {
        switch (args.length == 0 ? "all" : args[0]) {
            case "references" -> ReferenceDemo.main(new String[0]);
            case "leak" -> MemoryLeakDemo.main(new String[0]);
            case "leak-observe" -> MemoryLeakDemo.main(new String[]{"observe"});
            case "collectors" -> CollectorDemo.main(new String[0]);
            case "heap-oom" -> OomLab.main(new String[]{"heap"});
            case "direct-oom" -> OomLab.main(new String[]{"direct"});
            case "metaspace-oom" -> OomLab.main(new String[]{"metaspace"});
            case "stack-overflow" -> OomLab.main(new String[]{"stack"});
            case "all" -> {
                ReferenceDemo.main(new String[0]);
                MemoryLeakDemo.main(new String[0]);
                CollectorDemo.main(new String[0]);
                System.out.println("独立实验：heap-oom / direct-oom / metaspace-oom / stack-overflow");
            }
            default -> throw new IllegalArgumentException("可选 all / references / leak / leak-observe / collectors / heap-oom / direct-oom / metaspace-oom / stack-overflow");
        }
    }
}
