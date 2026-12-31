<template>
  <div>
    <div class="tag-tree-row">
      <andor-box v-if="list.length > 0" :value="1" :show-root="list.length > 1" :filter="false" margin="6">
        <template #content>
          <div class="tag-tree-col" v-for="(item, index) in list" :key="index">
            <div class="tag-tree-item">{{ item.value }}</div>
            <el-icon size="22" color="#d9d9d9" class="tag-add-btn" v-if="index === list.length - 1 && !props.disabled" @click="handleAdd"
              ><CirclePlus
            /></el-icon>
            <el-icon size="22" color="#d9d9d9" class="tag-delete-btn" v-if="!props.disabled" @click="handleDelete(index)"><CircleClose /></el-icon>
          </div>
        </template>
      </andor-box>
    </div>

    <el-row v-if="props.isOpen" justify="space-between">
      <el-form style="margin-left: auto" v-if="list.length && props.canSearch">
        <div class="tag-tree-search">
          黑名单人数：<el-button v-if="totalNum === ''" type="primary" link
            ><span style="width: 20px" v-if="isLoading"
              ><el-icon class="is-loading"><Loading /></el-icon></span
            ><span @click="handleSearch" v-else>点击查看</span></el-button
          >
          <template v-else
            >{{ totalNum }}人<el-button type="primary" link
              ><el-icon @click="handleSearch" size="14" :class="{ 'is-loading': isLoading }"><RefreshRight /></el-icon></el-button
          ></template>
        </div>
      </el-form>
    </el-row>

    <el-row justify="space-between">
      <el-button type="primary" v-if="!list.length" link @click="handleAdd">{{ buttonText }}</el-button>
    </el-row>
  </div>

  <!-- 添加标签弹窗 -->
  <addTagDialog v-model="dialogTagVisible" :tags="selectData" @confirm="handleConfirm"></addTagDialog>
</template>

<script setup lang="ts">
import addTagDialog from './addTagDialog.vue'
import andorBox from '@/views/marketing/components/AndOrBox/index.vue'
import _ from 'lodash'

const route = useRoute()
const projectID = ref(route.query.projectID)

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  isOpen?:boolean
  canSearch?: boolean
  disabled?: boolean
  buttonText?: string
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  isOpen: false,
  canSearch: false,
  disabled: false,
  buttonText: '+ 添加标签',
  modelValue: [],
})

const dialogTagVisible = ref(false)
const isLoading = ref(false)
const totalNum: any = ref<string | number>('')

// 选择的标签列表
const list = computed({
  get() {
    return props.modelValue || []
  },
  set(value: any) {
    emit('update:modelValue', value)
  },
})

const selectData = computed(() => _.flattenDeep(list.value))

const handleDelete = (index) => {
  if (props.disabled) return
  list.value.splice(index, 1)
}

const handleAdd = () => {
  if (props.disabled) return
  dialogTagVisible.value = true
}

const handleConfirm = (e) => {
  if (!e.length) return
  list.value.push(...e)
}

const handleSearch = async () => {
  if (isLoading.value) return
  isLoading.value = true
  const searchList = list.value.filter((item: any) => (Array.isArray(item) ? item.length !== 0 : true)).map(item => item.value)
  if (searchList.length) {
    const res: any = await queryTargetTagsCount({
      projectID: projectID.value,
      targetTags: searchList?.length ? [searchList] : [],
      blackTags: [],
    })
    if (res.bizCode === 1) {
      totalNum.value = res.data || 0
    } else {
      totalNum.value = 0
    }
  }
  isLoading.value = false
}
</script>

<style lang="scss" scoped></style>
