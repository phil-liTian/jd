<template>
  <div>
    <el-radio-group v-model="aiAddonType" @change="aiAddonTypeChange">
      <el-radio :label="0">无</el-radio>
      <el-radio :label="1">枚举字段</el-radio>
      <el-radio :label="2">联想字段</el-radio>
      <el-radio :label="3">关键字</el-radio>
    </el-radio-group>
    <div v-if="aiAddonType == 1">
      <el-select v-model="enumerationStatus" @change="enumerationStatusChange" filterable style="margin-bottom: 10px">
        <el-option key="1" label="全部枚举" value="all" />
        <el-option key="2" label="部分枚举" value="part" />
      </el-select>
      <div v-if="hasError" style="color: red">请至少选择一个枚举</div>
      <div v-if="enumerationStatus == 'part'">
        <el-table ref="multipleTableRef" :data="enumtable" border max-height="500">
          <el-table-column align="center">
            <template #header>
              <el-checkbox v-model="checkedAll" :indeterminate="isIndeterminate" @change="checkAll">全选</el-checkbox>
            </template>
            <template #default="scope">
              <el-checkbox
                v-model="scope.row.checked"
                @change="(ischecked:boolean) => checkedItem(ischecked, scope.row.id)" />
            </template>
          </el-table-column>
          <el-table-column property="code" label="枚举值" />
          <el-table-column property="name" label="枚举描述" show-overflow-tooltip />
        </el-table>
      </div>
    </div>
    <div v-if="aiAddonType == 3">
      <ul class="keyword_ul">
        <li class="wordellipsis" :key="item" v-for="(item, index) in keywords">
          <i>{{ item }}</i>
          <span @click="onRemovekeyword(index)" class="del">删除</span>
        </li>
      </ul>
      <div v-if="hasError" style="color: red">请至少添加一个关键字</div>
      <el-input
        v-model="keyword"
        maxlength="50"
        clearable
        style="width: 200px"
        @keyup.enter="onAddKeyword"
        placeholder="请输入关键字"
        autocomplete="off" />
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted, defineExpose } from 'vue'
import { ElMessage } from 'element-plus'
import { getFieldAiAddons, saveAiAddons, getFieldRelatedEnumvalues } from '@/api/aiaddon'
import { fa } from 'element-plus/es/locale'
const props = defineProps<{
  fieldId: number
  fieldType: string
}>()
const emit = defineEmits(['change-filtermame'])
let aiAddonType = ref(0)
let enumerationStatus = ref('all')
let enumtable = ref([] as any)
let checkedAll = ref(false)
let isIndeterminate = ref(false)
let hasError = ref(false)
let originData = ref([] as any)
const checkedItem = (ischecked: boolean, id: number) => {
  hasError.value = false
  let checkedCount = enumtable.value.filter((x: any) => x.checked).length
  let allCount = enumtable.value.length
  checkedAll.value = checkedCount == allCount
  isIndeterminate.value = checkedCount > 0 && checkedCount < allCount
}
const checkAll = (ischecked: boolean) => {
  hasError.value = false
  enumtable.value.forEach((x: any) => {
    x.checked = ischecked
  })
  isIndeterminate.value = false
}
let keywords = ref([] as any)
const keyword = ref('')
const onAddKeyword = () => {
  if (!keyword.value) return
  hasError.value = false
  if (keywords.value.includes(keyword.value)) {
    keyword.value = ''
    return
  }
  keywords.value.push(keyword.value)
  keyword.value = ''
}
const onRemovekeyword = (index: number) => {
  keywords.value.splice(index, 1)
}
const aiAddonTypeChange = async () => {
  keywords.value = []
  keyword.value = ''
  enumerationStatus.value = 'all'
  enumtable.value = []
  checkedAll.value = false
  isIndeterminate.value = false
  hasError.value = false
  if (originData.value[0].addonType == 1) {
    enumerationStatus.value = !originData.value[0].optionValue ? 'all' : 'part'
  }
  await loaddata()
}
const enumerationStatusChange = () => {
  hasError.value = false
}
const loaddata = async () => {
  //枚举值和关键字选项 恢复初始状态
  if (!props.fieldId) return
  if (aiAddonType.value == 1) {
    let enumvalueRes = (await getFieldRelatedEnumvalues(props.fieldId, props.fieldType)) as any
    enumvalueRes.forEach((x: any) => (x.checked = false))
    if (originData.value[0].optionValue) {
      //部分枚举值
      originData.value.forEach((x: any) => {
        let finded = enumvalueRes.find((y: any) => y.code == x.optionValue)
        if (finded) {
          finded.checked = true
        }
      })
    }
    enumtable.value.push(...enumvalueRes)
    let checkedCount = enumtable.value.filter((x: any) => x.checked).length
    let allCount = enumtable.value.length
    checkedAll.value = allCount > 0 && checkedCount == allCount
    isIndeterminate.value = checkedCount > 0 && checkedCount < allCount
  } else if (aiAddonType.value == 3) {
    if (originData.value[0].addonType == 3) {
      keywords.value.push(...originData.value.map((x: any) => x.optionValue))
    }
  }
}

