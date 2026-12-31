<template>
  <div class="pageitem">
    <el-checkbox-group v-model="checkvalue" @change="checkChange">
      <el-checkbox v-for="(item, index) in checklist" :key="index" :label="item.value">{{ item.label }}</el-checkbox>
    </el-checkbox-group>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'Checkbox',
  props: ['itemprop', 'modelval'],
  watch: {
    modelval: function () {
      this.checkvalue = this.modelval
    },
  },
  setup(props, context) {
    let checkvalue = ref(Array)
    let checklist = ref(Array) // 显示属性
    checkvalue.value = props.modelval
    checklist.value = props.itemprop.options

    const checkChange = (value: string[]) => {
      context.emit('update:modelval', value)
    }
    return {
      checkvalue,
      checklist,
      checkChange,
    }
  },
})
</script>

<style scoped lang="scss"></style>
