<!--
 * @Author: jinyue
 * @Date: 2024/11/14
 * @Desc: 自定义下拉组件
 -->
<template>
  <el-select
    v-model="newValue"
    :placeholder="placeholder"
    :size="size"
    v-bind="$attrs"
    @change="handleChange"
  >
    <el-option v-for="item in data" :key="item[valueKey]" :label="item[labelKey]" :value="item[valueKey]" :disabled="item.disabled">
      <slot :label="item[labelKey]" :value="item[valueKey]" />
    </el-option>
  </el-select>
</template>

<script lang="ts" setup>
import { computed } from 'vue';

interface Props {
  data: Array<Record<string, any>>
  modelValue: any
  labelKey?: string
  valueKey?: string
  remote?: boolean
  placeholder?: string
  size?: 'default' | 'small' | 'large'
  // eslint-disable-next-line vue/require-default-prop
  remoteMethod?: (query: string) => void,
}

const props = withDefaults(defineProps<Props>(), {
  labelKey: 'label',
  valueKey: 'value',
  placeholder: '请选择',
  size: 'default', // 设置默认值为 'default'
});

// 定义 emit 类型
interface EmitEvent {
  (e: 'update:modelValue', value: any): void
  (e: 'change', value: any): void
}

const emit = defineEmits<EmitEvent>();

// 直接使用 v-model，简化代码
const newValue = computed({
  get() {
    return props.modelValue;
  },
  set(value) {
    emit('update:modelValue', value);
  },
});

// 处理 change 事件
const handleChange = (value: any) => {
  emit('change', value);

  // 处理 remoteMethod 的调用，如果有的话
  if (props.remote && props.remoteMethod) {
    props.remoteMethod(value);
  }
};
</script>
