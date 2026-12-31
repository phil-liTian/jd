C# 到 Java 转换可复用经验总结
一、架构转换模式
1. 三层架构对应关系
C#                        Java
────────────────────────────────────
Controller.cs  →  Controller.java
Business.cs    →  Service.java
Request/Response.cs  →  DTO.java

2. 异步到同步模型转换
// C# async/await
public async Task<JsonResult> DoInviteEdit() {
    var data = await SomeService.GetDataAsync();
    return Json(data);
}

// Java 同步调用
public ResponseModel<Void> doInviteEdit() {
    var data = someService.getData();
    return ResponseModel.success(data);
}

二、数据类型映射
基本类型转换
| C# | Java | 说明 |
|---|---|---|
| long | Long | 基础类型使用包装类 |
| int | Integer | 支持null |
| string | String | 首字母大写 |
| bool | Boolean | 使用 Boolean.TRUE/FALSE |
| DateTime | LocalDateTime | JSR-310 时间API |
| Task<T> | ResponseModel<T> | 返回类型包装 |

集合类型转换
// C#
List<Model> list = data.Select(x => new Model { Name = x.Name }).ToList();

// Java
List<Model> list = data.stream()
    .map(x -> { Model m = new Model(); m.setName(x.getName()); return m; })
    .collect(Collectors.toList());

三、常用代码模式
1. 参数验证模式
// C#
if (id == null || id <= 0) {
    return Json(new { success = false, err = "参数错误" });
}

// Java
if (id == null || id <= 0) {
    return ResponseModel.error("参数错误");
}

2. 数据查询模式
// C#
var criteria = Builders<BsonDocument>.Filter.Eq("MallID", mallId);
if (name != null) {
    criteria &= Builders<BsonDocument>.Filter.Regex("Name", new BsonRegularExpression(name, "i"));
}
var result = await collection.Find(criteria).ToListAsync();

// Java
Criteria criteria = Criteria.where("MallID").is(mallId);
if (name != null && !name.trim().isEmpty()) {
    criteria = criteria.and("Name").regex(name, "i");
}
var result = repository.queryList(criteria);

3. 分页查询模式
// C#
var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, totalCount, "jsFunc({0})");
ViewBag.pager = pager;
return View(data);

// Java
Pager<T> pager = new Pager<>(pageIndex, pageSize, (int)totalCount, dataList);
return ResponseModel.success(pager);

4. DTO 映射模式
// C#
var dtoList = data.Select(x => new SubModel {
    ID = x.ID,
    Name = x.Name,
    txtType = x.Type.Description()
}).ToList();

// Java
List<SubModel> dtoList = data.stream()
    .map(this::convertToSubModel)
    .collect(Collectors.toList());

private SubModel convertToSubModel(SourceModel x) {
    SubModel sub = new SubModel();
    sub.setID(x.getID());
    sub.setName(x.getName());
    sub.setTxtType(convertTypeDesc(x.getType()));
    return sub;
}

5. Excel 导出模式（遵循 excel-export-conversion.md）
@ExcelIgnore  // 导出时忽略
private String ignoreField;

@ExcelProperty("活动名称")  // 指定列名
private String name;

@ExcelProperty("状态")
private Integer status;

// 计算属性：使用单独字段或方法
@ExcelProperty("状态描述")
public String getStatusDesc() {
    return status == 1 ? "上线" : "下线";
}

// 时间格式化
@ExcelProperty("创建时间")
private String createTimeStr;  // 预先格式化好的字符串

// Controller 返回
@PostMapping("ExportList")
@IgnoreResponseBodyAdvice
public ResponseEntity<byte[]> exportList(...) {
    return easyExcelExport(dataList, Model.class, fileName);
}

四、特殊场景处理
1. 企微配置状态同步
// C#
await EnterpriseClient.BusinessConfigUpdateStatus(new BusinessConfigUpdateStatusRequest {
    BusinessConfigId = configId,
    Status = status,
    ChannelIdList = new List<long> { activityId }
});

// Java
BusinessConfigUpdateStatusRequest request = new BusinessConfigUpdateStatusRequest();
request.setBusinessConfigId(configId);
request.setStatus(status);
request.setChannelIdList(Collections.singletonList(activityId));
var response = enterpriseClient.businessConfigUpdateStatus(request);

2. 券投放操作
// C# - 新增/修改/删除
var putInRes = await CouponClient.PutInCouponBatch(new PutInCouponsParam {
    AddPutInCoupon = addList,
    UpdatePutInCoupon = updateList,
    DeletePutInCoupon = deleteList
});

// Java - 使用统一的 putInCouponBatch 方法
PutInCouponsParam param = new PutInCouponsParam();
param.setAddPutInCoupon(addList);
param.setUpdatePutInCoupon(updateList);
param.setDeletePutInCoupon(deleteList);
var response = clientCoupon.putInCouponBatch(param);

3. 变更跟踪（CGLIB Proxy）
// 使用代理对象自动跟踪变更
InvitingActivity entityForUpdate = oldEntity.ProxyClass();

// 复制需要更新的字段
if (newModel.getName() != null) {
    entityForUpdate.setName(newModel.getName());
}

// 保存时只更新变更的字段
repository.saveEntity(entityForUpdate);

