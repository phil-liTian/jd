<template>
  <div class="filter-string displayflex" v-if="showrow">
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

    <div class="filt-r" :key="filtkey">
      <div v-if="boolGather.includes(showrow.operator)"></div>
      <!-- 模糊搜索 -->
      <div v-else-if="showrow.canAutoComplete" :key="filterkey" class="canMultiple">
        <!-- 批量 -->
        <template v-if="showrow.canMultiple">
          <ul class="dis_flex" v-if="showrow.dataType == 'Tag'">
            <li v-for="(tg, i) in showrow.tags" :key="tg.value + i">
              {{ tg.group == tg.value ? tg.group : tg.group && tg.value ? `${tg.group}:${tg.value}` : tg.group }}
              <span>
                <!-- <tagset :tag="tg"></tagset> -->
                <i @click="removeTags(rowidx, i)">删除</i>
              </span>
            </li>
          </ul>
          <ul class="dis_flex" v-else>
            <li v-for="(v, i) in showrow.values" :key="v + i">
              {{ v }}
              <span @click="removeValues(rowidx, i)">删除</span>
            </li>
          </ul>

          <el-popover
            v-if="showrow.dataType == 'Tag'"
            popper-class="batchpop"
            title="添加标签"
            placement="bottom"
            width="600"
            trigger="click"
            v-model:visible="showrow.tagpopvisible"
          >
            <div class="batchpopbox">
              <addtaglayer ref="addtaglayerref" :key="tagLabelKey" :labelOptions="labelOptions" :proptag="showrow" />
              <div class="popover-btns">
                <el-button size="mini" round @click="showrow.tagpopvisible = false">取消</el-button>
                <el-button size="mini" round @click="savetag(rowidx)" type="primary">确定</el-button>
              </div>
            </div>
            <template #reference>
              <el-button class="button-space-between" style="width: 250px; color: #c0c4cc !important">
                <span>请选择标签</span><el-icon><ArrowDown /></el-icon>
              </el-button>
            </template>
          </el-popover>
          <!-- <el-cascader
            v-if="showrow.dataType == 'Tag'"
            popper-class="filter-string-cascader"
            element-loading-spinner="el-icon-loading"
            placeholder="请选择标签"
            ref="cascaderref"
            filterable
            :key="cascaderKey"
            :props="cascaderProps"
            :options="labelOptions"
            v-loading="cascaderLoading"
            v-model="cascader"
            :filter-method="filtermethod"
            @change="tagSelect"
          >
            <template #default="{ node, data }">
              <span v-if="istooltip(data.label)" :title="data.label">{{ data.label }}</span>
              <span v-else>{{ data.label }}</span>
            </template>
          </el-cascader> -->
          <el-autocomplete
            v-else
            ref="autocpmpleteref"
            v-model="showrow.multipVal"
            :fetch-suggestions="
              (que, cb) => {
                debounce(que, cb, showrow)
              }
            "
            placeholder="输入后按Enter键"
            :maxlength="30"
            @select="(item) => multSelect(item, rowidx)"
            :select-when-unmatched="true"
          ></el-autocomplete>
          <el-popover popper-class="batchpop" placement="bottom" width="500" trigger="click" v-model:visible="batchpopvisible">
            <div class="batchpopbox">
              <h3>批量输入</h3>
              <span>每行一个值，不超过200行（更多数据可通过Excel导入打标签）</span>
              <el-input v-model="batchinputval" @input="barchinput" :autosize="{ minRows: 3, maxRows: 10 }" placeholder="请输入" type="textarea"></el-input>
              <span v-if="isLimit" class="errtips">输入行数已超过200行限制</span>
              <div class="popover-btns">
                <el-button round @click="cancel">取消</el-button>
                <el-button round @click="save(rowidx)" type="primary">确定</el-button>
              </div>
            </div>
            <template #reference>
              <i class="batchicon el-icon-edit"><span>点击批量输入</span></i>
            </template>
          </el-popover>
        </template>
        <template v-else>
          <el-autocomplete
            v-model="showrow.values[0]"
            :fetch-suggestions="
              (que, cb) => {
                debounce(que, cb, showrow)
              }
            "
            placeholder="请输入内容"
            @select="(item) => autocompleteSelect(item, rowidx)"
            @blur="blurinput(showrow.values[0], rowidx)"
          ></el-autocomplete>
        </template>
      </div>
      <div v-else-if="showrow.operator === 'tag_combination'" class="dis_flex">
        <tagcustomset :tag="showrow" @changetag="(item) => changetag(item, rowidx)" />
      </div>
      <div v-else class="dis_flex">
        <el-input v-model="showrow.values[0]" placeholder="请输入内容"></el-input>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import { getFilterOption, getLabelOptionsForFilter } from '@/api/common'