const save = async (fieldId: number) => {
  if (aiAddonType.value == 0) {
    let data = [{ fieldId: fieldId, addonType: 0, fieldCategory: props.fieldType }]
    saveAiAddons(data)
  } else if (aiAddonType.value == 1) {
    if (enumerationStatus.value == 'all') {
      let data = [{ fieldId: fieldId, addonType: 1, fieldCategory: props.fieldType }]
      saveAiAddons(data)
    } else {
      let data = enumtable.value
        .filter((x: any) => x.checked)
        .map((x: any) => {
          return { fieldId: fieldId, addonType: 1, fieldCategory: props.fieldType, optionValue: x.code }
        })
      saveAiAddons(data)
    }
  } else if (aiAddonType.value == 2) {
    let data = [{ fieldId: fieldId, addonType: 2, fieldCategory: props.fieldType }]
    saveAiAddons(data)
  } else if (aiAddonType.value == 3) {
    let data = keywords.value.map((x: any) => {
      return { fieldId: fieldId, addonType: 3, fieldCategory: props.fieldType, optionValue: x }
    })
    saveAiAddons(data)
  }
}
const validate = () => {
  if (aiAddonType.value == 1 && enumerationStatus.value == 'part' && !enumtable.value.some((x: any) => x.checked)) {
    hasError.value = true
    return false
  }
  if (aiAddonType.value == 3 && keywords.value.length == 0) {
    hasError.value = true
    return false
  }
  return true
}
const init = async () => {
  originData.value.splice(0)
  let res = (await getFieldAiAddons(props.fieldId, props.fieldType)) as any
  originData.value.push(...res)
  aiAddonType.value = res[0].addonType
  if (aiAddonType.value == 1) {
    enumerationStatus.value = !res[0].optionValue ? 'all' : 'part'
  }
  await loaddata()
}
watch(
  () => props.fieldId,
  async (newValue, oldValue) => {
    if (newValue) {
      await init()
    }
  }
)
onMounted(async () => {
  originData.value.push({ addonType: 0, fieldCategory: props.fieldType })
  if (props.fieldId) {
    await init()
  }
})
defineExpose({
  save,
  validate,
})
</script>
<style scoped lang="scss">
.keyword_ul {
  display: flex;
  flex-wrap: wrap;
  li {
    position: relative;
    max-width: 140px;
    margin-right: 10px;
    background: #eee;
    border-radius: 9px;
    line-height: 25px;
    padding: 0px 3px;
    margin-bottom: 5px;
    display: flex;
    span {
      display: none;
      position: relative;
      border-radius: 9px;
      cursor: pointer;
    }
    i {
      text-overflow: ellipsis;
      max-width: 140px;
      overflow: hidden;
    }
    &:hover {
      .del {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;
        height: 100%;
        background: #aaaaaa;
        color: #f2f6fc;
        border-radius: 20px;
        position: absolute;
        left: 0;
        top: 0;
      }
    }
    .del {
      display: none;
    }
  }
}
</style>
