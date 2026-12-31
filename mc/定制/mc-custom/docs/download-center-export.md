# 下载中心导出接入指南

本文档说明如何在 mc-custom 项目中接入下载中心，实现异步导出 Excel 文件的完整流程。

## 依赖组件

| 组件 | 说明 |
|------|------|
| `MpServiceClient` | 下载中心 RPC 客户端，负责创建/更新导出任务 |
| `CommonUploadUtil` | 上传工具，将 EasyExcel 写出的文件上传到 OSS 并回调下载中心 |
| `AsyncService` | 异步执行工具，避免导出阻塞主线程 |

---

## 核心流程

```
1. getExport  → 查询是否已有进行中的同类型任务（防重复）
      ├─ 存在 → 复用 downloadId
      └─ 不存在 → addExport 创建新任务，获得 downloadId
2. asyncDo    → 异步执行：
      查询数据（懒查询，不阻塞主线程）
      exportExcel → 写 Excel → 上传 OSS → updateExport(status=3，成功)
      catch       → logger.warn + updateExport(status=4，失败)
3. 立即返回 true（前端轮询下载中心）
```

---

## 关键参数说明

### AddExportRequest

| 字段 | 类型 | 说明 |
|------|------|------|
| `userID` | Long | 当前操作人 ID，用 `getCurrUser().getId()` |
| `userName` | String | 当前操作人姓名 |
| `mallID` | Long | 商场 ID |
| `exportType` | int | **业务唯一编号**，需与下载中心约定，不同导出类型必须不同 |
| `filterExp` | String | **下载中心展示的任务名称**，如"宠物列表导出"，**不能传时间戳** |
| `groupID` | Long | 分组 ID，无分组传 `0L` |

> `filterExp` 是用户在下载中心看到的文件标题，必须传有意义的中文名称。

### commonUploadUtil.exportExcel 参数

```java
commonUploadUtil.exportExcel(
    exportList,       // List<T>        导出数据
    downloadId,       // long           addExport 返回的任务 ID
    exportFields,     // List<String>   导出列的 Java 字段名白名单（见下方说明）
    fileName,         // String         文件名，如 "宠物列表导出20240612153000.xlsx"
    ExportDto.class   // Class<T>       EasyExcel DTO 类型
);
```

**`exportFields` 传值规则（重要）：**

| 传值 | 内部行为 | 效果 |
|------|---------|------|
| `null` 或空列表 | `CollectionUtils.isEmpty = true` → 无 `includeColumnFiledNames` | EasyExcel 按反射顺序写列，**`@ExcelProperty(index=...)` 顺序不保证生效** |
| 显式字段名列表 | `includeColumnFiledNames(exportFields)` | **列顺序严格遵从 `@ExcelProperty(index=...)`，推荐** |

> **必须显式传入 DTO 的所有字段名**，不能传 `null`，否则列顺序可能错乱。
> 字段名为 Java 变量名（camelCase），不是 Excel 列标题。

示例（`GHPetExportDto` 的正确传法）：
```java
List<String> exportFields = Arrays.asList(
    "phone", "nickName", "cardNo", "name", "type",
    "breedName", "gender", "birthday", "weight", "tagsStr", "createTime"
);
commonUploadUtil.exportExcel(exportList, finalDownloadId, exportFields, fileName, GHPetExportDto.class);
```

### UpdateExportRequest（仅失败时手动调用）

| `status` | 含义 |
|----------|------|
| 3 | 成功（由 exportExcel 内部自动回调） |
| 4 | 失败（catch 块中手动设置） |

---

## 完整代码模板

### 1. DTO（mc-custom-mpcontract 模块）

```java
// com.jd.mallcoo.custom.mp.contract.dto.{项目缩写}.XxxExportDto
public class XxxExportDto implements Serializable {

    @ExcelProperty(index = 0, value = "列名1")
    private String field1;

    @ExcelProperty(index = 1, value = "列名2")
    private String field2;

    // getter / setter ...
}
```

### 2. Service（mc-custom-mpcore 模块）

