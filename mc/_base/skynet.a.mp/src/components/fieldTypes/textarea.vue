<template>
  <div class="pageitem">
    <el-input
      type="textarea"
      v-model="textareavalue"
      :placeholder="itemprop.placeholder"
      @input="textareaChange"
    ></el-input>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'Textarea',
  props: ['itemprop', 'modelval'],
  watch: {
    modelval: function () {
      this.textareavalue = this.modelval
    },
  },
  setup(props, context) {
    const textareavalue = ref('')
    textareavalue.value = props.modelval

    const textareaChange = (value: string) => {
      context.emit('update:modelval', value)
    }
    return {
      textareavalue,
      textareaChange,
    }
  },
})
</script>

<style scoped lang="scss"></style>
