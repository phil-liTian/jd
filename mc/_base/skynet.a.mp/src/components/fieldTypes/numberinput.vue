<template>
  <div class="pageitem">
    <el-input v-model.trim="inputvalue" :disabled="itemprop.disabled" maxlength="5" @input="inputChange"></el-input>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'numberInput',
  props: ['itemprop', 'modelval'],
  watch: {
    modelval: function () {
      this.inputvalue = this.modelval
    },
  },
  setup(props, context) {
    const inputvalue = ref(0)
    inputvalue.value = props.modelval

    const inputChange = (value: any) => {
      if (value) {
        inputvalue.value = value = value.toString().replace(/[^\d]/g, '') || 0
      }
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
