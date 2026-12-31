<template>
  <div class="text-element">
    <tinymceTemp ref="tinymceRef" :propcontent="propsitem.elementSet.content" />
  </div>
  <div class="dialog-footer">
    <el-button class="cancel" round @click="cancel">取 消</el-button>
    <el-button type="primary" round @click="save">保 存</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import tinymceTemp from './tinymceTemp.vue'

const props = defineProps<{
  propsitem?: any
}>()
const emit = defineEmits(['changeitem', 'cancel'])

const tinymceRef = ref(null)

const cancel = () => {
  emit('cancel')
}
const save = () => {
  const contentval = tinymceRef.value.exportParam()
  emit('changeitem', contentval)
}
</script>
<style lang="scss" scoped>
.text-element {
  height: calc(100% - 60px);
}
.dialog-footer {
  margin: 10px -20px 0;
  padding: 15px 20px 0;
  @include theme_border_color($theme-border-light);
  border-right: none !important;
  border-left: none !important;
  border-bottom: none !important;
  display: flex;
  justify-content: end;
}
</style>
