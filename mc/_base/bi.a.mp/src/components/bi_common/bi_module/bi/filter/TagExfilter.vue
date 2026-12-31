<template>
  <div class="displayflex">
    <el-select
      class="operator"
      v-model="showrow.operator"
      :key="rowidx + 11"
      placeholder="请选择"
      @change="
        (val) => {
          operatorChange(val, rowidx)
        }
      "
    >
      <el-option v-for="ope in showrow.operators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
    </el-select>
    <div class="filt-r">
      <div :key="filterkey" class="canMultiple">
        <div v-if="showrow.operator === 'tag_combination'" class="dis_flex">
          <tagexcustomset :tag="showrow" />
        </div>
        <template v-else>
          <ul class="dis_flex">
            <li v-for="(v, i) in showrow.tags" :key="v + i">
              {{ v.value }}
              <span @click="removeValues(rowidx, i)">删除</span>
            </li>
          </ul>
          <el-autocomplete
            ref="autocpmpleteref"
            v-model="showrow.multipVal"
            :fetch-suggestions="
              (que, cb) => {
                debounce(que, cb, showrow)
              }
            "
            placeholder="输入后按Enter键"
            :maxlength="30"
            @select="multSelect(rowidx)"
            :select-when-unmatched="true"
          />
        </template>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import tagexcustomset from './sets/tagexcustomset.vue'
import { getFilterOption } from '@/api/common'

const props = defineProps<{
  row?: any
  rowidx?: any
  eventids?: any
}>()
const emit = defineEmits(['changeitem'])
let row = props.row

const filterkey = ref(0)
const showrow = ref()
const visible = ref(false)
const valueOptions = ref([])
const medallist = ref([])
const debounce = _.debounce(
  (que, cb, showrow) => {
    tagSearch(que, cb, showrow)
  },
  500,
  {
    trailing: true,
  },
)
const operatorChange = (val, idx) => {
  let ope = showrow.value.operators.filter((x) => {
    return x.code == val
  })
  showrow.value.quantity = ope[0].quantity
  showrow.value.tags = []
  emit('changeitem', idx, showrow.value)
}

const tagSearch = async (que, cb, r) => {
  if (!medallist.value || medallist.value.length == 0) {
    // 公用属性要传所有已选事件id
    let eventIDs = r.eventID ? [r.eventID] : props.eventids
    let param = {
      dataType: r.dataType,
      eventIDs: eventIDs,
      code: r.code,
      fuzzy: que,
      category: r.category,
    }
    let res = await getOption(param)
    medallist.value = res.map((x) => {
      return {
        value: x,
        label: x,
      }
    })
  }
  if (medallist.value.length == 0) {
    cb([])
    valueOptions.value = []
    return
  }
  const showValues = showrow.value.tags.map((x) => x.value)
  let arr = medallist.value.filter((x) => !showValues.includes(x.value))
  if (que) {
    arr = arr.filter((x) => x.value.includes(que))
  }
  const results = _.uniq(arr).map((x) => x)
  valueOptions.value = [...results]
  cb(results)
}
const getOption = async (param) => {
  try {
    const option = await getFilterOption(param)
    return option.data || option
  } catch (e) {
    valueOptions.value++
  }
}

const removeValues = (rowidx, idx) => {
  showrow.value.tags.splice(idx, 1)
  emit('changeitem', rowidx, showrow.value)
}

const autocpmpleteref = ref()
const multSelect = (idx) => {
  let filter = showrow.value
  if (filter.multipVal) {
    if (filter.tags.some((x) => x.value == filter.multipVal)) return
    let selectedItem = medallist.value.find((x) => x.value == filter.multipVal)
    let medallistitem = {
      mode: 'current',
      group: (selectedItem && selectedItem.group) || filter.multipVal,
      value: (selectedItem && selectedItem.value) || filter.multipVal,
    }
    medallistitem['visible'] = false
    medallistitem['preset'] = 'current'
    filter.tags.push(medallistitem)
  }
  delete filter.multipVal
  emit('changeitem', idx, filter)
  autocpmpleteref.value.blur()
}

onMounted(() => {
  showrow.value = row
  if (row.tags) {
    const tags = row.tags.map((x) => {
      x['visible'] = false
      return x
    })
    showrow.value['tags'] = tags
  } else {
    showrow.value['tags'] = []
  }
})
</script>
