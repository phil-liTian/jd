<template>
  <div class="config-list-item">
    <template v-for="(item, index) in visibleConfigItems">
      <!-- 使用可复用的表单项渲染组件 -->
      <el-form-item v-if="item.type !== 'list'" :key="`${item.type}-${item.key || index}`" :label="item.name"
        :required="!!item.required" :error="getFieldError(item.key)" class="nested-form-item">
        <FormItemRenderer :item="item" v-model="formData" :is-init="isInit" :size="'small'" :mode="'form'"
          :item-prefix="itemPrefix" />
      </el-form-item>

      <!-- 嵌套列表类型：卡片式 ListEditor，递归支持子项下再挂 list -->
      <el-form-item v-else-if="item.type === 'list'" :key="`list-${item.key || index}`" :label="item.name"
        :required="!!item.required" class="nested-form-item">
        <ListEditor
          :item="item"
          :value="formData"
          :is-init="isInit"
          :item-prefix="itemPrefix"
          :field-errors="fieldErrors"
          richtext-in-dialog
          :depth="1"
        />
      </el-form-item>
    </template>
  </div>
</template>

<script>
import FormItemRenderer from './FormItemRenderer.vue'
import ListEditor from './ListEditor.vue'

export default {
  name: 'ConfigListItem',
  components: {
    FormItemRenderer,
    ListEditor
  },
  props: {
    configItems: {
      type: Array,
      default: () => []
    },
    formData: {
      type: Object,
      default: () => ({})
    },
    itemPrefix: {
      type: String,
      default: ''
    },
    isInit: {
      type: Boolean,
      default: false
    },
    fieldErrors: {
      type: Object,
      default: null
    }
  },
  data() {
    return {}
  },
  computed: {
    // 填值界面：跳过被标记为隐藏（hidden）的配置项，不渲染、不参与校验
    visibleConfigItems() {
      return (this.configItems || []).filter(it => !it.hidden)
    }
  },
  methods: {
    // 顶层字段错误（key 全局唯一，直接以 item.key 取）
    getFieldError(key) {
      const err = this.fieldErrors && this.fieldErrors[key]
      return (err && err.message) || ''
    }
  }
}
</script>

<style scoped lang="scss">
.config-list-item {
  padding: 4px 0;
}

.nested-form-item {
  margin-bottom: 24px;
  padding-bottom: 20px;
  border-bottom: 1px dashed var(--cl-border-soft, #ebeef5);

  &:last-child {
    border-bottom: none;
  }
}

.nested-form-item ::v-deep .el-form-item__label {
  font-size: 13px;
  font-weight: 600;
  color: var(--cl-text, #303133);
  line-height: 36px;
}

.item-description {
  margin-top: 6px;
  font-size: 12px;
  color: var(--cl-text-secondary, #909399);
  line-height: 1.5;
}
</style>