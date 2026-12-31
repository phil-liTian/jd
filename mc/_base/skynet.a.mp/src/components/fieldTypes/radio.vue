<template>
  <div class="pageitem">
    <el-radio-group v-model="radiovalue" @change="radioChange">
      <el-radio v-for="(item, index) in radiolist" :key="index" :label="item.label">{{ item.name }}</el-radio>
    </el-radio-group>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'Radio',
  props: ['itemprop', 'modelval'],
  watch: {
    modelval: function () {
      this.radiovalue = this.modelval
    },
  },
  setup(props, context) {
    let radiovalue = ref('')
    let radiolist = ref(Array) // 显示属性
    radiovalue.value = props.modelval
    radiolist.value = props.itemprop.options

    const radioChange = (value: string) => {
      context.emit('update:modelval', value)
    }
    return {
      radiovalue,
      radiolist,
      radioChange,
    }
  },
})
</script>

<style scoped lang="scss"></style>
