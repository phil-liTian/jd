<template>
  <div class="set-temp" :key="groupkey">
    <div class="spegroup">
      <el-radio-group v-model="setItem.preset" @change="spechange">
        <el-radio v-for="(rad, radidx) in timepreset[3].modes[0].presets" :key="radidx" :value="rad.code">
          <span
            >{{ rad.name }}
            <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="click">
              {{ rad.remark }}
              <template #reference>
                <i class="wenhao iconfont iconwenhao4 wehhaoicon"></i>
              </template>
            </el-popover>
          </span>
          <div v-if="setItem.preset === 'string_range' && rad.code === setItem.preset" class="timearea">
            <ul>
              <li v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
                <label>区间{{ areaidx + 1 }}:</label>
                <div class="area-alias">
                  <ul class="dis_flex">
                    <li class="range_name" v-for="(v, i) in rang.values" :key="v + i">
                      {{ v }}
                      <span @click="removeValue(areaidx, i)">删除</span>
                    </li>
                  </ul>
                  <el-autocomplete
                    v-model="keywords[areaidx]"
                    :fetch-suggestions="autocompleteSearch"
                    placeholder="输入后按Enter键"
                    :maxlength="30"
                    @select="(item) => multSelect(item, areaidx)"
                    :select-when-unmatched="true"
                    :teleported="false"
                  ></el-autocomplete>
                  <i v-if="areaidx >= 1" class="el-icon-close" @click="delarea(areaidx)"></i>
                </div>
                <div class="show_alias">
                  显示为1
                  <el-input :maxlength="30" v-model="rang.alias" @input="aliaschange" placeholder="请输入"></el-input>
                </div>
              </li>
            </ul>
            <el-button link @click="addarea"><i class="plusicon">+</i>增加区间</el-button>
            <div class="otheralieas">
              <span> 其它区间：上述自定义区间以外的数据，统一归为“{{ setItem.otherAlias }}”区间 </span>
              <div class="othername">
                <span>显示为</span> <el-input size="small" class="alias" @input="aliaschange" v-model="setItem.otherAlias" placeholder="其它"></el-input>
              </div>
            </div>
          </div>
        </el-radio>
      </el-radio-group>
    </div>
  </div>
  <div class="dialog-footer" style="text-align: right; margin: 0">
    <el-button size="small" @click="cancel">取消</el-button>
    <el-button type="primary" size="small" @click="save">确定</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import { getFilterOption } from '@/api/common'

const props = defineProps<{
  item?: any
  timepreset?: any
  eventIds?: any
  enumsdata?: any
}>()
const emit = defineEmits(['cancelset', 'saveset'])

const groupkey = ref(0)
const setItem = ref()
const keywords = ref([])
setItem.value = props.item

const aliaschange = () => {
  // this.$forceUpdate()
}
const removeValue = (areaidx, i) => {
  let ranges = setItem.value.ranges
  ranges[areaidx].values.splice(i, 1)
  let enumsvalues = setItem.value.enumsvalues
  enumsvalues[areaidx].values.splice(i, 1)
  setItem.value['ranges'] = ranges
  setItem.value['enumsvalues'] = enumsvalues
  groupkey.value++
}
const multSelect = (item, areaidx) => {
  let value = keywords.value[areaidx]
  if (!value || value.trim().length == 0) return
  value = value.trim()
  let ranges = setItem.value.ranges
  if (ranges.flatMap((x) => x.values).includes(value)) return
  ranges[areaidx].values.push(value)
  keywords.value[areaidx] = ''
  setItem.value['ranges'] = ranges

  let enumsvalues = setItem.value.enumsvalues || []
  if (!enumsvalues[areaidx] || !enumsvalues[areaidx].values) {
    enumsvalues[areaidx] = { values: [] }
  }
  if (item.code) {
    enumsvalues[areaidx].values.push(item.code)
  } else {
    enumsvalues[areaidx].values.push(value)
  }
  setItem.value['enumsvalues'] = enumsvalues
  groupkey.value++
}
const autocompleteSearch = async (que, cb) => {
  // 公用属性要传所有已选事件id
  let eventIDs = setItem.value.eventID ? [setItem.value.eventID] : props.eventIds
  let param = {
    dataType: 'String',
    eventIDs: eventIDs,
    code: setItem.value.code,
    fuzzy: que,
    category: setItem.value.category,
  }
  // 如果当前属性是枚举 则从枚举列表查到枚举数据显示
  let res = await getOption(param)
  if (props.enumsdata) {
    let results = res
    let values = setItem.value.ranges.flatMap((x) => x.values)
    let rest = que ? results.filter((x) => x.value.includes(que) && !values.includes(x.value)) : results.filter((x) => !values.includes(x.value))
    cb(rest)
  } else {
    let results = res.filter((x) => x && x.toString().trim().length > 0).map((x) => ({ value: x.value || x }))
    let values = setItem.value.ranges.flatMap((x) => x.values)
    let rest = que ? results.filter((x) => x.value.includes(que) && !values.includes(x.value)) : results.filter((x) => !values.includes(x.value))
    cb(rest)
  }
}
const getOption = async (param) => {
  try {
    const option = await getFilterOption(param)
    return option.data || option
  } catch (e) {}
}
const addarea = () => {
  let ranges = setItem.value.ranges
  ranges.push({
    alias: '',
    values: [],
  })
  setItem.value['ranges'] = ranges
  groupkey.value++
}
const spechange = (preset) => {
  let ranges = []
  if (preset == 'string_range') {
    ranges.push({
      alias: '',
      values: [],
    })
    setItem.value['otherAlias'] = '其它'
  }
  setItem.value['ranges'] = ranges
  setItem.value['enumsvalues'] = []
  groupkey.value++
}

