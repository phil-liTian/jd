# mp.custom 开发规则

> 本文档以**实际代码**为准整理,修正了 CLAUDE.md 中与代码不符的描述。定制化多商场管理后台,新增功能务必遵循以下约定。

## 一、技术栈

- Vue 2 + Element UI + Vuex + Vue Router
- axios(经 `src/utils/request` 封装)
- Tailwind CSS(样式优先原子类)
- Prettier:单引号 / 无分号 / 2 空格缩进

## 二、目录规范

定制功能按**商场缩写**隔离,互不干扰(30+ 商场项目):

- 页面:`src/views/custom/{缩写}/`
- 接口:`src/api/{缩写}-api.js`

## 三、API 定义规范

参考 `src/api/jm-api.js` 范式:

```js
import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3 // = /api/customv3

export function getXxxList(data) {
  return request({ url: baseUrl + '/JM/GetXxxList', data })
}
```

要点:

- **具名导入** `import { request } from '@/utils/request'`
- baseUrl 一律走**环境变量**(见 `.env.production` 等),禁止硬编码域名
- `request` 默认即 `method: 'post'`,无需手写 `method`
- `MallID` 由 `request_fn` 自动注入,业务代码**不用手动传**

## 四、响应格式铁律

响应结构:`{ m, e, d: { bizCode, data, msg } }`

- HTTP 层由拦截器统一处理:`res.m == 1` 才透传;失败自动 `Message` 报错并按 code 跳转(未授权 / 未登录等)
- 业务层**只判 `res.d.bizCode === 1`** 为成功
- 成功数据取 `res.d.data`
- **禁止** `res.d.data || res.d` 这类兜底写法

> 注意:后端 HTTP 恒返回 200,业务成败通过 `bizCode` 表达(`bizCode=0` 失败并带 `msg`)。

## 五、禁止修改公共层

以下公共基础设施**不得改动**,只可调用:

- `src/utils/request*`(request_fn / request_fnV2 / request_auth / 拦截器)
- Vuex `store`
- Vue Router `router`

## 六、样式规范

- 优先使用 Tailwind 原子类
- 遵循现有页面模板结构,保持与同商场其它页面一致

## 七、参考文档

- `CLAUDE.md`、`.joyspec/project.md`:完整开发文档
- `.claude/skills/`:api-integration / element-ui-patterns / vue-page-generator 等技能指引
