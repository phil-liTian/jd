<template>
  <div>
    <el-form style="width: 100%">
      <el-form-item label="节点编号：">
        <span class="text-color-regular">{{ props.data.id }}</span>
      </el-form-item>
      <el-form-item label="" style="width: 100%">
        <div>
          <div>参与过以下任意营销计划，将不可参与当前营销计划：</div>
          <ul class="tag-ul" v-if="form.planExclusion?.length" style="margin-top: 20px">
            <li class="tag-li" v-for="(item, index) in form.planExclusion" :key="index">
              {{ item.planName }}（{{ item.planID }}）
              <span @click="handleDelete(index)">删除</span>
            </li>
          </ul>
        </div>
      </el-form-item>

      <el-autocomplete
        style="width: 320px"
        v-model="selectValue"
        :fetch-suggestions="
          (que, cb) => {
            debounce(que, cb)
          }
        "
        placeholder="请输入营销计划名称关键字"
        maxlength="30"
        @select="handleSelect"
        @blur="handleBlur"
        clearable
        :select-when-unmatched="true"
        ref="autocompleteRef"
      >
        <template #default="{ item }">
          <div class="value" :style="isMatch(item) ? 'color: var(--el-color-primary)' : ''">{{ item.label }}（{{ item.value }}）</div>
        </template></el-autocomplete
      >
    </el-form>
  </div>
</template>

<script setup lang="ts">
import _ from 'lodash'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  data: any
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  data: {},
  modelValue: {},
})
const route = useRoute()
const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)
const selectValue = ref('')
const projectID = ref(route.query.projectID)
const planID = ref(route.query.planID)
const searchList = ref([])
const autocompleteRef = ref(null)

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const handleDelete = (index) => {
  if (readonly.value) return
  form.value.planExclusion.splice(index, 1)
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
  if (que === '') {
    cb(searchList.value)
  } else {
    const filterData = searchList.value.filter((item: any) => new RegExp(que, 'i').test(item.label))
    cb(filterData)
  }
}

const handleSelect = (e: any) => {
  selectValue.value = ''
  if (!form.value.planExclusion.map((item: any) => item.planID).includes(e.value)) {
    form.value.planExclusion.push({
      planID: e.value,
      planName: e.label,
    })
  }

  // fixed：选择数据后，点击输入框没有立即加载数据
  autocompleteRef.value?.blur()
  nextTick(() => {
    if (autocompleteRef.value) {
      autocompleteRef.value?.focus()
    }
  })
}

const handleBlur = () => {
  selectValue.value = ''
}

const isMatch = (e) => {
  return form.value.planExclusion.map((item) => item.planID).includes(e.value)
}

const getSearchData = async () => {
  let res: any = await getSimplePlanGroupList({
    projectID: projectID.value,
    excludePlanIDs: planID.value ? [planID.value] : [],
    type: 2,
    subType: 1,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data || []
    searchList.value = result.map((item: any) => ({
      label: item.planName,
      value: item.planID,
    }))
  }
}

onMounted(() => {
  getSearchData()
})
</script>

<style lang="scss" scoped>
.tag-ul {
  .tag-li {
    display: inline-block;
    vertical-align: top;
    min-width: 90px;
    line-height: 28px;
    border-radius: 20px;
    background: #e9f3ff;
    border: 1px solid #cdd6e1;
    font-size: 14px;
    color: #666;
    position: relative;
    margin-bottom: 10px;
    margin-right: 10px;
    padding: 0 8px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    cursor: pointer;
    text-align: center;
    &:hover {
      > span {
        visibility: visible;
      }
    }
    > span {
      display: flex;
      align-items: center;
      justify-content: center;
      visibility: hidden;
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      line-height: 32px;
      -moz-border-radius: 30px;
      border-radius: 30px;
      background: #929daa;
      border: 1px solid #929daa;
      color: #fff;
      i {
        margin: 0 5px;
      }
    }
  }
}
</style>
