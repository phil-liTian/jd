package com.phil.learning.day01;

/** 第一天总入口。可传入 types / wrappers / strings / user / oop / exceptions。 */
public class Day01Main {
    public static void main(String[] args) {
        String topic = args.length == 0 ? "all" : args[0];
        switch (topic) {
            case "types" -> PrimitiveTypesDemo.main(new String[0]);
            case "wrappers" -> WrapperDemo.main(new String[0]);
            case "strings" -> StringPoolDemo.main(new String[0]);
            case "user" -> UserEqualityDemo.main(new String[0]);
            case "oop" -> OopDemo.main(new String[0]);
            case "exceptions" -> ExceptionDemo.main(new String[0]);
            case "all" -> {
                PrimitiveTypesDemo.main(new String[0]);
                WrapperDemo.main(new String[0]);
                StringPoolDemo.main(new String[0]);
                UserEqualityDemo.main(new String[0]);
                OopDemo.main(new String[0]);
                ExceptionDemo.main(new String[0]);
            }
            default -> throw new IllegalArgumentException(
                    "未知主题：" + topic + "，可选 all / types / wrappers / strings / user / oop / exceptions");
        }
    }
}
