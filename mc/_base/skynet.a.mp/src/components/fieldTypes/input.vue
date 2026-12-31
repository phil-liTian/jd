<template>
  <div class="pageitem">
    <el-input
      v-model="inputvalue"
      :placeholder="itemprop.placeholder"
      :disabled="itemprop.disabled"
      @input="inputChange"
    ></el-input>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'Input',
  props: ['itemprop', 'modelval'],
  watch: {
    modelval: function () {
      this.inputvalue = this.modelval
    },
  },
  setup(props, context) {
    const inputvalue = ref('')
    inputvalue.value = props.modelval

    const inputChange = (value: string) => {
      context.emit('update:modelval', value)
    }
    return {
      inputvalue,
      inputChange,
    }
  },
})
</script>

<style scoped lang="scss"></style>