// import tagset from './sets/tagset.vue'
import tagcustomset from './sets/tagcustomset.vue'
import addtaglayer from './sets/addtaglayer.vue'

const props = defineProps<{
  row?: any
  rowidx?: any
  eventids?: any
  enumsdata?: any
}>()
const emit = defineEmits(['changeitem'])
let row = props.row

const boolGather = ['is_not_null', 'is_null', 'is_true', 'is_false']
const filterkey = ref(0)
const showrow = ref()
const labelOptions = ref([])
const selectedcodes = ref([])
const cascader = ref([])
const allLabels = ref()
const cascaderKey = ref(1)
const cascaderLoading = ref(false)
const batchpopvisible = ref(false)
const isLimit = ref(false)
const batchinputval = ref('')
const cascaderProps = {
  value: 'newvalue',
  label: 'label',
  children: 'children',
}
const debounce = _.debounce(
  (que, cb, showrow) => {
    tagSearch(que, cb, showrow)
  },
  500,
  {
    trailing: true,
  },
)

const tagLabelKey = ref(1)

const filtkey = ref(0)
const operatorChange = (val, idx) => {
  showrow.value.operator = val
  let ope = showrow.value.operators.filter((x) => {
    return x.code == val
  })
  showrow.value.canAutoComplete = ope[0].canAutoComplete
  showrow.value.canMultiple = ope[0].canMultiple
  showrow.value.quantity = ope[0].quantity
  showrow.value.values = []
  showrow.value.enumsvalues = []
  showrow.value.tags = []
  showrow.value.tagCombinations = []
  selectedcodes.value.forEach((fullName) => {
    allLabels.value[fullName].disabled = false
  })
  selectedcodes.value = []
  filtkey.value++
  emit('changeitem', idx, showrow.value)
}

const autocompleteSelect = (item, idx) => {
  if (item.code) {
    showrow.value.enumsvalues[0] = item.code
  } else {
    showrow.value.enumsvalues[0] = item.value
  }
}
const blurinput = (item, idx) => {
  const findenum = props.enumsdata && props.enumsdata.find((x) => x.nameCN == item)
  if (findenum) {
    showrow.value.enumsvalues[0] = findenum.code
  } else {
    showrow.value.enumsvalues[0] = item
  }
}

const processItem = (item) => {
  const splitGroup = item.group && item.group != item.value && item.group.split(':')
  item.newvalue = splitGroup ? (item.value ? `${splitGroup[0]}:${item.value}` : splitGroup[0]) : item.value
  if (item.children) {
    item.children.forEach((child) => processItem(child))
  }
}
const getLabelOptions = async () => {
  cascaderLoading.value = true
  let param = { actor: showrow.value.category }
  let res = await getLabelOptionsForFilter(param)
  res.data.forEach((item) => processItem(item))
  labelOptions.value = res.data
  flatTag()
  showrow.value.tags = showrow.value.tags || []
  for (var tag of showrow.value.tags) {
    let fullName = getTagFullName(tag)
    if (allLabels.value[fullName]) {
      allLabels.value[fullName].disabled = true
      selectedcodes.value.push(fullName)
    }
  }
  cascaderLoading.value = false
  tagLabelKey.value++
}

const getTagFullName = (tag) => {
  if (tag.group == 'CRM' || tag.group == '企微') {
    return `${tag.group}:${tag.value}`
  } else {
    return tag.group == tag.value ? tag.value : `${tag.group}:${tag.value}`
  }
}

