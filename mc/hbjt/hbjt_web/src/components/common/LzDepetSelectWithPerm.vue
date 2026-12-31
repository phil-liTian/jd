<!--
使用(仅能查询当前操作人部门及子部门等门店)
<lz-depet-select-with-perm
 v-model="select"
 placeholder="搜索部门名称/编码"
/>

-->

<template>
  <div class="lz-select">
    <el-select
      :model-value="props.modelValue"
      filterable
      remote
      :placeholder="props.placeholder"
      :remote-method="remoteMethod"
      :loading="loading"
      clearable
      @change="changeVal"
      remote-show-suffix
      :style="{ width: `${width}px` }"
    >
      <el-option
        v-for="item in options"
        :key="item.deptId"
        :label="item.deptName"
        :value="valueType ? item.deptName : item.deptId"
      >
        <div class="options-label">
          <div>
            {{ item.deptName }}
          </div>
          <div>
            {{ item.deptId }}
          </div>
        </div>

      </el-option>
    </el-select>
  </div>
</template>
<script setup lang="ts">
import { getDeptList } from '@/api/memberStaff';

interface Props {
  modelValue: string;
  placeholder?: string;
  valueType?: number; // [number]  [default=1] 0: 使用code作为选中值 1: 使用name作为选中值
  width?: number;
}
const loading = ref(false);
/**
 * @param placeholder [string]
 * @param width [string] [default=300]
 */
const selectData = withDefaults(defineProps<Props>(), {
  modelValue: '',
  placeholder: '请输入门店名称/编码',
  valueType: 0,
  width: 300,
});
const props = ref(selectData);
const initOptions = ref<any[]>([]);
const options = ref<any[]>([]);
const emit = defineEmits(['change', 'update:modelValue']);

const remoteMethod = (query?: string) => {
  if (query) {
    if (initOptions.value.length) {
      options.value = initOptions.value.filter((item: any) => (item.deptName.indexOf(query) > -1 || item.deptId.indexOf(query) > -1));
    } else {
      options.value = [];
    }
    return;
  }
  if (initOptions.value.length) {
    options.value = initOptions.value;
    return;
  }
  loading.value = true;
  getDeptList().then((res: any) => {
    if (res.data.errno === 0) {
      initOptions.value = res.data.data || [] as any;
      options.value = initOptions.value;
    }
  }).finally(() => {
    loading.value = false;
  });
};
const changeVal = (newVal: string) => {
  emit('update:modelValue', newVal);
  const foundItem = newVal && options.value.find((item: any) => (props.value.valueType ? item.deptName === newVal : item.deptId === newVal));
  emit('change', newVal ? foundItem : null);
};

remoteMethod();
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
