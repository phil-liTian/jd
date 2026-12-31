<template>
  <span class="iconfont" :class="icon.icon"></span>
</template>
<script lang="ts">
import { defineComponent, onMounted, computed } from 'vue'
import dataTypes from '@/scripts/dataType'
export default defineComponent({
  name: 'DataTypeIcon',
  props: {
    type: {
      type: Number,
      required: true,
    },
  },
  setup(props) {
    let icon = computed(() => {
      return (
        dataTypes.dataTypes_color.find((x) => x.id == props.type) || dataTypes.dataTypes_color.find((x) => x.id == 1)
      )
    })

    onMounted(() => {})

    return { icon }
  },
})
</script>
<style scoped lang="scss">
.type_icon {
  color: rgb(21, 214, 186);
  background-color: #40526d;
  padding: 0 4px;
  font-size: 12px;
  color: #f2f6fc;
  border: 1px solid #d9ecff;
  border-radius: 35px;
  line-height: 15px;
  margin-right: 4px;
}
.iconfont {
  display: inline-block;
  color: #5dd8d0;
  font-size: 12px;
  width: 24px;
  text-align: center;
  margin-right: 2px;
  transform: scale(0.7, 0.7);
}
</style>
