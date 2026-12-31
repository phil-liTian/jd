<template>
  <!-- 下拉框筛选  -->
  <div class="ft-box">
    <span style="margin-right: 10px; flex-shrink: 0" v-if="formData.filterConfig.showName">{{ formData.filterConfig.fieldName }}</span>
    <el-input
      v-model="searchData.input"
      style="min-width: 150px"
      :style="`width:${formData.filterConfig.filterWidth}px`"
      :placeholder="formData.filterConfig.defaultCont"
      clearable
      @change="inputChange"
      size="default"
    ></el-input>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'

const formData = reactive({
  filterType: 'condition',
  filterConfig: {
    fieldName: '', //字段名称
    defaultCont: '', //默认文案
    showName: false, //显示名称
    filterWidth: '',
  },
  reportRelate: [], //关联报表及字段
  location: 'Dashboard',
})

const emit = defineEmits(['changeitem'])

const searchData = reactive({
  input: '',
})

const props = defineProps<{
  propFilterInfo?: any
}>()

watch(props.propFilterInfo, (val) => {
  formData.filterConfig = val.definition.settings.elementSet.content.filterConfig
  formData.reportRelate = val.definition.settings.elementSet.content.reportRelate
  if (val.searchData && val.searchData.length == 0) {
    searchData.input = ''
  }
})

const inputChange = (val) => {
  const data = JSON.parse(JSON.stringify(formData.reportRelate))
  data.forEach((element) => {
    delete element.name
    element.dataSets.forEach((ele) => {
      delete ele.name
      delete ele.category
      delete ele.prefilter.conditions[0].id
      delete ele.prefilter.conditions[0].key
      delete ele.prefilter.conditions[0].name
      delete ele.prefilter.conditions[0].value
      delete ele.prefilter.conditions[0].eventID
      ele.prefilter.conditions[0].values = val ? [val] : []
    })
  })
  emit('changeitem', data)
}

onMounted(() => {
  Object.assign(formData, props.propFilterInfo?.definition?.settings?.elementSet?.content)
})
</script>

<style lang="scss" scoped>
.ft-box {
  height: 100%;
  overflow: auto;
  display: flex;
  align-items: center;
  @include theme_color2($highcolor-cheng);
}
</style>
