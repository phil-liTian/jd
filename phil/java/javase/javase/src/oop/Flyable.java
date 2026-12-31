package oop;

public interface Flyable {
    void fly();

    default void glide() {
        System.out.println("滑翔中…");
    }
}
