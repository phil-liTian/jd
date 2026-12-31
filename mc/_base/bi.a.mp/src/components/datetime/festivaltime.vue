<template>
  <div class="holiday">
    <el-select
      popper-class="thmemBottomMenu"
      v-model="holidayYear"
      size="small"
      :teleported="false"
      placeholder="请选择"
      @change="
        (item) => {
          checkHolidayYear(item, currenttime.mode)
        }
      "
    >
      <el-option v-for="(m, midx) in holidayYears" :key="midx" :label="m.label" :value="m.value"></el-option>
    </el-select>
    <ul class="dis_flex">
      <li v-for="(m, fidx) in festivals" :key="fidx + currenttime.mode">
        <span class="disabled" v-if="m.disabled">{{ m.name }}</span>
        <span class="canclick" v-else @click="clickfestival(m)">{{ m.name }}</span>
      </li>
    </ul>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import storGlobal from '@/stores/global'
import datejs from './datetimejs.js'
const globalStore = storGlobal()
const dayjs = inject('dayjs')

const props = defineProps<{
  currenttime?: any
}>()
const emit = defineEmits(['timechange'])
const currenttime = computed(() => props.currenttime)
const holidayYear = ref('')
const holidayYears = ref([])
const festivals = ref([])

const init = () => {
  getAllYears()
}
const getAllYears = () => {
  const yearLength = Number(dayjs().subtract(2012, 'year').format('YY'))
  let list = {}
  for (let i = 0; i <= yearLength; i++) {
    list = {
      value: 2012 + i,
      label: 2012 + i,
    }
    holidayYears.value.push(list)
  }
  holidayYear.value = holidayYears.value[yearLength].label
  if (globalStore.basicInfo) {
    checkHolidayYear(holidayYear.value, currenttime.value.mode)
  }
}
const checkHolidayYear = (item, type) => {
  let currentType = type == 'CustomFestival' ? 'Custom' : 'Statutory'
  festivals.value = globalStore.basicInfo.festivals
    .filter((x) => {
      return x.year == item && x.type == currentType
    })
    .map((x) => {
      x.disabled = dayjs(x.start).isAfter(dayjs())
      return x
    })
}
const clickfestival = (item) => {
  let date = []
  date[0] = item.start
  date[1] = item.end
  currenttime.value.start = item.start
  currenttime.value.end = item.end
  datejs.formattime(emit, currenttime.value)
}

onMounted(() => {
  init()
})
</script>
