<template>
  <!-- 下拉框筛选  -->
  <div class="ft-box">
    <span style="margin-right: 10px; flex-shrink: 0" v-if="formData.filterConfig.showName">{{ formData.filterConfig.fieldName }}</span>
    <extDatetime
      ref="timeRef"
      :width="formData.filterConfig.filterWidth"
      :key="JSON.stringify(formData.filterConfig.chartTime) + '1357'"
      :proptimeidx="0"
      :showType="1"
      :propDate="formData.filterConfig.chartTime"
      @timechange="
        (item) => {
          timechange(item)
        }
      "
    />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, inject, onBeforeUnmount } from 'vue'
import bus from '@/plugin/bus'
import extDatetime from '@/components/datetime/index.vue'
import storGlobal from '@/stores/global'
import common1Js from '@/script/common1'
const dayjs = inject('dayjs')
const globalStore = storGlobal()
const { basicInfo } = globalStore
const timeRef = ref(null)

const formData = reactive({
  filterType: 'date',
  filterConfig: {
    fieldName: '', //字段名称
    chartTime: [
      {
        mode: 'Relative',
        relative: {
          unit: 'Day',
          defines: [
            {
              unitValue: '0',
            },
          ],
        },
      },
    ],
    showName: false, //显示名称
    filterWidth: '',
  },
  reportRelate: [], //关联报表及字段
  location: '',
})

const emit = defineEmits(['changeitem'])

const props = defineProps<{
  propFilterInfo?: any
}>()

watch(props.propFilterInfo, (val) => {
  formData.filterConfig = JSON.parse(JSON.stringify(val.definition.settings.elementSet.content.filterConfig))
  formData.reportRelate = val.definition.settings.elementSet.content.reportRelate
  if (val.searchData && val.searchData.length == 0) {
    formData.filterConfig.chartTime = val.definition.settings.elementSet.content.filterConfig.chartTime
    formData.filterConfig.chartTime.length ? (formData.filterConfig.chartTime[0].chartkey = new Date().getTime()) : timeRef.value.clearTime()
  }
})

const timechange = (item?: any) => {
  if (item) {
    formData.filterConfig.chartTime = [item]
  }
  const time = item && item.mode == 'Relative' ? common1Js.getshowdata(dayjs, item, 'contrast') : item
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
      ele.prefilter.conditions[0].values = time ? [time.start, time.end] : []
    })
  })
  emit('changeitem', data)
}

onMounted(() => {
  Object.assign(formData, JSON.parse(JSON.stringify(props.propFilterInfo?.definition?.settings?.elementSet?.content)))
  if (formData.location === 'FilterBar') {
    timechange(formData.filterConfig.chartTime[0])
  }

  bus.on('active-trigger-date', (id) => {
    if (id == props.propFilterInfo.id) {
      timeRef.value && timeRef.value.timesubmit()
    }
  })
})
onBeforeUnmount(() => {
  bus.off('active-trigger-date')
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
