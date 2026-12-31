package com.phil.learning.day07;

/** Day7：CAS、并发协调工具与线程池。 */
public class Day07Main {
    public static void main(String[] args) throws Exception {
        switch (args.length == 0 ? "all" : args[0]) {
            case "cas" -> CasAndAbaDemo.main(new String[0]);
            case "tools" -> CoordinationDemo.main(new String[0]);
            case "pool" -> ThreadPoolDemo.main(new String[0]);
            case "rejections" -> RejectionPolicyDemo.main(new String[0]);
            case "fixed" -> FixedPoolDemo.main(new String[0]);
            case "all" -> {
                CasAndAbaDemo.main(new String[0]);
                CoordinationDemo.main(new String[0]);
                ThreadPoolDemo.main(new String[0]);
                RejectionPolicyDemo.main(new String[0]);
                FixedPoolDemo.main(new String[0]);
            }
            default -> throw new IllegalArgumentException("可选 all / cas / tools / pool / rejections / fixed");
        }
    }
}
