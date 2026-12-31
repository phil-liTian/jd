package com.phil.learning.day03;

/** Day3：泛型、反射、注解、SPI。 */
public class Day03Main {
    public static void main(String[] args) throws Exception {
        switch (args.length == 0 ? "all" : args[0]) {
            case "generics" -> GenericsDemo.main(new String[0]);
            case "reflection" -> ReflectionDemo.main(new String[0]);
            case "annotations" -> AnnotationDemo.main(new String[0]);
            case "spi" -> SpiDemo.main(new String[0]);
            case "all" -> {
                GenericsDemo.main(new String[0]);
                ReflectionDemo.main(new String[0]);
                AnnotationDemo.main(new String[0]);
                SpiDemo.main(new String[0]);
            }
            default -> throw new IllegalArgumentException("可选 all / generics / reflection / annotations / spi");
        }
    }
}
