<template>
  <!-- 下拉框筛选  -->
  <div class="ft-box" :class="formData.location === 'Dashboard' ? 'start' : ''">
    <span style="margin-right: 10px; flex-shrink: 0; line-height: 32px" v-if="formData.filterConfig.showName">{{ formData.filterConfig.fieldName }}</span>
    <template v-if="formData.filterConfig.dispalyType === '0'">
      <el-select-v2
        v-if="formData.filterConfig.filterOption === '0'"
        v-model="searchData.selectValue"
        :style="`width:${formData.filterConfig.filterWidth}px`"
        style="min-width: 150px"
        remote
        :remote-method="selectRemoto"
        @visible-change="visibleChange"
        :options="filterSelectList"
        filterable
        allow-create
        :placeholder="formData.filterConfig.defaultCont"
        :multiple="formData.filterConfig.selectType === '1'"
        clearable
        size="default"
        @blur="selectChangeDebounce"
      />
      <el-select-v2
        v-if="formData.filterConfig.filterOption === '1'"
        v-model="searchData.selectValue"
        :style="`width:${formData.filterConfig.filterWidth}px`"
        style="min-width: 150px"
        :options="filterSelectList"
        filterable
        :placeholder="formData.filterConfig.defaultCont"
        :multiple="formData.filterConfig.selectType === '1'"
        clearable
        size="default"
        @blur="selectChangeDebounce"
      />
    </template>
    <template v-if="formData.filterConfig.dispalyType === '1'">
      <template v-if="formData.filterConfig.selectType === '0'">
        <el-radio-group v-model="searchData.filterCode" class="ml-4" @change="radioChangeDebounce">
          <el-radio value="_Radio_Is_All_">全部</el-radio>
          <el-radio :value="item.value" v-for="item in filterSelectList">{{ item.label }}</el-radio>
        </el-radio-group>
      </template>
      <template v-if="formData.filterConfig.selectType === '1'">
        <el-checkbox-group v-model="searchData.filterCodes" @change="checkboxChangeDebounce">
          <div style="display: flex; flex-wrap: wrap">
            <el-checkbox-group style="width: fit-content" v-model="cbAllModel">
              <el-checkbox value="_CheckBox_Is_All_" :indeterminate="isIndeterminate" @change="handleCheckAllChange" style="margin-right: 10px"
                >全部</el-checkbox
              >
            </el-checkbox-group>
            <el-checkbox :label="item.label" :value="item.value" v-for="item in filterSelectList" />
          </div>
        </el-checkbox-group>
      </template>
    </template>
    <template v-if="formData.filterConfig.dispalyType === '2'">
      <template v-if="formData.filterConfig.selectType === '0'">
        <el-radio-group v-model="searchData.filterCode" fill="#ff8500" @change="radioChangeDebounce">
          <el-radio-button value="_Radio_Is_All_">全部</el-radio-button>
          <el-radio-button :value="item.value" v-for="item in filterSelectList">{{ item.label }}</el-radio-button>
        </el-radio-group>
      </template>
      <template v-if="formData.filterConfig.selectType === '1'">
        <el-checkbox-group v-model="searchData.filterCodes" fill="#ff8500" @change="checkboxChangeDebounce">
          <div style="display: flex; flex-wrap: wrap">
            <el-checkbox-group style="width: fit-content" v-model="cbAllModel">
              <el-checkbox-button value="_CheckBox_Is_All_" :indeterminate="isIndeterminate" @change="handleCheckAllChange">全部</el-checkbox-button>
            </el-checkbox-group>
            <el-checkbox-button :label="item.label" :value="item.value" v-for="item in filterSelectList" />
          </div>
        </el-checkbox-group>
      </template>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import _ from 'lodash'
import { getFilterOption } from '@/api/common'

const formData = reactive({
  filterType: 'select',
  filterConfig: {
    fieldName: '', //字段名称
    filterOption: '0', //筛选项 0字段联想 1关键字
    filterName: '',
    category: '',
    dataType: '',
    eventIDs: '',
    code: '',
    filterCode1: '',
    filterCode2: '',
    keywords: [], //关键字集合
    selectType: '0', //选择类型 0单选 1多选
    dispalyType: '0', //显示样式 0下拉框 1单选按钮 2按钮栏
    defaultCont: '', //默认文案
    showAll: false, //显示全部选项
    showName: false, //显示名称
    filterWidth: '',
  },
  reportRelate: [], //关联报表及字段
  location: '',
})
const cbAllModel = ref([])

