# OSS 文件上传（后端实现说明）

> IM 的图片/文件/语音上传走**阿里云 OSS**。本文档是后端实现指南，参考 p-mall 项目的 `OssController` / `OssServiceImpl`。
> 对应 [api.md](./api.md) 第 6 节「文件 File」——那里的 `/api/file/upload` 即此处的简单上传。

## 依赖

```xml
<dependency>
    <groupId>com.aliyun.oss</groupId>
    <artifactId>aliyun-sdk-oss</artifactId>
</dependency>
```

## 配置（application.yml）

```yaml
aliyun:
  oss:
    endpoint: oss-cn-hangzhou.aliyuncs.com
    accessKeyId: ${OSS_AK}          # 走环境变量，勿硬编码
    accessKeySecret: ${OSS_SK}
    bucketName: im-chat
    dir:
      prefix: chat/                 # 对象名前缀，可按日期再分目录
    allowed-extensions: jpg,jpeg,png,gif,webp,pdf,doc,docx,xls,xlsx,zip,mp3,amr
    domain:                         # 自定义 CDN 域名，空则用 bucket 默认域名
    max-size: 104857600             # 单文件上限 100MB
```

`OSSClient` 用 `endpoint + AK/SK` 在 `OssConfig` 里初始化为 Bean。

## 对象命名

避免文件名冲突与中文路径问题：`前缀 + 日期目录 + UUID + 扩展名`。

```
chat/2026-09-16/9f8e7d6c5b4a.jpg
```

原始文件名单独存进 `attachment.file_name`（见 database.md），OSS 上只用 UUID 名。

---

## 接口一：简单上传（小文件，图片/普通文件）

对应 IM 场景：发图片、发普通文件、语音。前端拿到返回 URL 后，再经 WebSocket 发带 `attachments` 的消息。

**POST `/api/file/upload`** · `multipart/form-data`，字段 `file`

```java
@PostMapping("/upload")
public CommonResult<OssUploadResult> upload(@RequestParam("file") MultipartFile file) {
    // 1. 校验：非空、扩展名在 allowed-extensions、大小 <= max-size
    // 2. 生成对象名，ossClient.putObject(bucket, objectName, inputStream)
    // 3. 拼 URL 返回
}
```

返回：
```json
{ "name": "photo.jpg", "url": "https://im-chat.oss-.../chat/2026-09-16/xxx.jpg",
  "size": 204800, "contentType": "image/jpeg" }
```
> 图片的 width/height 由后端读取后一并写入 `attachment` 表（api.md 的消息附件结构含 width/height）。

**校验失败**返回 `4001`（见 api.md 错误码）：文件过大 / 扩展名不支持。

---

## 接口二：分片上传（大文件，可选）

大文件（如大视频、大压缩包）用 OSS Multipart，支持断点续传。IM 首版**可先不做**，需要时按此实现。

| 步骤 | 方法 | 路径 | 入参 | 返回 |
|------|------|------|------|------|
| ① 初始化 | POST | `/api/file/multipart/init` | `fileName` | `uploadId, objectName, bucketName` |
| ② 上传分片 | POST | `/api/file/multipart/upload` | `uploadId, partNum, file` | `partNum, eTag, size` |
| ③ 查已传分片 | POST | `/api/file/multipart/parts` | `uploadId` | `[{partNum, eTag, size}]` |
| ④ 完成合并 | POST | `/api/file/multipart/complete` | `uploadId, parts[]` | `url, objectName, size, parts` |
| ⑤ 取消 | POST | `/api/file/multipart/abort` | `uploadId` | — |

对应 OSS SDK：`InitiateMultipartUploadRequest` → `UploadPartRequest` → `ListParts` → `CompleteMultipartUploadRequest` → `AbortMultipartUpload`。

> **注意**：p-mall 原实现里 `parts`/`abort` 用了 GET/DELETE，本项目 api.md 已统一全 POST，此处路径与方法按本项目规范（全 POST）对齐。
> `uploadId → objectName` 的映射，服务端用 `ConcurrentHashMap` 内存缓存即可（参考 p-mall）；如需重启不丢，改用 Redis。

---

## 实现要点

- **校验放前面**：扩展名、大小在读流前先判，参数错误抛 `IllegalArgumentException` → `validateFailed`。
- **流要关**：`try (InputStream in = file.getInputStream())`，用完即关。
- **AK/SK 走环境变量**，不进代码不进 git。
- **返回统一包裹** `CommonResult`（对应 api.md 的 `{code,msg,data}`）。
- **附件落库**：上传成功后信息写入 `attachment` 表，`file_url` 存 OSS URL。
