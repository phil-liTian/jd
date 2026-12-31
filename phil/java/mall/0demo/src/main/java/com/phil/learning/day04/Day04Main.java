package com.phil.learning.day04;

/** Day4：JVM 内存、类加载、对象创建和 GC 观察。 */
public class Day04Main {
    public static void main(String[] args) throws Exception {
        switch (args.length == 0 ? "all" : args[0]) {
            case "memory" -> JvmMemoryDemo.main(new String[0]);
            case "loaders" -> ClassLoadingDemo.main(new String[0]);
            case "objects" -> ObjectCreationDemo.main(new String[0]);
            case "gc" -> GcAllocationDemo.main(new String[0]);
            case "diagnostics" -> DiagnosticsDemo.main(new String[0]);
            case "observe" -> DiagnosticsDemo.main(new String[]{"observe"});
            case "all" -> {
                JvmMemoryDemo.main(new String[0]);
                ClassLoadingDemo.main(new String[0]);
                ObjectCreationDemo.main(new String[0]);
                GcAllocationDemo.main(new String[0]);
                DiagnosticsDemo.main(new String[0]);
            }
            default -> throw new IllegalArgumentException("可选 all / memory / loaders / objects / gc / diagnostics / observe");
        }
    }
}