const fuzzy = ref('')
const fixedData = ref('')
const emit = defineEmits(['changeitem'])
const isIndeterminate = ref(false)

const searchData = reactive({
  selectValue: '',
  filterCode: '',
  filterCodes: [],
})

const filterSelectList = ref([])

const props = defineProps<{
  propFilterInfo?: any
}>()

const visibleChange = (val) => {}
watch(props.propFilterInfo, (val) => {
  formData.filterConfig = val.definition.settings.elementSet.content.filterConfig
  formData.reportRelate = val.definition.settings.elementSet.content.reportRelate
  if (val.searchData && val.searchData.length == 0) {
    searchData.filterCode = ''
    searchData.selectValue = ''
    searchData.filterCodes = []
    cbAllModel.value = []
    isIndeterminate.value = false
  }
})
const selectRemoto = (val) => {
  fuzzy.value = val
  getFilterOptionData()
}

const handleCheckAllChange = (val: boolean) => {
  searchData.filterCodes = val ? filterSelectList.value.map((m) => m.value) : []
  isIndeterminate.value = false
  const values = []
  initSearchData(values)
}

const checkboxChangeDebounce = _.debounce(
  (val) => {
    checkboxChange(val)
  },
  1500,
  {
    trailing: true,
  },
)
const checkboxChange = (val) => {
  const values = val ? val : []
  val.length === filterSelectList.value.length ? cbAllModel.value.push('_CheckBox_Is_All_') : (cbAllModel.value = [])
  isIndeterminate.value = val.length > 0 && val.length < filterSelectList.value.length
  initSearchData(values)
}
const selectChangeDebounce = _.debounce(
  () => {
    const val = searchData.selectValue
    selectChange(val)
  },
  1000,
  {
    trailing: true,
  },
)
const selectChange = (val) => {
  const values = val ? (formData.filterConfig.selectType === '1' ? val : [val]) : []
  initSearchData(values)
}

const radioChangeDebounce = _.debounce(
  (val) => {
    radioChange(val)
  },
  1000,
  {
    trailing: true,
  },
)
const radioChange = (val) => {
  const values = val ? (val === '_Radio_Is_All_' ? [] : [val]) : []
  initSearchData(values)
}

const initSearchData = (val) => {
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
      ele.prefilter.conditions[0].values = val
    })
  })
  emit('changeitem', data)
}

const getOption = async (param) => {
  try {
    const option = await getFilterOption(param)
    return option.data || option
  } catch (e) {}
}
const getFilterOptionData = async () => {
  let eventIDs = formData.filterConfig.eventIDs ? [formData.filterConfig.eventIDs] : ''
  let param = {
    dataType: formData.filterConfig.dataType,
    eventIDs: eventIDs,
    code: formData.filterConfig.code,
    fuzzy: fuzzy.value,
    category: formData.filterConfig.category,
  }
  // 如果当前属性是枚举 则从枚举列表查到枚举数据显示
  let res = await getOption(param)
  filterSelectList.value = res.map((m) => ({ label: m.value, value: m.code }))
}
onMounted(() => {
  Object.assign(formData, props.propFilterInfo?.definition?.settings?.elementSet?.content)
  if (formData.filterType === 'select') {
    if (formData.filterConfig.filterOption === '1') {
      filterSelectList.value = JSON.parse(JSON.stringify(formData.filterConfig.keywords.map((m) => ({ label: m, value: m }))))
      return
    }
    getFilterOptionData()
  }
})
</script>

<style lang="scss" scoped>
.ft-box {
  height: 100%;
  overflow: auto;
  display: flex;
  @include theme_color2($highcolor-cheng);
  &.start {
    align-items: start;
  }
}
::v-deep(.el-checkbox-button__inner) {
  border-radius: 0 !important;
  border-left-color: #dcdfe6;
  margin: 2px 5px 2px 0;
}
::v-deep(.el-radio-button__inner) {
  border-radius: 0 !important;
  border-left: 1px solid #dcdfe6;
  margin: 2px 5px 2px 0;
}
::v-deep(.el-radio.el-radio--large) {
  height: 30px;
}
::v-deep(.el-radio) {
  margin-right: 10px !important;
}
::v-deep(.el-checkbox) {
  margin-right: 10px !important;
}
</style>
