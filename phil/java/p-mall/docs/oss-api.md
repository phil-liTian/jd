# OSS 上传接口文档

基础地址：`http://localhost:8088`

## 1. 简单上传

### `POST /oss/upload`

单文件直传，适合小文件（< 10MB）。

**请求**

- Content-Type: `multipart/form-data`
- Body form-data:

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `file` | File | 是 | 图片文件，后缀必须在 `allowed-extensions` 白名单内 |

**响应**

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "name": "photo.jpg",
    "url": "https://oss.starchase.xyz/mall/images/20260908/xxx.jpg",
    "size": 528384,
    "contentType": "image/jpeg"
  }
}
```

**错误**

| code | 含义 |
|---|---|
| 404 | 参数验证失败（文件空、类型不允许） |
| 500 | 上传失败（OSS 异常） |

---

## 2. 分片上传 - 初始化

### `POST /oss/multipart/init`

开启一个分片上传会话，返回 `uploadId`。后续所有分片操作都需带上此 ID。

**请求**

- Content-Type: `application/x-www-form-urlencoded` 或 `multipart/form-data`
- Body:

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `fileName` | String | 是 | 原始文件名，用于推导后缀和生成 objectName |

**响应**

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "uploadId": "ABCDEF1234567890",
    "objectName": "mall/images/20260908/uuid.jpg",
    "bucketName": "phil-bucket"
  }
}
```

**说明**

- `uploadId` 仅在服务端内存中保留，**应用重启会丢**。生产环境应持久化到 Redis。
- 客户端需自己保存 `uploadId` 和 `objectName`。

---

## 3. 分片上传 - 上传单片

### `POST /oss/multipart/upload`

上传一个分片。**断点续传核心接口**——中断后从此处继续。

**请求**

- Content-Type: `multipart/form-data`
- Body form-data:

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `uploadId` | String | 是 | 初始化返回的 uploadId |
| `partNum` | int | 是 | 分片序号，1-10000 |
| `file` | File | 是 | 分片二进制数据 |

**响应**

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "partNum": 1,
    "eTag": "D8E8FCA2DC0F896FD7CB4CB0031BA249",
    "size": 5242880
  }
}
```

**约束（OSS 限制）**

- 除最后一片外，每片必须 ≥ 5MB
- 每片大小必须 ≤ 5GB
- 分片数 ≤ 10000
- **客户端必须保存每片的 `eTag`**，complete 时需要

**错误**

| code | 含义 |
|---|---|
| 404 | 参数验证失败（uploadId 无效、partNum 越界、size ≤ 0） |
| 500 | OSS 上传失败 |

---

## 4. 分片上传 - 查询已上传分片

### `GET /oss/multipart/parts`

查询某个 uploadId 下已上传的所有分片。**断点续传关键接口**——客户端中断后调用此接口，得知哪些分片已上传，从下一片继续。

**请求**

- Query 参数:

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `uploadId` | String | 是 | 初始化返回的 uploadId |

**响应**

```json
{
  "code": 200,
  "message": "操作成功",
  "data": [
    {"partNum": 1, "eTag": "D8E8FCA2DC0F896FD7CB4CB0031BA249", "size": 5242880},
    {"partNum": 2, "eTag": "C4CA4238A0B923820DCC509A6F75849B", "size": 5242880}
  ]
}
```

**续传逻辑**

```text
1. 客户端中断后调用 GET /oss/multipart/parts?uploadId=xxx
2. 找出已上传的最大 partNum = N
3. 从 partNum = N+1 开始继续上传
4. complete 时合并：服务端返回的 parts + 客户端后续上传的 parts
```

---

## 5. 分片上传 - 完成

### `POST /oss/multipart/complete`

所有分片上传完毕后调用，OSS 合并所有分片为最终文件，返回可访问的 URL。

**请求**

- Query 参数:

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `uploadId` | String | 是 | 初始化返回的 uploadId |

- Body (JSON, `application/json`):

```json
[
  {"partNum": 1, "eTag": "D8E8FCA2DC0F896FD7CB4CB0031BA249", "size": 5242880},
  {"partNum": 2, "eTag": "C4CA4238A0B923820DCC509A6F75849B", "size": 5242880},
  {"partNum": 3, "eTag": "C4CA4238A0B923820DCC509A6F75849B", "size": 5242880},
  {"partNum": 4, "eTag": "C4CA4238A0B923820DCC509A6F75849B", "size": 3145728}
]
```

**响应**

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "url": "https://oss.starchase.xyz/mall/images/20260908/uuid.jpg",
    "objectName": "mall/images/20260908/uuid.jpg",
    "size": 20971520,
    "parts": [...]
  }
}
```

