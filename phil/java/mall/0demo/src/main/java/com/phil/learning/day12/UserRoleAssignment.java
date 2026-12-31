package com.phil.learning.day12;

/** 每条关联记录归属于一个用户和一个角色，用 XML association 映射。 */
public class UserRoleAssignment {
    private UserRow user;
    private RoleRow role;
    public UserRow getUser() { return user; }
    public void setUser(UserRow user) { this.user = user; }
    public RoleRow getRole() { return role; }
    public void setRole(RoleRow role) { this.role = role; }
}
