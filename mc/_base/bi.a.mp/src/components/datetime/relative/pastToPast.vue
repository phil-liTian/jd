<template>
  <div v-if="customSecond.length > 0">
    <span>从过去第</span>
    <el-input v-model="customSecond[0].passVal" size="small" @input="customSecondChange"></el-input>
    <el-select class="thmemBottomMenu" v-model="dateType" size="small" :teleported="false" placeholder="请选择" @change="customSecondChange">
      <el-option v-for="m in customSecond[0].passcustomopts" :key="m.value" :label="m.label" :value="m.value"></el-option>
    </el-select>
    <span>至 过去第</span>
    <el-input v-model="customSecond[1].passVal" size="small" @input="customSecondChange"></el-input>
    <span v-text="datejson.dateDictionary[dateType]"></span>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import datejson from '../datejson'

const props = defineProps<{
  currenttime?: any
}>()
const emit = defineEmits(['changeitem', 'timecancel', 'timesubmit'])
const currenttime = computed(() => props.currenttime)
const dateType = ref('Day')
const customSecond = ref([])

const init = () => {
  const relative = currenttime.value.relative
  // 初始化 是否回显
  if (!relative || (relative.mode && relative.mode !== 'FromPastToPast') || relative.defines.length == 1) {
    customSecond.value = [
      {
        passVal: '7',
        passcustomopts: datejson.timeunits,
      },
      {
        passVal: '1',
      },
    ]
  } else {
    // 若是回显
    dateType.value = relative.unit
    if (relative.defines.length == 2) {
      customSecond.value = [
        {
          passVal: -relative.defines[0].unitValue,
          passcustomopts: datejson.timeunits,
        },
        {
          passVal: -relative.defines[1].unitValue,
        },
      ]
      getCustomTime()
    }
  }
}
const customSecondChange = (item) => {
  exportcurrenttime()
}
const getCustomTime = () => {
  let relative = {
    mode: 'FromPastToPast',
    unit: dateType.value,
    defines: [
      {
        unitValue: '-' + customSecond.value[0].passVal,
      },
      {
        unitValue: '-' + customSecond.value[1].passVal,
      },
    ],
  }
  currenttime.value.relative = relative
}

const exportcurrenttime = () => {
  getCustomTime()
}

onMounted(() => {
  init()
})
defineExpose({ exportcurrenttime })
</script>

<style lang="scss" scoped></style>
