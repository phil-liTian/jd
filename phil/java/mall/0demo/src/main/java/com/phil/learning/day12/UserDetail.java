package com.phil.learning.day12;

import java.util.ArrayList;
import java.util.List;

/** XML collection 将同一用户的多条角色记录合并到一个对象。 */
public class UserDetail extends UserRow {
    private List<RoleRow> roles = new ArrayList<>();
    public List<RoleRow> getRoles() { return roles; }
    public void setRoles(List<RoleRow> roles) { this.roles = roles; }
}
