# DateRangePicker 时间范围选择器组件

## 概述

统一的时间范围选择组件，用于规范查询和导出的时间参数处理，默认1个月，最大支持2个月。

## 特性

- ✅ 默认时间范围：最近7天（可配置为1个月）
- ✅ 最大时间范围限制：2个月
- ✅ 自动修正超出限制的时间范围
- ✅ 快速选择按钮（最近7天、最近1个月）
- ✅ 统一的时间参数处理，兼容现有API
- ✅ 内置验证和错误提示

## 使用方法

### 基础用法

```vue
<template>
  <date-range-picker
    v-model="dateRange"
    :show-quick-select="true"
    default-type="week"
    @change="handleDateChange"
  />
</template>

<script>
import DateRangePicker from '@/components/DateRangePicker'

export default {
  components: {
    DateRangePicker
  },
  data() {
    return {
      dateRange: []
    }
  },
  methods: {
    handleDateChange(dateRange) {
      console.log('时间范围变化:', dateRange)
    }
  }
}
</script>
```

### 在查询和导出中使用

```vue
<template>
  <date-range-picker
    ref="dateRangePicker"
    v-model="searchForm.dateRange"
    :show-quick-select="true"
    default-type="week"
  />
</template>

<script>
import DateRangePicker from '@/components/DateRangePicker'
import { getDateRangeParams } from '@/utils/dateRange'

export default {
  components: {
    DateRangePicker
  },
  methods: {
    // 查询数据
    async fetchData() {
      // 统一处理时间参数
      const dateRangeParams = getDateRangeParams(this.searchForm.dateRange, {
        useSingleDate: true // 兼容现有API，只使用开始日期
      })
      
      const params = {
        ...dateRangeParams,
        // 其他参数...
      }
      
      // 调用API
      const response = await api.getData(params)
    },
    
    // 导出数据
    async handleExport() {
      // 统一处理时间参数，与查询保持一致
      const dateRangeParams = getDateRangeParams(this.searchForm.dateRange, {
        useSingleDate: true
      })
      
      const params = {
        ...dateRangeParams,
        // 其他参数...
      }
      
      // 调用导出API
      await api.exportData(params)
    },
    
    // 重置
    handleReset() {
      // 重置时间范围选择器
      this.$refs.dateRangePicker && this.$refs.dateRangePicker.reset()
    }
  }
}
</script>
```

## Props 属性

| 属性 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| value | Array | [] | 绑定的时间范围值，格式：['YYYY-MM-DD', 'YYYY-MM-DD'] |
| showQuickSelect | Boolean | true | 是否显示快速选择按钮 |
| defaultType | String | 'month' | 默认时间范围类型：'month' (1个月) 或 'week' (7天) |
| autoCorrect | Boolean | true | 是否自动修正超出限制的时间范围 |

## Events 事件

| 事件名 | 参数 | 说明 |
|--------|------|------|
| change | dateRange: Array | 时间范围变化时触发 |
| input | dateRange: Array | v-model 绑定值变化时触发 |
| description-change | description: String | 时间范围描述变化时触发 |

## Methods 方法

通过 ref 调用组件方法：

```javascript
// 获取时间范围参数（用于API请求）
const dateRangeParams = this.$refs.dateRangePicker.getDateRangeParams({
  useSingleDate: true // 兼容现有API
})

// 验证当前时间范围
const isValid = this.$refs.dateRangePicker.validate()

// 重置为默认时间范围
this.$refs.dateRangePicker.reset()
```

## 工具函数

### getDateRangeParams(dateRange, options)

统一处理时间范围参数，用于API请求。

```javascript
import { getDateRangeParams } from '@/utils/dateRange'

// 兼容现有API（只使用开始日期）
const params = getDateRangeParams(dateRange, {
  useSingleDate: true
})
// 返回: { sharingDate: '2024-01-01' }

// 使用开始和结束日期
const params = getDateRangeParams(dateRange)
// 返回: { startDate: '2024-01-01', endDate: '2024-01-31' }

// 自定义参数名
const params = getDateRangeParams(dateRange, {
  startKey: 'beginTime',
  endKey: 'endTime'
})
// 返回: { beginTime: '2024-01-01', endTime: '2024-01-31' }
```

### validateDateRange(dateRange)

验证时间范围是否在允许的限制内（最大2个月）。

```javascript
import { validateDateRange } from '@/utils/dateRange'

const isValid = validateDateRange(['2024-01-01', '2024-03-01']) // false，超过2个月
```

### getDefaultDateRange()

获取默认时间范围（最近1个月）。

```javascript
import { getDefaultDateRange } from '@/utils/dateRange'

const dateRange = getDefaultDateRange() // ['2024-01-01', '2024-01-31']
```

### getRecent7DaysRange()

获取最近7天的时间范围。

```javascript
import { getRecent7DaysRange } from '@/utils/dateRange'

const dateRange = getRecent7DaysRange() // ['2024-01-25', '2024-02-01']
```

## 时间范围规则

- **默认范围**：最近7天（可配置为1个月）
- **最大限制**：2个月（约60天）
- **超出处理**：自动调整为默认范围，并显示警告提示
- **日期格式**：YYYY-MM-DD
- **未来日期**：禁止选择

## 最佳实践

1. **统一入参**：查询和导出使用相同的时间参数处理逻辑
2. **默认值**：根据业务需求选择合适的默认时间范围
3. **错误处理**：利用组件的自动修正功能处理用户选择的无效时间范围
4. **用户体验**：提供快速选择按钮，提升操作效率
5. **兼容性**：使用 `useSingleDate: true` 兼容只使用开始日期的现有API

## 更新日志

- 2026-01-09: 初始版本，支持基本的时间范围选择和验证功能