```java
private static final Logger logger = LoggerFactory.getLogger(XxxMpService.class);
private static final int EXPORT_TYPE = 20xxx; // 与下载中心约定的类型编号

@Autowired private AsyncService asyncService;
@Autowired private MpServiceClient mpServiceClient;
@Autowired private CommonUploadUtil commonUploadUtil;

public Boolean exportXxx(XxxQueryRequest request) {
    logger.info("开始导出Xxx列表，mallId={}", request.getMallID());

    // 1. 获取或创建导出任务（防止重复创建）
    GetExportRequest getExportRequest = new GetExportRequest();
    getExportRequest.setExportType(EXPORT_TYPE);
    ResultVO<BizResult<ExportDTO>> existExport = mpServiceClient.getExport(getExportRequest);
    long downloadId = 0;
    if (existExport != null && existExport.code == 1 && existExport.data != null
            && existExport.data.bizCode == 1 && existExport.data.getData() != null) {
        downloadId = existExport.data.getData().getId();
    } else {
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(EXPORT_TYPE);
        addExportRequest.setFilterExp("Xxx列表导出");   // 下载中心展示的任务名称，必须是有意义的中文
        addExportRequest.setGroupID(0L);

        ResultVO<BizResult<ExportSimDTO>> vo = mpServiceClient.addExport(addExportRequest);
        if (vo == null || vo.code == 0 || vo.data == null
                || vo.data.bizCode == 0 || vo.data.getData() == null) {
            String errorMsg = (vo != null && vo.data != null) ? vo.data.getMsg() : "创建导出任务失败";
            throw new BizException(0, errorMsg);
        }
        downloadId = vo.data.getData().getId();
        if (downloadId == 0) {
            throw new BizException(0, vo.data.getData().getMsg());
        }
    }

    long finalDownloadId = downloadId;

    // 2. 异步查询数据并导出，主线程立即返回
    asyncService.asyncDo(() -> {
        try {
            // 数据查询在异步块内执行（懒查询）
            List<XxxPojo> list = mongoTemplate.find(buildQuery(request), XxxPojo.class);
            logger.info("Xxx列表导出，查询到 {} 条数据", list.size());

            List<XxxExportDto> exportList = list.stream().map(p -> {
                XxxExportDto dto = new XxxExportDto();
                // dto.setXxx(p.getXxx());
                return dto;
            }).collect(Collectors.toList());

            String fileName = "Xxx列表导出"
                    + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx";
            // 显式传入 DTO 所有字段名，确保列顺序与 @ExcelProperty(index=...) 一致，不能传 null
            List<String> exportFields = Arrays.asList("field1", "field2" /*, ... 按 DTO 字段名列全 */);
            commonUploadUtil.exportExcel(exportList, finalDownloadId, exportFields, fileName, XxxExportDto.class);

        } catch (Exception ex) {
            logger.warn("导出Xxx列表失败", ex);
            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            updateExportRequest.setId(finalDownloadId);
            updateExportRequest.setStatus(4);
            updateExportRequest.setDesc("导出失败：" + ex.getMessage());
            mpServiceClient.updateExport(updateExportRequest);
        }
    });

    return true;
}
```

**必要 import：**
```java
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
```

---

## 已使用的 exportType 编号

| exportType | 功能 | 文件 |
|------------|------|------|
| 20132 | 航天科技城写字楼认证列表 | `HangtiankejCertificationService` |
| 20133 | 航天科技城酒店认证审核列表 | `HangtiankejCertificationService` |
| 20136 | 光环集团宠物列表 | `GHPetMpService` |

> 新增导出功能时，必须在此表中登记编号，避免冲突。当前已用最大值为 **20136**，下一个可用编号为 **20137**。

---

## 如何申请新的 exportType 编号

exportType 需要在 MP 后台数据字典中注册后才能使用。**两步缺一不可。**

### 第一步：查询当前最大编号

调用下面接口（需要 MP 登录 Cookie），在返回的 `nodeTree` 中找 `parentId = 155` 的节点，取 code 最大值 + 1 即为下一个可用编号：

```bash
curl 'https://mp.mallcoo.cn/api/home/basicData/getBasicDataList' \
  -H 'mallid: 0' \
  -b '<mp_session cookie>'
```

响应结构（关键部分）：
```json
{
  "d": {
    "data": {
      "nodeTree": {
        "children": [
          {
            "id": 155,
            "name": "下载中心导出类型",
            "children": [
              { "id": 300, "code": "20136", "name": "光环集团-宠物列表", "parentId": 155 },
              ...
            ]
          }
        ]
      }
    }
  }
}
```

### 第二步：注册新编号

```bash
curl 'https://mp.mallcoo.cn/api/home/basicData/addBasicData' \
  -H 'content-type: application/json' \
  -H 'mallid: 0' \
  -b '<mp_session cookie>' \
  --data-raw '{"code": 20137, "name": "商场缩写-功能描述", "desc": "商场缩写-功能描述", "parentId": 155}'
```

注册成功后，将编号填入上方「已使用的 exportType 编号」表格，并在代码中定义常量：

```java
private static final int EXPORT_TYPE = 20137;
```

---

## 常见错误

| 现象 | 原因 | 修复 |
|------|------|------|
| 下载中心任务无名称 | `filterExp` 传了时间戳或空字符串 | 改为有意义的中文名称 |
| `downloadId` 为 0 | `addExport` 返回了业务错误 | 检查 exportType 是否已在下载中心配置 |
| 文件上传后一直转圈 | `exportExcel` 异常但未回调 `updateExport` | 确保 catch 块正确设置 status=4 |
