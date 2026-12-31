<template>
  <el-tooltip
    ref="eltRef"
    placement="bottom-start"
    effect="light"
    :visible="true"
    trigger="click"
    :popper-class="{
      'el-select-v2__popper': true,
      'el-zoom-in-top-enter-active el-zoom-in-top-enter-to': visible,
      'el-zoom-in-top-leave-active el-zoom-in-top-leave-to': !visible,
    }"
    pure
    teleported
    transition="el-zoom-in-top"
    :show-arrow="true"
    :gpu-acceleration="false"
    :popper-options="{
      modifiers: [
        {
          name: 'offset',
          options: {
            offset: [0, 12],
          },
        },
      ],
    }"
  >
    <template #default>
      <div class="el-select-v2 el-select-v2--large" @click.stop="clickSelectHandle" :style="{ width: width + '%' }">
        <div class="el-select-v2__wrapper is-filterable" :class="{ 'is-focused': isSelectFocus, 'el-select-v2__disable': disabled }">
          <div class="el-select-v2__selection">
            <template v-for="(item, index) in optionsList.valueItemList" :key="index">
              <div class="el-select-v2__selected-item">
                <span class="el-tag is-closable el-tag--info el-tag--default el-tag--light">
                  <span class="el-tag__content">
                    <span class="el-select-v2__tags-text" style="max-width: 320px">{{ item.label }}</span>
                  </span>
                  <el-icon class="el-tag__close" @click.stop="deleteValueItem(item)"><Close /></el-icon>
                </span>
              </div>
            </template>

            <div class="el-select-v2__selected-item el-select-v2__input-wrapper" :style="{ width: textWidth + 'px' }">
              <input
                ref="selectInputRef"
                v-model="textValue"
                autocomplete="none"
                aria-autocomplete="list"
                aria-haspopup="listbox"
                autocapitalize="off"
                aria-expanded="true"
                class="el-select-v2__combobox-input"
                role="combobox"
                spellcheck="false"
                type="text"
                unselectable="on"
                :disabled="disabled"
              />
              <span class="el-select-v2__input-calculator" ref="selectTextRef">{{ textValue }}</span>
            </div>
          </div>
          <span class="el-select-v2__placeholder is-transparent" v-show="!optionsList.valueItemList.length && !textValue">{{ placeholder }}</span>
          <span class="el-select-v2__suffix">
            <el-icon class="el-select-v2__caret" :class="{ 'is-reverse': visibleTriggerSelect }"><ArrowUp /></el-icon>
          </span>
        </div>
      </div>
    </template>

    <template #content v-if="optionsList.list.length">
      <div class="el-select-dropdown is-multiple" @click.stop="handleContentClick">
        <div class="el-vl__wrapper elv_flex">
          <div class="el-select-dropdown__list con-box" ref="scorllRef" @scroll="scrollHandle">
            <div :style="{ height: (textValue ? optionsList.domList.length : optionsList.list.length) * 34 + 'px', width: '100%' }">
              <template v-for="(item, index) in optionsList.domList" :key="index">
                <li
                  class="el-select-dropdown__option-item"
                  :class="{ 'is-selected': optionsList.chooseIndex === item._index || item.checked }"
                  :style="{ position: 'absolute', left: '0', height: '34px', width: '100%', top: item.top + 'px' }"
                >
                  <div class="esv2_li" @click="chooseHandle(item, index)">
                    <el-checkbox
                      class="esv2_label"
                      @change="checkGroupHandle($event, item)"
                      v-model="item.checked"
                      size="default"
                      :indeterminate="item.indeterminate"
                    />
                    <span>{{ item.label }}</span>
                    <el-icon class="esv2_icon"><ArrowRight /></el-icon>
                  </div>
                </li>
              </template>
            </div>
          </div>
          <div class="con_right_box"></div>
          <div class="el-select-dropdown__list con-box" style="width: 300px" ref="oplistRef">
            <template v-for="(item, index) in optionsList.list[optionsList.chooseIndex].children" :key="index">
              <li class="el-select-dropdown__option-item" :class="{ 'is-selected': item.checked }">
                <div class="esv2_li">
                  <el-checkbox class="esv2_label" @change="chooseProjHandle($event, item)" v-model="item.checked" size="default" :label="item.label" />
                </div>
              </li>
            </template>
          </div>
        </div>
      </div>
    </template>
  </el-tooltip>
</template>