const flatTag = () => {
  let allLabel = {}
  let loop = (option, parentValue) => {
    if (option.children && option.children.length > 0) {
      let v = parentValue != null ? `${parentValue}:${option.newvalue}` : option.newvalue
      option.children.forEach((x) => loop(x, v))
    } else {
      let fullName = getTagFullName(option)
      allLabel[fullName] = option
      if (option.group != 'CRM' && option.group != '企微') {
        allLabel[`${parentValue}:${option.newvalue}`] = fullName
      }
    }
  }

  for (var option of labelOptions.value) {
    loop(option, null)
  }
  allLabels.value = allLabel
}

const filtermethod = (node, keyword) => {
  let str = node.data.group + ':' + node.data.value
  return str.includes(keyword)
}

const tagSearch = async (que, cb, r) => {
  // 公用属性要传所有已选事件id
  let eventIDs = r.eventID ? [r.eventID] : props.eventids
  let param = {
    dataType: r.dataType,
    eventIDs: eventIDs,
    code: r.code,
    fuzzy: que,
    category: r.category,
  }
  // 如果当前属性是枚举 则从枚举列表查到枚举数据显示
  let res = await getOption(param)
  if (props.enumsdata) {
    let results = res
    let rest = que
      ? ['in', 'not_in'].includes(r.operator)
        ? results.filter((x) => x.value.includes(que) && !r.values.includes(x.value))
        : results.filter((x) => x.value.includes(que))
      : results.filter((x) => !r.values.includes(x.value))
    cb(rest)
  } else {
    let results = res.filter((x) => x && x.toString().trim().length > 0).map((x) => ({ value: x.value || x }))
    let rest = que
      ? ['in', 'not_in'].includes(r.operator)
        ? results.filter((x) => x.value.includes(que) && !r.values.includes(x.value))
        : results.filter((x) => x.value.includes(que))
      : results.filter((x) => !r.values.includes(x.value))
    cb(rest)
  }
}
const getOption = async (param) => {
  try {
    const option = await getFilterOption(param)
    return option.data || option
  } catch (e) {
    filterkey.value++
  }
}
const removeTags = (rowidx, idx) => {
  let tag = showrow.value.tags[idx]
  let fullName = tag.group == tag.value ? tag.group : `${tag.group}:${tag.value}`
  let label = allLabels.value[fullName]
  if (label) {
    label.disabled = false
    selectedcodes.value = selectedcodes.value.filter((x) => x != fullName)
  }
  cascaderKey.value++

  showrow.value.tags.splice(idx, 1)
  showrow.value.enumsvalues.splice(idx, 1)
  emit('changeitem', rowidx, showrow.value)
}
const removeValues = (rowidx, idx) => {
  showrow.value.values.splice(idx, 1)
  showrow.value.enumsvalues.splice(idx, 1)
  batchinputval.value = String(showrow.value.values).replace(/,/g, '\n')
  emit('changeitem', rowidx, showrow.value)
}
const tagSelect = (idx) => {
  if (idx.length > 0) {
    let category = idx[0]
    let fullName
    if (category == 'third') {
      let tag = idx.pop()
      fullName = tag
    } else {
      fullName = idx.join(':')
      fullName = allLabels.value[fullName]
    }
    addTag(fullName, idx)
  }
}
const addTag = (fullName, idx) => {
  let filter = showrow.value
  if (filter.tags.some((x) => getTagFullName(x) == fullName)) return
  let item = allLabels.value[fullName]
  if (!item) return
  let taglist = {
    mode: 'current',
    group: item.group,
    value: item.value,
  }
  taglist.id = item.id
  taglist['visible'] = false
  taglist['preset'] = 'current'
  filter.tags.push(taglist)
  cascader.value = []
  item.disabled = true
  selectedcodes.value.push(fullName)
  emit('changeitem', idx, filter)
}
const autocpmpleteref = ref()
const multSelect = (item, idx) => {
  let filter = showrow.value
  if (filter.multipVal) {
    if (filter.values.some((x) => x == filter.multipVal)) return
    filter.values.push(filter.multipVal)
    if (!filter.enumsvalues) {
      filter.enumsvalues = []
    }
    if (item.code) {
      filter.enumsvalues.push(item.code)
    } else {
      filter.enumsvalues.push(filter.multipVal)
    }
  }
  delete filter.multipVal
  emit('changeitem', idx, filter)
  autocpmpleteref.value.blur()
}
const istooltip = (label) => {
  const w = getWordsWidth2(label)
  return w > 150
}
const getWordsWidth2 = (v) => {
  const w = String(v).replace(/[-._]/g, 'a')
  return w.replace(/[\u0391-\uFFE5]/g, 'aa').length * 6.6 + 10
}
const barchinput = (val) => {
  const valarrs = val.split('\n')
  if (valarrs.length > 200) {
    isLimit.value = true
  } else {
    isLimit.value = false
  }
  batchinputval.value = String(valarrs).replace(/,/g, '\n')
}
const cancel = () => {
  batchpopvisible.value = false
}
const save = (idx) => {
  let batchvals = batchinputval.value.split('\n')
  batchvals = batchvals.filter((x) => x !== '')
  if (batchvals.length > 200) {
    isLimit.value = true
    ElMessage({
      message: '不能超过200行',
      type: 'warning',
    })
    return
  }
  if (showrow.value.dataType == 'Tag') {
    batchvals.forEach((fullName) => {
      addTag(fullName, idx)
      addTag('CRM:' + fullName, idx)
    })
  } else {
    let filter = showrow.value
    filter.values = batchvals
    filter.enumsvalues = batchvals
    emit('changeitem', idx, filter)
  }
  batchpopvisible.value = false
}