4. 类型描述计算属性
// C# - 使用扩展方法
public class SubModel : BaseModel {
    public string txtType {
        get { return Type.Description(); }
    }
}

// Java - 通过 setter 自动计算
public class SubModelDto {
    private Integer type;
    private String txtType;

    public void setType(Integer type) {
        this.type = type;
        this.txtType = convertTypeDesc(type);
    }

    private String convertTypeDesc(Integer type) {
        if (type == null) return "未知";
        switch (type) {
            case 1: return "类型一";
            case 2: return "类型二";
            default: return "其他";
        }
    }
}

5. 隐私字段加密
// C# - 自定义加密方法
string encryptedPhone = phone.Substring(0, 3) + "****" + phone.Substring(7);

// Java - 可复用加密方法
protected String replaceWithSpecialChars(String value, int startLen, int endLen, 
                                         char specialChar, boolean isReplace) {
    if (value == null || value.length() <= startLen + endLen) {
        return value;
    }
    if (!isReplace) return value;
    
    String start = value.substring(0, startLen);
    String end = value.substring(value.length() - endLen);
    StringBuilder sb = new StringBuilder();
    for (int i = 0; i < value.length() - startLen - endLen; i++) {
        sb.append(specialChar);
    }
    return start + sb.toString() + end;
}

五、命名规范
1. 方法和变量命名
// C# - PascalCase
public async Task<JsonResult> DoInviteEdit() { }
private string CalculateTotal() { }

// Java - camelCase
public ResponseModel<Void> doInviteEdit() { }
private String calculateTotal() { }

2. 参数命名
// C# - 通常与数据库列名一致
public JsonResult ListView(long MallID, string Name) { }

// Java - camelCase，但在 DTO 中保持与数据库一致
@PostMapping("ListView")
public ResponseModel<Pager<Model>> listView(
    @RequestParam("mallId") Long mallId,  // 参数名与 C# 对应
    @RequestParam(value = "name", required = false) String name
) { }

六、Controller 接口定义模式
// 标准接口模板
@PostMapping("ActionName")
@CheckPermission(Permission.PERMISSION_NAME)  // 权限校验
@Operation(summary = "接口描述")  // Swagger 文档
public ResponseModel<ResponseType> actionName(
    @RequestParam("requiredParam") Long requiredParam,
    @RequestParam(value = "optionalParam", required = false) String optionalParam,
    @RequestBody(required = false) RequestType requestBody) {
    
    // 构建请求参数（如有）
    RequestModel request = new RequestModel();
    request.setRequiredParam(requiredParam);
    
    // 调用 Service 层
    return service.processRequest(request);
}

七、Service 层实现模式
// 标准方法模板
public ResponseModel<ResponseType> processRequest(RequestModel request) {
    try {
        // 1. 参数验证
        if (request.getRequiredParam() == null) {
            return ResponseModel.error("参数不完整");
        }
        
        // 2. 业务逻辑处理
        var data = repository.queryOne(criteria);
        if (data == null) {
            return ResponseModel.error("数据不存在");
        }
        
        // 3. DTO 转换
        ResponseType response = convertToResponse(data);
        
        // 4. 返回结果
        return ResponseModel.success(response);
        
    } catch (Exception ex) {
        logger.error("操作失败", ex);
        return ResponseModel.error(ex.getMessage());
    }
}

八、常用工具类方法
1. 时间格式化
DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
String formattedTime = LocalDateTime.now().format(formatter);

2. 分页构建
Pager<T> pager = new Pager<>(
    pageIndex,           // 页码
    pageSize,           // 页大小
    totalCount,         // 总数（Long 转 Integer）
    dataList           // 数据列表
);

3. 空值安全处理
// 使用 Optional 或三元运算符
String result = (value != null) ? value : "默认值";

// 集合判空
if (list != null && !list.isEmpty()) {
    // 处理逻辑
}

九、常见错误及解决方案
1. Long 转 int 类型不匹配
// 错误
Pager pager = new Pager<>(pageIndex, pageSize, response.getData().Count, list);

// 正确
Pager pager = new Pager<>(
    pageIndex,
    pageSize,
    response.getData().Count != null ? response.getData().Count.intValue() : 0,
    list
);

2. Stream 操作不支持修改原始列表
// 错误 - 并发修改异常
list.stream().forEach(item -> list.remove(item));

// 正确 - 创建新列表
List<Model> newList = list.stream()
    .filter(item -> item.getId() != targetId)
    .collect(Collectors.toList());

3. 忘记导入必要的类
// 常用导入
import java.util.List;
import java.util.ArrayList;
import java.util.stream.Collectors;
import java.util.Map;
import java.util.HashMap;
import org.springframework.beans.factory.annotation.Autowired;

十、检查清单
转换完成后，检查以下项目：

[ ] Controller 接口路径与 C# 一致
[ ] 权限注解正确
[ ] Service 方法逻辑完整
[ ] DTO 字段映射完整
[ ] 异常处理完善
[ ] 日志记录添加
[ ] 时间格式化正确
[ ] 分页参数正确
[ ] Excel 导出遵循规范
[ ] 编译无错误
这些经验可以应用于未来的 C# 到 Java 转换工作，提高效率和准确性。