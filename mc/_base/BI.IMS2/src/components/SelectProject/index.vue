<template>
  <div>
    <el-radio-group v-model="localProjectType" @change="handleChange">
      <template v-for="(item, index) in optionsSupportType">
        <el-radio :key="index" :label="item.label" :value="item.value" v-if="supportTypeIds.includes(item.value)"></el-radio>
      </template>
    </el-radio-group>
    <el-form-item label="" class="is-no-asterisk" v-if="localProjectType === 1 || localProjectType === 2" prop="supportProjectIds" style="margin-bottom: 0">
      <div class="rowitem-inner" style="width: 100%">
        <ul>
          <li v-for="(item, i) in choseProjs" :key="i">
            {{ item.value }}({{ item.id }})
            <span @click="removeProj(item)">删除</span>
          </li>
        </ul>
        <el-autocomplete
          class="inline-input"
          v-model="selectProjId"
          :fetch-suggestions="querySearchProj"
          @select="handleSelectProj"
          placeholder="请输入项目关键字"
          clearable
          style="width: 320px"
          ref="autocompleteRef"
        >
          <template #default="scope">
            <div class="name">
              {{ scope.item.value }} <span class="addr">({{ scope.item.id }})</span>
            </div>
          </template>
        </el-autocomplete>
      </div>
    </el-form-item>
  </div>
</template>

<script setup lang="ts" name="ProjectSelector">
import { ref, nextTick, computed, watch, onMounted } from 'vue'
import type { AutocompleteInstance } from 'element-plus'
import { getProjectList } from '@/api/base'

interface ProjectItem {
  id: number
  value: string
  isShow: boolean
}

interface Props {
  supportType?: any
  supportProjectIds?: number[]
  supportTypeIds?: number[]
}

const props = withDefaults(defineProps<Props>(), {
  supportType: 0,
  supportProjectIds: () => [],
  supportTypeIds: () => [0, 1],
})

const emit = defineEmits<{
  (e: 'update:supportType', value: number): void
  (e: 'update:supportProjectIds', value: number[]): void
  (e: 'change', data: { supportType: number; supportProjectIds: number[] }): void
}>()

const projects = ref<ProjectItem[]>([])
const flitProjs = computed(() => projects.value.filter((item) => item.isShow))
const choseProjs = ref<ProjectItem[]>([])
const selectProjId = ref('') // 当前选择项目
const autocompleteRef = ref<AutocompleteInstance>()
const optionsSupportType = reactive([
  {
    label: '全部项目',
    value: 0,
  },
  {
    label: '部分项目',
    value: 1,
  },
  {
    label: '排除部分项目',
    value: 2,
  },
])

// 本地状态管理
const localProjectType = ref(props.supportType)
const localSupportProjectIds = ref<number[]>([...props.supportProjectIds])

// 监听 props 变化
watch(
  () => props.supportType,
  (newVal) => {
    localProjectType.value = newVal
  }
)

watch(
  () => props.supportProjectIds,
  (newVal) => {
    localSupportProjectIds.value = [...newVal]
    // 只有在项目列表已加载时才更新显示
    if (projects.value.length > 0) {
      updateChoseProjs()
    }
  },
  { deep: true }
)

// 监听项目列表变化，确保在数据加载完成后正确渲染已选择项目
watch(
  () => projects.value.length,
  (newLength) => {
    if (newLength > 0 && localSupportProjectIds.value.length > 0) {
      updateChoseProjs()
    }
  }
)

// 项目搜索过滤
const querySearchProj = (queryString: any, cb: any) => {
  var projs = flitProjs.value
  var results = queryString ? projs.filter(createFilter(queryString)) : projs
  // 调用callback返回建议列表的数据
  cb(results)
}

const createFilter = (queryString: any) => {
  return (item: ProjectItem) => {
    return item.value.toLowerCase().indexOf(queryString.toLowerCase()) === 0 || item.id.toString().indexOf(queryString) === 0
  }
}

