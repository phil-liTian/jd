<template>
  <div class="filter">
    <div class="filterBox">
      <div class="qiebox" style="display: none" v-show="showFilter.length > 1">
        <div class="qieboxin">
          <span @click="andSwitch" v-text="andText == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div class="filtList" :style="{ 'margin-left': showFilter.length > 1 ? '' : '-24px' }" :key="showFilterkey">
        <div class="rowitem" v-show="showFilter.length > 0" v-for="(row, rowidx) in showFilter" :key="rowidx">
          <div class="colitem" :key="row.rowkey">
            <el-popover placement="right-end" :width="530" trigger="click">
              <div class="groupDilog group-popper">
                <div class="search">
                  <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
                </div>
                <div class="fields">
                  <div class="groupitem">
                    <div class="group">
                      <ul>
                        <li v-for="(groupitem, index) in showData" :key="index" @click="checkgroup(groupitem, rowidx)">
                          {{ groupitem.name }}
                        </li>
                      </ul>
                    </div>
                  </div>
                </div>
              </div>
              <template #reference>
                <el-button class="groupshowname">
                  {{ row.showname }}<el-icon class="el-icon--right"><CaretBottom /></el-icon>
                </el-button>
              </template>
            </el-popover>
          </div>
          <extFilter
            :key="filterkey"
            :row="row"
            :rowidx="rowidx"
            :eventids="initeventid()"
            @changeitem="changeitem"
          ></extFilter>

          <span class="filt-unit" v-if="row.unit">{{ row.unit }}</span>
          <el-icon size="24" @click="delFilterColum(rowidx)"><Close /></el-icon>
        </div>
      </div>
    </div>
    <el-button class="addbtn" type="text" @click="addFilterRow"> <i class="plusicon">+</i>添加条件 </el-button>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import _ from 'lodash'
import comJs from './com'
import { extFilter, commlogicjs } from '@mcmidend/bi-common-v3'

const store = useStore()
let operatordata = store.state.operator
const props = defineProps<{
  paramgroup: Array<{}>
  entities: Array<{}>
}>()

const groupData = props.entities
const showData = [...groupData]
let andText = ref('and')
let filterkey = ref(0)
let showFilterkey = ref(0)
let showFilter: any = ref([])
let searchWords = ref('')

const andSwitch = () => {
  if (andText.value == 'and') {
    andText.value = 'or'
  } else {
    andText.value = 'and'
  }
}
const filtKeyup = () => {
  showData.splice(0)
  if (searchWords.value) {
    let val = searchWords.value.toLowerCase()
    showData.push(...groupData.filter((x: any) => x.name.toLowerCase().includes(val)))
  } else {
    showData.push(...groupData)
  }
}
const checkgroup = (item: any, rowidx: number) => {
  let curitem = showFilter.value[rowidx]
  curitem.code = item.code
  curitem.showname = item.name
  curitem.dataType = item.dataType

  const findope = operatordata.filter((x) => {
    return x.dataTypes.includes(item.dataType)
  })[0]
  const ope = findope.modes
  let operator = _.cloneDeep(ope[0].operators)
  if (curitem.dataType == 'Date') {
    curitem.dataOperators = ope
    curitem.operators = operator
  } else {
    curitem.operators = operator
  }
  curitem.modeCode = ope[0].modeCode
  curitem.operator = operator[0].code

  curitem.rowkey++
  filterkey.value++
  curitem.visible = false
}
const initeventid = () => {
  const ids = null
  return ids
}
const addFilterRow = () => {
  let first: any = _.cloneDeep(groupData[0])
  const findope = operatordata.filter((x) => {
    return x.dataTypes.includes(first.dataType)
  })[0]
  if (!findope) {
    ElMessageBox.confirm('没有当前字段类型', '提示', {
      confirmButtonText: '确定',
      type: 'warning',
    })
    return
  }
  const ope = findope.modes
  let operator = _.cloneDeep(ope[0].operators)
  if (first.dataType == 'Date') {
    first.dataOperators = ope
    first.operators = operator
  } else {
    first.operators = operator
  }
  first.modeCode = ope[0].modeCode
  first.operator = operator[0].code
  first.canAutoComplete = operator[0].canAutoComplete
  first.canMultiple = operator[0].canMultiple
  first.quantity = operator[0].quantity
  first.values = []
  first.tags = []
  first.showname = first.name
  first.visible = false
  first.rowkey = 0

  showFilter.value.push(first)
}

const delFilterColum = (rowidx: number) => {
  showFilter.value.splice(rowidx, 1)
}
const exportparam = () => {
  const conditions = showFilter.value.map((x: any) => {
    return {
      code: x.code,
      operator: x.operator,
      dataType: x.dataType,
      values: x.values,
    }
  })
  const param = {
    operator: andText.value,
    conditions,
  }
  return param
}
defineExpose({ exportparam })
</script>

<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
