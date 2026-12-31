<!--
 * @Author: phil
 * @Date: 2025-10-21 17:41:19
-->
菜单入参

```java
  /**
   * 菜单AppID
   */
  private Integer appId;
  /**
   * 菜单AppID
   */
  private String appName;
  /**
   * 集团ID
   */
  private Long groupId;
  /**
   * 子集团ID
   */
  private Long subGroupId;
  /**
   * 商场ID
   */
  private Long mallId;
  /**
   * 商户ID
   */
  private Long shopId;
```


菜单出参
```java
  /**
   * 菜单名称
   */
  private String sysName;
  /**
   * 访问路径
   */
  private String sysUrl;
  /**
   * 菜单图标
   */
  private String sysIcon;
  /**
   * 菜单名称图片
   */
  private String nameIcon;
  /**
   * 菜单结构  1：单纵，2：双纵
   */
  private Integer sysMenuType;
  /**
   * 菜单列表
   */
  private List<Menu2DTO> menuList;
```

