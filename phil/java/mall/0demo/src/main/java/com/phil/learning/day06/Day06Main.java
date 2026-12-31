package com.phil.learning.day06;

/** Day6：线程、监视器、Lock 与 volatile。 */
public class Day06Main {
    public static void main(String[] args) throws Exception {
        switch (args.length == 0 ? "all" : args[0]) {
            case "threads" -> ThreadBasicsDemo.main(new String[0]);
            case "states" -> ThreadStateDemo.main(new String[0]);
            case "alternate" -> AlternatingPrintDemo.main(new String[0]);
            case "locks" -> ReentrantLockDemo.main(new String[0]);
            case "counter" -> CounterRaceDemo.main(new String[0]);
            case "producer" -> ProducerConsumerDemo.main(new String[0]);
            case "volatile" -> VolatileDemo.main(new String[0]);
            case "all" -> {
                ThreadBasicsDemo.main(new String[0]);
                ThreadStateDemo.main(new String[0]);
                AlternatingPrintDemo.main(new String[0]);
                ReentrantLockDemo.main(new String[0]);
                CounterRaceDemo.main(new String[0]);
                ProducerConsumerDemo.main(new String[0]);
                VolatileDemo.main(new String[0]);
            }
            default -> throw new IllegalArgumentException("可选 all / threads / states / alternate / locks / counter / producer / volatile");
        }
    }
}