const delarea = (areaidx) => {
  let ranges = setItem.value.ranges
  ranges.splice(areaidx, 1)
  let enumsvalues = setItem.value.enumsvalues
  enumsvalues.splice(areaidx, 1)
  setItem.value['ranges'] = ranges
  setItem.value['enumsvalues'] = enumsvalues
  groupkey.value++
}

const cancel = () => {
  setItem.value.visible = false
  emit('cancelset')
}
const save = () => {
  let ranges = setItem.value.ranges
  if (setItem.value.preset === 'raw_value') {
    ranges = []
  } else {
    let hasError = ranges.some((x) => x.values.length == 0)
    if (hasError) {
      ElMessageBox.confirm('请输入有效的区间值', '提示', {
        confirmButtonText: '确定',
        showCancelButton: false,
        type: 'warning',
      })
      return
    }
    hasError = ranges.some((x) => !x.alias || x.alias.trim().length == 0)
    if (hasError) {
      ElMessageBox.confirm('请输入有效的区间名称', '提示', {
        confirmButtonText: '确定',
        showCancelButton: false,
        type: 'warning',
      })
      return
    }
    if (!setItem.value.otherAlias || setItem.value.otherAlias.trim().length == 0) {
      ElMessageBox.confirm('请输入有效的其它区间名称', '提示', {
        confirmButtonText: '确定',
        showCancelButton: false,
        type: 'warning',
      })
      return
    }
  }
  setItem.value.visible = false
  emit('saveset')
}
</script>

<style lang="scss" scoped>
.timearea {
  ul {
    > li {
      display: flex;
      flex-wrap: wrap;
      .area-alias {
        flex-shrink: 0;
        width: calc(100% - 65px);
        display: flex;
        margin-bottom: 2px;
        .el-autocomplete {
          width: 200px;
        }
        i {
          line-height: 28px;
          margin-top: 4px;
        }
        ul {
          flex-shrink: 0;
          max-width: calc(100% - 120px);
          flex-wrap: wrap;
          li {
            margin-top: 4px;
          }
        }
      }
      .show_alias {
        margin-left: 60px;
        margin-bottom: -2px;
        width: 100%;
        .el-input {
          width: 170px;
        }
      }
      .range_name {
        align-items: center;
        justify-content: center;
        min-width: 90px;
        border-radius: 20px;
        background: #e9f3ff;
        border: 1px solid #cdd6e1;
        font-size: 14px;
        color: #666;
        position: relative;
        margin-right: 5px;
        padding: 0 8px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        cursor: pointer;
        text-align: center;
        line-height: 24px;
        span {
          display: none;
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          border-radius: 30px;
          background: #929daa;
          border: 1px solid #929daa;
          color: #fff;
        }
        &:hover {
          span {
            display: flex;
            align-items: center;
            justify-content: center;
          }
        }
      }
    }
  }
  .otheralieas {
    > span {
      color: #303133;
      margin-bottom: 5px;
    }
    .othername {
      padding-left: 70px;
      margin-bottom: 10px;
      > span {
        color: #303133;
      }
    }
    .el-input {
      width: 250px;
    }
  }
}
</style>
