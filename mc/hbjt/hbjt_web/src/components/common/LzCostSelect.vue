<!--
使用
<lz-cost-select
 v-model="select"
 :value-type="0"
 placeholder=""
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
        :key="item.belongCode"
        :label="item.belongName"
        :value="props.valueType ? item.belongName : item.belongCode"
      >
        <div class="options-label">
          <div>
            {{ item.belongName }}
          </div>
          <div>
            {{ item.belongCode }}
          </div>
        </div>

      </el-option>
    </el-select>
  </div>
</template>
<script setup lang="ts">
import { selectBelong } from '@/api/belong';

interface Props {
  modelValue: string;
  valueType: number;
  deptType: number;
  placeholder?: string;
  width?: number;
}
const loading = ref(false);
/**
 * @param valueType  [number]  [default=1] 0: 使用code作为选中值 1: 使用name作为选中值
 * @param placeholder [string]
 * @param width [number] [default=200]
 */
const selectData = withDefaults(defineProps<Props>(), {
  modelValue: '',
  valueType: 0,
  placeholder: '请输入成本归属名称/编码',
  width: 200,
});
const props = ref(selectData);
const options = ref<any[]>([]);
const emit = defineEmits(['update:modelValue']);
const remoteMethod = (query: string) => {
  if (!query) {
    options.value = [];
    return;
  }
  loading.value = true;
  selectBelong({
    belongName: query,
    pageNum: 1,
    pageSize: 9999,
  } as any).then((res: any) => {
    if (!res.errno) {
      options.value = res.rows || [] as any;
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