// 获取项目列表
const getProject = async () => {
  try {
    const res: any = await getProjectList({})
    if (res.bizCode === 1 && res.data) {
      const result = res.data

      projects.value = result.map((item: any) => {
        return {
          id: item.projectID,
          value: item.name,
          isShow: true,
        }
      })

      updateChoseProjs()
    }
  } catch (error) {
    console.error('获取项目列表失败:', error)
  }
}

// 更新已选择的项目
const updateChoseProjs = () => {
  const projIds = localSupportProjectIds.value
  if (projIds?.length > 0 && projects.value.length > 0) {
    // 重置所有项目显示状态
    projects.value.forEach((project) => {
      project.isShow = !projIds.includes(project.id)
    })
    // 设置已选择的项目
    choseProjs.value = projects.value.filter((item) => projIds.includes(item.id))
  } else {
    // 显示所有项目
    projects.value.forEach((project) => {
      project.isShow = true
    })
    choseProjs.value = []
  }
}

// 选择项目
const handleSelectProj = (item: any) => {
  choseProjs.value.push(item)
  localSupportProjectIds.value = choseProjs.value.map((item) => item.id)

  // 隐藏已选择的项目
  for (var i = 0; i < projects.value.length; i++) {
    if (projects.value[i].id == item.id) projects.value[i].isShow = false
  }
  selectProjId.value = ''

  // fixed：选择数据后，点击输入框没有立即加载数据
  autocompleteRef.value?.blur()
  nextTick(() => {
    if (autocompleteRef.value) {
      autocompleteRef.value?.focus()
    }
  })

  emit('update:supportProjectIds', localSupportProjectIds.value)
  emit('change', {
    supportType: localProjectType.value,
    supportProjectIds: localSupportProjectIds.value,
  })
}

// 移除项目
const removeProj = (item: ProjectItem) => {
  // 显示被移除的项目
  for (var i = 0; i < projects.value.length; i++) {
    if (projects.value[i].id == item.id) projects.value[i].isShow = true
  }

  choseProjs.value = choseProjs.value.filter((item2) => item2.id != item.id)
  localSupportProjectIds.value = choseProjs.value.map((item) => item.id)

  emit('update:supportProjectIds', localSupportProjectIds.value)
  emit('change', {
    supportType: localProjectType.value,
    supportProjectIds: localSupportProjectIds.value,
  })
}

// 项目类型改变
const handleChange = (e: any) => {
  if (e === 0) {
    localSupportProjectIds.value = []
    choseProjs.value = []
    // 显示所有项目
    projects.value.forEach((project) => {
      project.isShow = true
    })
  }

  emit('update:supportType', e)
  emit('change', {
    supportType: e,
    supportProjectIds: localSupportProjectIds.value,
  })
}

// 重置组件状态
const reset = () => {
  localProjectType.value = ''
  localSupportProjectIds.value = []
  choseProjs.value = []
  selectProjId.value = ''
  projects.value.forEach((project) => {
    project.isShow = true
  })
}

// 初始化
const init = () => {
  getProject()
}

// 暴露方法
defineExpose({
  reset,
  init,
})

// 组件挂载时初始化
onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.rowitem-inner ul li {
  display: inline-block;
  border-radius: 20px;
  background: #e9f3ff;
  border: 1px solid #cdd6e1;
  font-size: 14px;
  color: #666;
  position: relative;
  margin-right: 5px;
  margin-bottom: 5px;
  padding: 0 8px;
  height: 35px;
  line-height: 35px;
  cursor: pointer;

  span {
    display: none;
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    text-align: center;
    line-height: 30px;
    border-radius: 30px;
    background: #929daa;
    border: 1px solid #929daa;
    color: #fff;
  }

  &:hover span {
    display: block;
  }
}

.name {
  .addr {
    color: #999;
  }
}
</style>