**说明**

- `parts` 列表必须包含所有已上传分片（包括之前已上传的部分），按 partNum 升序。
- 调用后 `uploadId` 失效。

**错误**

| code | 含义 |
|---|---|
| 404 | 参数验证失败（uploadId 无效、parts 为空） |
| 500 | OSS 合并失败（parts 不全、eTag 错误等） |

---

## 6. 分片上传 - 取消

### `DELETE /oss/multipart/abort`

取消分片上传，删除 OSS 上已上传的分片，释放存储。

**请求**

- Query 参数:

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `uploadId` | String | 是 | 初始化返回的 uploadId |

**响应**

```json
{
  "code": 200,
  "message": "操作成功",
  "data": null
}
```

**说明**

- 调用后 `uploadId` 失效。
- 已上传的分片会被 OSS 删除，不再计费。
- 不调用 abort 也不 complete 的 uploadId，OSS 默认保留 7 天后自动清理。

---

## 测试流程示例

### 简单上传（Postman）

1. `POST /oss/upload`
2. Body → form-data → Key=`file`, 类型切 File → 选图片
3. Send

### 分片上传断点续传（命令行 + Postman）

**1. 准备大文件并切片**

```bash
dd if=/dev/urandom of=test.bin bs=1m count=20    # 20MB 文件
split -b 5m test.bin chunk_                       # 切成 4 个 5MB 分片
ls chunk_*                                        # chunk_aa chunk_ab chunk_ac chunk_ad
```

**2. 初始化**

```
POST /oss/multipart/init?fileName=test.bin
→ {"uploadId":"xxx", "objectName":"...", "bucketName":"..."}
```

**3. 上传分片 1, 2**

```
POST /oss/multipart/upload?uploadId=xxx&partNum=1
Body form-data: file = chunk_aa
→ {"partNum":1, "eTag":"etag1", "size":5242880}

POST /oss/multipart/upload?uploadId=xxx&partNum=2
Body form-data: file = chunk_ab
→ {"partNum":2, "eTag":"etag2", "size":5242880}
```

**4. 模拟中断——停止操作**

**5. 续传：查询已上传分片**

```
GET /oss/multipart/parts?uploadId=xxx
→ [{"partNum":1, ...}, {"partNum":2, ...}]
```

**6. 从 partNum=3 继续**

```
POST /oss/multipart/upload?uploadId=xxx&partNum=3
Body form-data: file = chunk_ac
→ {"partNum":3, "eTag":"etag3", ...}

POST /oss/multipart/upload?uploadId=xxx&partNum=4
Body form-data: file = chunk_ad
→ {"partNum":4, "eTag":"etag4", ...}
```

**7. 完成**

```
POST /oss/multipart/complete?uploadId=xxx
Body JSON:
[
  {"partNum":1, "eTag":"etag1", "size":5242880},
  {"partNum":2, "eTag":"etag2", "size":5242880},
  {"partNum":3, "eTag":"etag3", "size":5242880},
  {"partNum":4, "eTag":"etag4", "size":5242880}
]
→ {"url":"https://oss.starchase.xyz/...", "size":20971520, ...}
```

**8. 验证**

浏览器打开返回的 `url`，应能下载到完整的 20MB 文件。

**9. 取消（如果想放弃）**

```
DELETE /oss/multipart/abort?uploadId=xxx
→ {"code":200, "data":null}
```

---

## 配置项

`application.yml`:

```yaml
aliyun:
  oss:
    endpoint: oss-cn-beijing.aliyuncs.com
    accessKeyId: xxx
    accessKeySecret: xxx
    bucketName: phil-bucket
    domain: oss.starchase.xyz          # 自定义域名，留空则用 bucket.endpoint
    dir:
      prefix: mall/images/
    allowed-extensions: jpg,jpeg,png,gif,bmp,webp
```

| 配置项 | 说明 |
|---|---|
| `endpoint` | OSS 区域节点 |
| `bucketName` | bucket 名 |
| `domain` | 自定义域名（CDN 或 CNAME），上传返回的 URL 用此域名。留空回退 `bucketName.endpoint` |
| `dir.prefix` | object 前缀，所有文件存到此目录下 |
| `allowed-extensions` | 简单上传允许的后缀白名单，逗号分隔。分片上传不校验后缀 |

---

## 通用响应格式

所有接口返回 `CommonResult<T>`:

```json
{
  "code": 200,
  "message": "操作成功",
  "data": ...
}
```

| code | 含义 |
|---|---|
| 200 | 成功 |
| 404 | 参数验证失败 |
| 500 | 系统失败 |