<script lang="ts" setup>
import { ref, reactive, watch, nextTick, onMounted, defineProps, defineEmits, computed, onUnmounted } from 'vue'
const props = defineProps({
  options: {
    type: Array,
    default: () => [],
  },
  placeholder: {
    type: String,
    default: '',
  },
  clearable: {
    type: Boolean,
    default: true,
  },
  filterable: {
    type: Boolean,
    default: true,
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  modelValue: {
    type: Array,
    default: () => [],
  },
  width: {
    type: String,
    default: '',
  },
  //是否是区域分类
  isArea: {
    type: Boolean,
    default: false,
  },
})
const emit = defineEmits(['update:modelValue'])

const valueList = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const visible = ref(false)

const eltRef = ref()

const handleContentClick = () => {
  selectInputRef.value.focus()
}

const visibleTriggerSelect = ref(false)
const isSelectFocus = ref(false)
const selectInputRef = ref()
const clickSelectHandle = () => {
  if (props.disabled) {
    return
  }
  visibleTriggerSelect.value = !visibleTriggerSelect.value
  isSelectFocus.value = true
  visible.value = !visible.value
  selectInputRef.value.focus()
  textValue.value = ''
  findGroupOption()
}
const outClickSelectHandle = () => {
  visibleTriggerSelect.value = false
  isSelectFocus.value = false
  visible.value = false
  textValue.value = ''
}

const textValue = ref('')
const optionsList = reactive({
  list: [],
  domList: [],
  chooseIndex: 0,
  valueItemList: [],
})

const setList = (i, filterable = false) => {
  if (textValue.value) {
    filterable = true
  }
  if (filterable) {
    optionsList.domList = optionsList.list
      .filter((f) => f.filterable)
      .map((m, i) => {
        const obj = JSON.parse(JSON.stringify(m))
        obj.top = i * 34
        return obj
      })
      .slice(i, i + 10)
    if (!optionsList.domList.length) {
      optionsList.domList = optionsList.list.slice(i, i + 10)
    }
  } else {
    optionsList.domList = optionsList.list.slice(i, i + 10)
  }
}
const isRender = ref(false)
const renderTree = () => {
  if (!valueList.value.length || !optionsList.list.length || isRender.value || optionsList.valueItemList.length) return
  isRender.value = true
  optionsList.list.forEach((f) => {
    let id = props.isArea ? f.optAreaId : f.groupID
    const checkArr = props.isArea ? valueList.value.filter((v) => v.optAreaId === id) : valueList.value.filter((v) => v[0] === id)
    if (checkArr.length) {
      checkArr.forEach((a) => {
        const i = props.isArea ? f.children.findIndex((c) => c.value === a.value) : f.children.findIndex((c) => c.value === a[1])
        if (i > -1) f.children[i].checked = true
        optionsList.valueItemList.push({
          value: f.children[i].value,
          label: `${props.isArea ? f.optAreaName : f.label} / ${f.children[i].label}`,
          _index: f.children[i]._index,
          _pIndex: f._index,
          groupID: props.isArea ? '' : f.value,
          optAreaId: props.isArea ? f.value : '',
          mallId: props.isArea ? f.children[i].id : '',
        })
      })
      if (checkArr.length !== f.children.length) {
        f.indeterminate = true
      } else {
        f.checked = true
      }
      if (optionsList.chooseIndex === 0) {
        optionsList.chooseIndex = f._index
      }
    }
  })
  isRender.value = false
}
watch(
  () => props.options,
  (val) => {
    optionsList.list = val.map((m: any, index: number) => {
      m.top = index * 34
      m.checked = false
      m.indeterminate = false
      m._index = index
      m.filterable = false
      if (m?.children?.length) {
        m.children.forEach((f, i) => {
          f.checked = false
          f._index = i
          f._pIndex = index
        })
      }
      return m
    })
    renderTree()
    setList(0)
  },
  { immediate: true }
)
watch(
  valueList,
  () => {
    renderTree()
  },
  { immediate: true }
)
const scorllRef = ref()
const scrollHandle = (val, loading = false) => {
  const scrollTop = val.target.scrollTop
  const i = parseInt(scrollTop / 34)
  if (loading) {
    nextTick(() => (scorllRef.value.scrollTop = scrollTop))
    return
  }
  setList(i)
}

const findGroupOption = () => {
  if (!optionsList.valueItemList.length) return
  const groupItem = optionsList.list[optionsList.valueItemList[0]._pIndex]
  optionsList.chooseIndex = groupItem._index
  scrollHandle({ target: { scrollTop: groupItem.top } }, true)
}

const oplistRef = ref()
const chooseHandle = (item: any, index: number, cIndex = 0) => {
  optionsList.chooseIndex = item._index
  nextTick(() => {
    oplistRef.value.scrollTop = cIndex * 34
  })
}
const chooseProjHandle = (val, item) => {
  const { groupID, groupName, label, value, _index, _pIndex } = item
  let valueItem = `[${groupID}]${groupName} / ${label}`
  if (props.isArea) {
    valueItem = `${item.optAreaName} / ${label}`
  }
  if (val) {
    if (optionsList.valueItemList.findIndex((f) => f.value === value) === -1) {
      let data = {
        mallId: '',
        optAreaId: '',
        value,
        label: valueItem,
        _index,
        _pIndex,
        groupID,
      }
      if (props.isArea) {
        data.mallId = item.id
        data.optAreaId = item.optAreaId
      }
      optionsList.valueItemList.push(data)
    }
  } else {
    const _index = optionsList.valueItemList.findIndex((f) => f.value === item.value)
    if (_index > -1) {
      optionsList.valueItemList.splice(_index, 1)
    }
  }
  setIndeterminate(item)
  valueList.value = optionsList.valueItemList.map((m) => [m.groupID, m.value])
  if (props.isArea) {
    valueList.value = optionsList.valueItemList.map((m) => ({ optAreaId: m.optAreaId, mallId: m.mallId, value: m.value }))
  }
}
const setIndeterminate = (item) => {
  const { _pIndex } = item
  const checkList = optionsList.list[_pIndex].children.filter((f) => f.checked)
  optionsList.list[_pIndex].indeterminate = checkList.length && checkList.length !== optionsList.list[_pIndex].children.length
  optionsList.list[_pIndex].checked = checkList.length && checkList.length === optionsList.list[_pIndex].children.length
}
const deleteValueItem = (item) => {
  const _index = optionsList.valueItemList.findIndex((f) => f.value === item.value)
  if (_index > -1) {
    optionsList.valueItemList.splice(_index, 1)
    setCheckByDeleteItem(item)
    valueList.value = optionsList.valueItemList.map((m) => [m.groupID, m.value])
    if (props.isArea) {
      valueList.value = optionsList.valueItemList.map((m) => ({ optAreaId: m.optAreaId, mallId: m.mallId, value: m.value }))
    }
  }
  selectInputRef.value.focus()
}
const setCheckByDeleteItem = (item) => {
  const { _index, _pIndex } = item
  optionsList.list[_pIndex].children[_index].checked = false
  setIndeterminate(item)
}

watch(
  () => optionsList.valueItemList.length,
  (val) => {
    nextTick(() => {
      eltRef.value.updatePopper()
    })
  },
  { immediate: true }
)

const checkGroupHandle = (val, item) => {
  const index = item._index
  optionsList.list[index].checked = val
  optionsList.list[index].children.forEach((f) => {
    f.checked = val
    chooseProjHandle(val, f)
  })
}

const filterHandle = (val) => {
  if (!val) {
    setList(0)
    return
  }
  let c_filter_i = 0
  let isFirst = true
  optionsList.list.forEach((f) => {
    const i = f.children.findIndex((s) => s.label.toLowerCase().includes(val.toLowerCase()))
    if (i > -1) {
      f.filterable = true
      if (isFirst) {
        c_filter_i = i
        isFirst = false
      }
    } else {
      f.filterable = false
    }
  })
  setList(0, true)
  chooseHandle(optionsList.domList[0], 0, c_filter_i)
}

const selectTextRef = ref()
const textWidth = ref(11)
watch(textValue, (val) => {
  if (val) scorllRef.value.scrollTop = 0
  filterHandle(val)
  nextTick(() => {
    textWidth.value = selectTextRef.value.offsetWidth < 11 ? 11 : selectTextRef.value.offsetWidth
  })
})

onMounted(() => {
  window.addEventListener('click', outClickSelectHandle)
})
onUnmounted(() => {
  window.removeEventListener('click', outClickSelectHandle)
})
</script>

<style lang="scss">
.esv2_icon {
  position: absolute;
  right: 20px;
  top: 11px !important;
  height: inherit;
  font-size: 12px;
}
.el-select-dropdown__option-item.is-selected .el-checkbox__label {
  color: var(--el-checkbox-checked-text-color);
}
.elt_v2 {
  margin-top: 0px !important;
  margin-left: 396px !important;
}
.esv2_label {
  float: left;
  margin-right: 8px !important;
}
.esv2_li {
}
.con-box {
  position: relative;
  overflow: hidden;
  will-change: transform;
  direction: ltr;
  height: 170px;
  width: 394px;
  overflow-y: scroll;
}
.el-select-v2 .el-select-v2__tags-text {
  justify-content: left;
}
.elv_flex {
  display: flex;
}
.con_right_box {
  &:after {
    content: '';
    display: block;
    position: absolute;
    width: 1px;
    height: 100%;
    background-color: var(--el-border-color-light);
    top: 0;
    left: 395px;
    z-index: 1;
  }
}
.el-select-v2__disable {
  background-color: #f5f7fa;
}
</style>
