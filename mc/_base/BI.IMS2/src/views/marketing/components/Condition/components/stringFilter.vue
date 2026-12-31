<template>
  <el-form-item :prop="'conditions.' + props.index + '.operator'">
    <el-select class="auto-width" v-model="showrow.operator" placeholder="请选择" @change="handleChange">
      <el-option v-for="ope in props.operators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
    </el-select>
  </el-form-item>
  <el-form-item v-if="['in', 'notin'].includes(showrow.operator)" :prop="'conditions.' + props.index + '.values'" style="max-width: 100%">
    <div style="width: 100%">
      <ul class="tag-ul" v-if="showrow.values?.length">
        <li class="tag-li" v-for="(v, i) in showrow.values" :key="v + i">
          {{ v }}
          <span @click="removeValues(i)">删除</span>
        </li>
      </ul>
      <div v-if="useMuti">
        <el-form-item style="margin-bottom: 0px">
          <el-input
            v-model="multValues"
            type="textarea"
            :placeholder="`每行一个\n全部输入后按【Alt键】保存`"
            :rows="3"
            style="width: 320px; margin-right: 10px"
            @keyup="handleAltSave"
          ></el-input>
        </el-form-item>
        <el-button style="margin-top: 15px" v-if="isMatch(showrow)" type="primary" @click="toggleMuti">{{ useMuti ? '单个录入' : '批量录入' }}</el-button>
        <slot name="operate"></slot>
      </div>
      <div v-else>
        <el-form-item style="margin-bottom: 0px">
          <el-input
            v-if="isUseSelectShop(showrow)"
            type="text"
            @click.stop="handleClickSelectShop(true)"
            v-model="selectValue"
            placeholder="请选择"
            readonly
            :style="'width: auto;' + (isMatch(showrow) ? 'margin-right: 10px' : '')"
          />
          <el-autocomplete
            v-else
            ref="elAutocompleteRef"
            :style="'width: auto;' + (isMatch(showrow) ? 'margin-right: 10px' : '')"
            v-model="selectValue"
            :fetch-suggestions="
              (que, cb) => {
                debounce(que, cb)
              }
            "
            placeholder="输入后按Enter键"
            maxlength="30"
            @select="handleSelect"
            :select-when-unmatched="true"
          />
          <el-button v-if="isMatch(showrow)" type="primary" @click="toggleMuti">{{ useMuti ? '单个录入' : '批量录入' }}</el-button>
          <slot name="operate"></slot>
        </el-form-item>
      </div>
    </div>
  </el-form-item>
  <el-form-item v-else :prop="'conditions.' + props.index + '.values'">
    <template v-if="isUseSelectShop(showrow)">
      <div class="custom-input">
        <el-input type="text" @click.stop="handleClickSelectShop(false)" v-model="showrow.values[0]" placeholder="请选择" readonly style="width: 168px" />
        <el-button v-if="showrow.values[0]" class="custom-delete-button" @click.stop="handleClear" type="text" icon="CircleClose"></el-button>
      </div>
      <slot name="operate"></slot>
    </template>
    <template v-else>
      <el-autocomplete
        style="width: auto"
        v-model="showrow.values[0]"
        :fetch-suggestions="
          (que, cb) => {
            debounce(que, cb)
          }
        "
        placeholder="请输入"
        clearable
        @blur="handleBlur"
        @select="autocompleteSelect"
      />
      <slot name="operate"></slot>
    </template>
  </el-form-item>
  <!-- 选择商户组件 -->
  <select-shop v-if="isUseSelectShop(showrow)" ref="selectShopRef" status="1" @select-info="getShopInfo"></select-shop>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import SelectShop from '@/components/SelectShop/index.vue'
import _ from 'lodash'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  inBI: any
  operators: any
  modelValue: any
  index: number
  sendEvent?: string
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  inBI: false,
  operators: [],
  modelValue: {},
  index: 0,
  sendEvent: '',
  disabled: false,
})

const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

const selectValue = ref('')
const multValues = ref('')
const useMuti = ref(false)

const elAutocompleteRef = ref(null)
const selectShopRef = ref(null)

const showrow = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const removeValues = (idx: number) => {
  if (props.disabled) return
  showrow.value.values.splice(idx, 1)
}
const debounce = _.debounce(
  (que, cb) => {
    autocompleteSearch(que, cb)
  },
  500,
  {
    trailing: true,
  }
)
const autocompleteSearch = async (que: any, cb: any) => {
  const param = {
    inBI: props.inBI,
    keyword: que,
    prop: showrow.value.code,
    sendEvent: props.sendEvent,
  }
  let res: any = await postMEPropOptions(param)
  if (res.bizCode === 1 && res.data) {
    let results = res.data.opList ? res.data.opList.map((x: any) => ({ value: x, label: x })) : []
    let rest = results.filter((x: any) => !showrow.value.values.includes(x.value))
    cb(rest)
  }
}

// 是否需要校验输入内容(不等于、等于、在...之间、不在...之间)
const needValid = computed(() => ['notequals', 'equals', 'in', 'notin'].includes(showrow.value.operator))

const autocompleteSelect = (e: any) => {
  // 模糊查询【单选-单个】
  if (e.value === '') {
    selectValue.value = ''
    return
  }
  if (needValid.value) {
    validValues({
      data: {
        options: [e.value],
        multiple: false,
      },
      success: (res: any) => {
        showrow.value.values = [...res.result]
      },
      fail: (res: any) => {
        showrow.value.values = []
        ElMessage.error(res.errMsg)
      },
    })
  } else {
    showrow.value.values = [e.value]
  }
}

