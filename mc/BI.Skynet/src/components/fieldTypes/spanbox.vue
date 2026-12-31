<template>
  <div class="pageitem">
    <span>{{ spanvalue }}</span>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'

export default defineComponent({
  name: 'Spanbox',
  props: ['itemprop', 'modelval'],
  watch: {
    modelval: function () {
      const typelist: any = this.itemprop.options.find((x: any) => x.value === this.modelval)
      this.spanvalue = typelist.label
    },
  },
  setup(props, context) {
    const spanvalue = ref('')
    const typelist: any = props.itemprop.options.find((x: any) => x.value === props.modelval)
    spanvalue.value = typelist.label

    return {
      spanvalue,
    }
  },
})
</script>

<style scoped lang="scss"></style>
