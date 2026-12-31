<!--
使用
<lz-card-select
 v-model="select"
 :dept-type="1"
 :value-type="0"
 placeholder="搜索部门名称/编码"
 :width="200"
/>

const select = (val) => { console.log(val) }
-->

<template>
  <div class="lz-select">
    <el-select
      :model-value="props.modelValue"
      filterable
      remote
      reserve-keyword
      :placeholder="props.placeholder"
      :remote-method="remoteMethod"
      :loading="loading"
      clearable
      @change="changeVal"
      :style="{ width: `${width}px` }"
    >
      <el-option
        v-for="item in options"
        :key="item.couponId"
        :label="item.couponName"
        :value="props.valueType ? item.couponName : item.couponId"
      >
        <div class="options-label">
          <div>
            {{ item.couponName }}
          </div>
          <div>
            {{ item.couponId }}
          </div>
        </div>

      </el-option>
    </el-select>
  </div>
</template>
<script setup lang="ts">
import { getAllCards } from '@/api/department';

interface Props {
  modelValue: string;
  valueType: number;
  deptType: number;
  placeholder: string;
  width?: number;
}
const loading = ref(false);
/**
 * @param valueType  [number]  [default=1] 0: 使用code作为选中值 1: 使用name作为选中值
 * @param deptType [string] [default=0] 0: 部门&经销店 1：经销店
 * @param placeholder [string]
 * @param width [number] [default=200]
 */
const selectData = withDefaults(defineProps<Props>(), {
  modelValue: '',
  valueType: 0,
  deptType: 0,
  placeholder: '请输入卡券名称/编码',
  width: 200,
});
const props = ref(selectData);
const options = ref<any[]>([]);
const emit = defineEmits(['update:modelValue']);

const apis = [
  getAllCards,
];
const remoteMethod = (query: string) => {
  if (!query) {
    options.value = [];
    return;
  }
  loading.value = true;
  apis[0]({
    couponName: String(query),
  }).then((res: any) => {
    if (!res.errno) {
      options.value = (res.data.list || [] as any).slice(0, 6);
    }
  }).finally(() => {
    loading.value = false;
  });
};
const changeVal = (newVal: string) => {
  emit('update:modelValue', newVal);
};
</script>
<style scoped lang="scss">

.options-label {
  display: flex;
  justify-content: space-between;
}
.el-select-dropdown__item {
  padding: 0 10px;
}

</style>
