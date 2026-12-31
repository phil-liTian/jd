### 这是权限类转换

#### 原始 Razor语法
```
<div class="actions">
    @if (CheckLoginUtil.IsHasPermission(TuanPermissionList.category_Edit))
    {
        <a data-href="@Url.Action("CategoryEdit", "Tuan", new { mallID = ViewBag.MallId })" class="btn green btn-sm"><i class="icon-plus"></i>新增</a>
    }
    <a href="javascript:void(0);" class="btn green btn-sm" onclick="List.getCategoryList();"><i class="icon-refresh"></i>刷新</a>
</div>
```

#### 转换后 html js逻辑
、、、
    // 控制DOM元素显示/隐藏， dom如果没有id，请填充
checkPermission(['category_Edit'], document.getElementById('xx')); 
、、、