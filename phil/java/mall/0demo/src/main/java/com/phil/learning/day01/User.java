package com.phil.learning.day01;

import java.util.Objects;

/**
 * 练习实体：使用非空、不可变的 id 判断用户身份，name 不参与相等比较。
 * final 类避免子类引入额外相等规则；final 字段避免放入 HashSet 后身份发生变化。
 */
public final class User {
    private final Long id;
    private final String name;

    public User(Long id, String name) {
        this.id = Objects.requireNonNull(id, "用户 id 不能为空");
        this.name = Objects.requireNonNull(name, "用户 name 不能为空");
    }

    public Long getId() {
        return id;
    }

    public String getName() {
        return name;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof User)) {
            return false;
        }
        User user = (User) other;
        return id.equals(user.id);            // 断点：观察两边 id 的值
    }

    @Override
    public int hashCode() {
        return id.hashCode();                // equals 使用 id，hashCode 也必须使用 id
    }

    @Override
    public String toString() {
        return "User{id=" + id + ", name='" + name + "'}";
    }
}
