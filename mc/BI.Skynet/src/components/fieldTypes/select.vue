<template>
  <div class="pageitem">
    <el-select v-model="selectvalue" @change="selectChange">
      <el-option v-for="(item, index) in showoptions" :key="index" :label="item.label" :value="item.value"> </el-option>
    </el-select>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'Select',
  props: ['itemprop', 'modelval'],
  setup(props, context) {
    let selectvalue = ref('') // 选择值
    let showoptions = ref(Array) // 显示属性
    selectvalue.value = props.modelval
    showoptions.value = props.itemprop.options
    const selectChange = (value: string) => {
      context.emit('update:modelval', value)
      context.emit('valuechange')
    }
    return {
      selectvalue,
      showoptions,

      selectChange,
    }
  },
  methods: {
    selectChange() {
      this.$forceUpdate()
    },
  },
})
</script>

<style scoped lang="scss"></style>
