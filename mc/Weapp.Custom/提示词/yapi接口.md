# YApi 接口管理指南

## 新增接口

### 步骤说明

1. 通过 yapi search 查询接口（例如：`/HJCar/GetOrderList`）
2. 在 `custom/定制通用文件夹/extra/apis` 下新增该接口
3. 完善接口的入参、出参以及响应体

### 参考模板

```javascript
import instance from './instance'
import { ApiFunction } from '../../../../@types/api'
import { customV3BaseUrl, customV3Options } from './apiConfig'

export const getFocusPhotos: ApiFunction<
  {
    Code: string
  },
  FocusPhotosData
> = function (data) {
  return instance(uris.getFocusPhotos, data, true, customV3Options)
}
```

### 注意事项

1. 无需考虑 header 和 mallId
2. baseUrl 从 apiConfig 中的 `customV3BaseUrl` 获取

## 查询接口详情

当列表接口的 requestBody 为空时，需要查询该接口详情。