const addtaglayerref: any = ref(null)
const savetag = (idx: any) => {
  const tags = addtaglayerref.value.exportTags()

  let filter = showrow.value
  tags.forEach((x) => {
    const findSame = filter.tags.find((c) => c.id == x.id && c.group == x.group && c.value == x.value)
    if (!findSame) {
      filter.tags.push(x)
    }
  })
  showrow.value.tagpopvisible = false
  tagLabelKey.value++

  emit('changeitem', idx, filter)
}

const changetag = (item: any, idx: any) => {
  showrow.value = item
  emit('changeitem', idx, showrow.value)
}

onMounted(() => {
  showrow.value = row
  if (!showrow.value.enumsvalues) {
    showrow.value.enumsvalues = []
  }
  if (row.tags) {
    const tags = row.tags.map((x) => {
      x['visible'] = false
      return x
    })
    showrow.value['tags'] = tags
    if (showrow.value.values) {
      batchinputval.value = String(showrow.value.values).replace(/,/g, '\n')
    }
  }
  if (showrow.value.dataType == 'Tag' && labelOptions.value.length == 0) {
    getLabelOptions()
  }
})
</script>
<style lang="scss">
.filter-string {
  .operator {
    flex-shrink: 0;
  }
  .filt-r {
    .el-loading-mask {
      .el-loading-spinner {
        margin-top: -16px;
        i.el-icon-loading {
          font-size: 20px;
          color: #999;
        }
      }
    }
    .el-cascader {
      width: 250px;
    }
    .canMultiple {
      .el-autocomplete {
        flex-shrink: 0;
      }
      .batchicon {
        margin-left: 10px;
        @include high_color1($highcolor-cheng);
        cursor: pointer;
        position: relative;
        span {
          display: none;
          position: absolute;
          top: 30px;
          line-height: 24px;
          padding: 2px 4px;
          border-radius: 4px;
          white-space: nowrap;
          background: #333;
          color: #fff;
          font-size: 12px;
        }
        &:hover {
          span {
            display: block;
          }
        }
      }
    }
  }
}
.filter-string-cascader {
  .el-cascader-menu {
    .el-cascader-menu__wrap {
      max-height: 400px;
      .el-cascader-menu__list {
        .el-cascader-node {
          padding: 0 20px 0 10px;

          .el-cascader-node__label {
            width: 150px;
            padding: 0;
          }
        }
      }
    }
  }
}
.batchpop {
  .batchpopbox {
    h3 {
      font-weight: normal;
      padding-bottom: 10px;
      margin-bottom: 10px;
      border-bottom: 1px solid #ccc;
    }
    > span {
      display: block;
      font-size: 12px;
      text-align: left;
      margin-bottom: 10px;
      color: #adb5bd;
    }
    .el-textarea {
      textarea {
        max-height: 200px;
      }
    }
    .errtips {
      display: block;
      color: red;
      margin-top: 5px;
    }
    .popover-btns {
      display: flex;
      margin-top: 10px;
      justify-content: flex-end;
    }
  }
}
</style>
