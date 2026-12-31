* [ ] 

# 微信小程序视频素材规范

> 适用于所有商场定制项目中使用 `video` 组件播放的背景视频、动效视频、循环视频（如登录页背景、首页 banner 动效等）。微信小程序 `video` 组件解码能力有限，素材不合规会在固定位置卡顿。

---

## 核心要求（一句话）

**短视频、每秒一个关键帧、H.264 Baseline、开 faststart、体积 ≤ 1MB**

---

## 参数清单

| 项目              | 要求                          | 说明                                      |
| ----------------- | ----------------------------- | ----------------------------------------- |
| 时长              | 3~5 秒                        | 循环播放，太长用户等待久                  |
| 编码              | H.264                         | 不用 H.265/HEVC，小程序不支持             |
| Profile           | Baseline 或 Main              | 不要用 High profile，解码吃力             |
| GOP（关键帧间隔） | ≤ 1 秒（每秒至少 1 个 I 帧） | **最关键**，超长 GOP 会在固定点卡顿 |
| B 帧              | 不要                          | 移动端兼容性差                            |
| 分辨率            | 宽 750px，高度按比例          | 匹配设计稿宽，不要超分                    |
| 码率              | ≤ 500kbps                    | 文件越小加载越快                          |
| 文件大小          | ≤ 1MB                        |                                           |
| moov atom         | 前置（faststart）             | 首帧秒出，不用等整个文件下载完            |
| 像素格式          | yuv420p                       | 兼容性最好                                |

---

## 设计师导出指南

### After Effects

1. 合成 → 添加到 Adobe Media Encoder 队列
2. 格式选 **H.264**
3. 预设选 **匹配比特率 - 高比特率**，然后自定义：
   - **关键帧距离**：设为帧率数值（如 24fps 填 24，即每秒 1 个关键帧）
   - **配置文件**：Baseline
   - **勾选「Web 优化」**（即 faststart）
4. 调整目标比特率使文件 < 1MB

### Premiere Pro

1. 文件 → 导出 → 媒体
2. 格式：**H.264**
3. 视频选项卡：
   - **关键帧距离**：填帧率值（24fps → 24）
   - **配置文件**：Baseline
   - **级别**：3.1
4. 底部勾选「**使用最高渲染质量**」取消（不需要）
5. 在「**多路复用器**」选项卡选 **MP4**，勾选「**流式传输**」（faststart）

### 命令行验证（开发自检）

```bash
# 查看关键帧分布（应每秒一个）
ffprobe -v error -select_streams v -show_entries frame=pts_time,pict_type,key_frame -of csv video.mp4 | grep "frame,1"

# 查看编码信息
ffprobe -v error -show_entries format=duration,size,bit_rate -show_entries stream=codec_name,profile,width,height,r_frame_rate,bit_rate -of default video.mp4
```

---

## 验收标准

- [ ] 时长 3~5 秒
- [ ] H.264 Baseline/Main profile
- [ ] 每秒至少 1 个关键帧（ffprobe 验证）
- [ ] 无 B 帧
- [ ] moov 前置（faststart）
- [ ] 文件 ≤ 1MB
- [ ] 竖屏 750px 宽

---

## 不合规 vs 合规示例

### ❌ 不合规

原登录视频 `81dbicf5-a973-467d-89ae-cf75bbad2ead.mp4`：

- 13.375 秒，只有 2 个关键帧（0s + 12.5s）
- 中间 12 秒全是 P/B 帧超长 GOP
- 结果：播放到 12.5s 附近固定卡顿

### ✅ 合规

重编码后 `83d8qfcd-87da-4a62-8372-f08a40a90d16.mp4`：

- 同样 13.375 秒，改为每秒 1 个关键帧（14 个 I 帧）
- Constrained Baseline，无 B 帧，faststart
- 780KB / 465kbps，与原文件体积相同
- 结果：循环播放无卡顿

### 重编码命令参考

```bash
ffmpeg -y -i input.mp4 \
  -c:v libx264 -profile:v baseline -level 3.1 \
  -g 24 -keyint_min 24 -sc_threshold 0 -bf 0 \
  -pix_fmt yuv420p -an \
  -movflags +faststart \
  -preset slow -crf 28 \
  output.mp4
```

> `-g 24`：帧率 24fps 时每秒一个关键帧，按实际帧率调整
> `-bf 0`：禁用 B 帧
> `-crf 28`：质量与体积平衡，可调 23~30
> `-movflags +faststart`：moov 前置