const handleBlur = () => {
  // 模糊查询失去焦点【单选-单个】
  const inputVal = showrow.value.values[0]?.replace(/(^\s*)|(\s*$)/g, '').replace(/(^\t*)|(\t*$)/g, '') || ''
  if (needValid.value) {
    if (inputVal !== '') {
      validValues({
        data: {
          options: [inputVal],
          multiple: false,
        },
        success: (res: any) => {
          showrow.value.values = [...res.result]
        },
        fail: (res: any) => {
          showrow.value.values = []
          ElMessage.error(res.errMsg)
        },
      })
    } else {
      showrow.value.values = []
    }
  } else {
    showrow.value.values = [inputVal]
  }
}

const handleSelect = (e: any) => {
  const inputVal = e.value?.replace(/(^\s*)|(\s*$)/g, '').replace(/(^\t*)|(\t*$)/g, '') || ''
  selectValue.value = ''
  elAutocompleteRef.value?.blur()
  if (inputVal === '' || showrow.value.values.includes(inputVal)) return
  // 模糊查询【多选-单个】
  if (needValid.value) {
    validValues({
      data: {
        options: [inputVal],
        multiple: false,
      },
      success: (res: any) => {
        showrow.value.values = [...new Set([...showrow.value.values, ...res.result])]
      },
      fail: (res: any) => {
        ElMessage.error(res.errMsg)
      },
    })
  } else {
    showrow.value.values = [...new Set([...showrow.value.values, inputVal])]
  }
}

// 切换操作类型，清空选中值
const handleChange = () => {
  showrow.value.values = []
}

const toggleMuti = () => {
  useMuti.value = !useMuti.value
}

const handleAltSave = async (event) => {
  // 批量录入【多选-多个】
  if (event.key === 'Alt') {
    const str = multValues.value
      .replace(/(^\s*)|(\s*$)/g, '')
      .replace(/(^\t*)|(\t*$)/g, '')
      .replace(/(\n){2,}/g, '\n')
    if (str === '') {
      multValues.value = ''
      return
    }
    let inputArr = str.split('\n')
    if (inputArr.length) {
      inputArr = inputArr.map((item: any) => item.replace(/(^\s*)|(\s*$)/g, '').replace(/(^\t*)|(\t*$)/g, '')).filter((item) => item !== '')
      if (!inputArr.length) return
      validValues({
        data: {
          options: inputArr,
          multiple: true,
        },
        success: (res: any) => {
          showrow.value.values = [...new Set([...showrow.value.values, ...res.result])]
        },
        fail: (res: any) => {
          ElMessage.error(res.errMsg)
        },
      })
    }
    multValues.value = ''
  }
}

// 校验数据
const validValues = async (opt: any) => {
  try {
    const res: any = await checkMEPropOptions({
      inBI: props.inBI,
      prop: showrow.value.code,
      options: opt.data.options,
      sendEvent: props.sendEvent,
    })
    if (res.bizCode === 1) {
      if (res.data?.hasOptions) {
        if (res.data.opList?.length) {
          const validValues = opt.data.options.filter((item) => res.data.opList?.includes(item))
          const errValues = opt.data.options.filter((item) => !res.data.opList?.includes(item))

          if (errValues.length) {
            const errMsg = `${errValues.join('，')} 不存在！`
            if (opt.data.multiple) {
              ElMessageBox.confirm(errMsg, '批量录入', {
                confirmButtonText: '确定',
                showCancelButton: false,
                showClose: false,
                roundButton: true,
                type: 'error',
              })
            } else {
              opt.fail({ errMsg: errMsg })
            }
          }
          if (validValues.length) {
            opt.success({ result: validValues })
          }
        } else {
          opt.fail({ errMsg: '未查询到数据！' })
        }
      } else {
        opt.success({ result: opt.data.options })
      }
    }
  } catch (e) {}
}

const isMatch = (showrow) => {
  // 手机号、卡号、店铺名、店铺ID、店铺自定义编号、一级业态、二级业态支持批量输入
  return (
    ['in', 'notin'].includes(showrow.operator) &&
    ['_mobile', '_membercard_id', 'shopname_group', 'shopname', 'shopCode', 'shopID', 'commercialtypename', 'subcommercialtypename'].includes(showrow.code)
  )
}

const isUseSelectShop = (showrow) => {
  // 选择 店铺名 使用商户选择组件 (集团版先隐藏)
  return ['shopname_group', 'shopname'].includes(showrow.code) && !isGroupProject.value
}

const handleClickSelectShop = (isMultiple) => {
  selectShopRef.value?.init({
    isMultiple,
  })
}

const getShopInfo = (e: any) => {
  if (e.isMultiple) {
    // 多选
    const values = e.data.map((item) => item.Name)
    showrow.value.values = [...new Set(showrow.value.values.concat(values))]
  } else {
    // 单选
    if (e.data.length) {
      const value = e.data[0].Name
      showrow.value.values = [value]
    }
  }
}

const handleClear = (e: Event) => {
  e.stopPropagation()
  showrow.value.values = ['']
}
</script>

<style lang="scss" scoped>
:deep(.custom-input) {
  position: relative;

  &:hover {
    .custom-delete-button {
      display: block;
    }
  }

  .el-input {
    .el-input__inner {
      margin-right: 20px;
    }
  }

  .custom-delete-button {
    display: none;
    position: absolute;
    right: 10px;
    top: 50%;
    transform: translateY(-50%);
    cursor: pointer;
    color: #999;
    line-height: 1;
  }
}
</style>
