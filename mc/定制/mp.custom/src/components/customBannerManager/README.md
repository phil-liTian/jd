# 轮播图管理组件 (custom-banner-manager)

一个功能完整的轮播图管理组件，支持添加、编辑、删除、排序轮播图，并集成图片上传和系统功能选择。

## 🎯 功能特点

- ✅ **添加轮播图** - 支持添加新的轮播图项目
- ✅ **编辑轮播图** - 修改现有轮播图信息
- ✅ **删除轮播图** - 删除不需要的轮播图
- ✅ **位置排序** - 上下移动调整轮播图顺序
- ✅ **图片上传** - 集成图片上传组件
- ✅ **系统功能选择** - 关联系统功能和跳转链接
- ✅ **数据双向绑定** - 支持 v-model 双向绑定
- ✅ **响应式设计** - 适配不同屏幕尺寸

## 📦 安装和使用

### 基础使用

```vue
<template>
  <custom-banner-manager 
    v-model="bannerList"
    :recommended-size="{ width: 750, height: 1020 }"
    @change="handleBannerChange"
  />
</template>

<script>
import customBannerManager from '@/components/customBannerManager/index.vue'

export default {
  components: {
    customBannerManager
  },
  data() {
    return {
      bannerList: []
    }
  },
  methods: {
    handleBannerChange(newBannerList) {
      console.log('轮播图数据更新:', newBannerList)
    }
  }
}
</script>
```

## ⚙️ 组件属性

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `value` / `v-model` | Array | `[]` | 轮播图数据数组 |
| `recommendedSize` | Object | `{ width: 750, height: 1020 }` | 推荐图片尺寸 |
| `loading` | Boolean | `false` | 是否显示加载状态 |

## 📡 组件事件

| 事件名 | 参数 | 说明 |
|--------|------|------|
| `input` | `Array` | 数据变更事件（用于 v-model） |
| `change` | `Array` | 数据变更事件 |

## 🏗️ 数据结构

每个轮播图项目包含以下字段：

```javascript
{
  Title: "轮播图标题",          // 轮播图标题
  Photo: "图片地址",           // 图片URL
  SystemId: "系统功能ID",       // 关联的系统功能ID
  Url: "跳转地址",             // 跳转链接
  SystemDesc: "功能描述"        // 系统功能描述
}
```

## 🎨 样式自定义

组件提供了以下样式类名供自定义：

- `.custom-banner-manager` - 组件根容器
- `.manager-header` - 添加按钮区域
- `.banner-table` - 轮播图表格
- `.text-ellipsis` - 文本省略样式
- `.upload-tip` - 上传提示文字

## 🔧 高级配置

### 自定义图片尺寸

```vue
<custom-banner-manager 
  v-model="bannerList"
  :recommended-size="{ width: 750, height: 350 }"
/>
```

### 显示加载状态

```vue
<custom-banner-manager 
  v-model="bannerList"
  :loading="isLoading"
/>
```

## 📋 使用示例

### 示例1: 基础轮播图管理

```vue
<template>
  <div>
    <h3>首页轮播图管理</h3>
    <custom-banner-manager 
      v-model="homeBanners"
      @change="onBannerChange"
    />
  </div>
</template>

<script>
import customBannerManager from '@/components/customBannerManager/index.vue'

export default {
  components: { customBannerManager },
  data() {
    return {
      homeBanners: [
        {
          Title: '新品上市',
          Photo: 'https://example.com/banner1.jpg',
          SystemId: 'new_product',
          Url: '/products/new',
          SystemDesc: '跳转到新品页面'
        }
      ]
    }
  },
  methods: {
    onBannerChange(banners) {
      console.log('轮播图更新:', banners)
      // 可以在这里调用API保存数据
    }
  }
}
</script>
```

### 示例2: 活动轮播图管理

```vue
<template>
  <el-form-item label="活动轮播图：">
    <custom-banner-manager 
      v-model="activity.banners"
      :recommended-size="{ width: 750, height: 1020 }"
    />
    <div class="help-block">建议上传750×1020px尺寸的图片</div>
  </el-form-item>
</template>

<script>
import customBannerManager from '@/components/customBannerManager/index.vue'

export default {
  components: { customBannerManager },
  data() {
    return {
      activity: {
        banners: []
      }
    }
  }
}
</script>
```

## 🐛 常见问题

### Q: 保存按钮一直转圈怎么办？
A: 检查系统功能组件是否正常工作，或者使用"仅保存基础信息"按钮。

### Q: 轮播图数据没有更新？
A: 确保正确使用了 `v-model` 或监听了 `change` 事件。

### Q: 图片上传失败？
A: 检查图片格式和大小是否符合要求，确保上传接口正常。

## 🔗 相关组件

- [custom-upload](../customUpload) - 图片上传组件
- [custom-system](../custom-system) - 系统功能选择组件