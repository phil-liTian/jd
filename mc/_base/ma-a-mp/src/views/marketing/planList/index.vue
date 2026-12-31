<template>
  <teleport v-if="targetElementID && showSwitchBtn" :to="targetElementID">
    <el-button-group>
      <el-button :type="styleType === 1 ? 'primary' : ''" @click="handleSwitchStyleType(1)"> <Icon id="icon-liebiao"></Icon> </el-button>
      <el-button :type="styleType === 2 ? 'primary' : ''" @click="handleSwitchStyleType(2)"> <Icon id="icon-riqi"></Icon> </el-button>
    </el-button-group>
  </teleport>
  <el-container>
    <el-main>
      <el-row justify="space-between">
        <el-form :inline="true" :model="searchFormData" size="large" @submit.prevent>
          <el-form-item v-if="styleType === 2">
            <el-date-picker
              v-model="calendarSetting.date"
              type="month"
              format="YYYY-MM"
              value-format="YYYY-MM"
              placeholder="请选择年月"
              :clearable="false"
              :editable="false"
              style="width: 130px"
            />
          </el-form-item>
          <el-form-item v-if="radio1List.length">
            <el-radio-group v-model="searchFormData.type" @change="handleGetList">
              <el-radio-button v-for="(item, index) in radio1List" :key="index" :label="item.label" :value="item.value" />
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="searchFormData.type === 1">
            <el-radio-group v-model="searchFormData2.mplanStatus" @change="handleGetList">
              <el-radio-button v-for="(item, index) in radio2List" :key="index" :label="item.label" :value="item.value" />
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="searchFormData.type === 2 || searchFormData.type === 3">
            <el-radio-group v-model="searchFormData2.aplanStatus" @change="handleGetList">
              <el-radio-button v-for="(item, index) in radio3List" :key="index" :label="item.label" :value="item.value" />
            </el-radio-group>
          </el-form-item>
          <el-form-item>
            <el-input
              v-model.trim="searchFormData.keywords"
              :prefix-icon="Search"
              placeholder="请输入关键字"
              style="width: 245px"
              @input="handleInput"
              clearable
            ></el-input>
            <el-dropdown
              trigger="click"
              v-if="styleType === 2"
              @command="handleChangeWeek"
              :popper-options="{
                modifiers: [
                  {
                    name: 'computeStyles',
                    options: { gpuAcceleration: false, adaptive: false },
                  },
                ],
              }"
            >
              <span class="el-dropdown-link">
                <Icon id="icon-setting2" size="22" style="margin-left: 20px; color: #aaa; cursor: pointer"></Icon>
              </span>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="1" :style="calendarSetting.week == 1 ? 'color: #409eff;' : ''">周起始日：周一</el-dropdown-item>
                  <el-dropdown-item :command="0" :style="calendarSetting.week == 0 ? 'color: #409eff;' : ''">周起始日：周日</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </el-form-item>
        </el-form>
        <el-form-item>
          <template v-if="checkPermission(10)">
            <el-button v-if="styleType === 1 && showMutipleBtn" type="primary" link @click="batchOperations">批量操作</el-button>
          </template>
          <template v-if="checkPermission(9)">
            <el-button class="js-create-new-plan" v-if="showAddPlanBtn" type="primary" round @click="createPlan">{{ buttonName }}</el-button>
          </template>
        </el-form-item>
      </el-row>

      <template v-if="styleType === 1">
        <!-- 表格组件 -->
        <planListTable
          ref="planListTableRef"
          :data="{
            queryData: planListQueryData,
            showMutiple: showMutipleBtn,
          }"
          @select="handleMutiSelect"
        ></planListTable>
      </template>

      <template v-if="styleType === 2">
        <!-- 日历组件 -->
        <planListCalendar :data="calendarQueryData" @daychange="handleDaychange"></planListCalendar>
      </template>
    </el-main>
  </el-container>

  <!-- 选择营销模板 -->
  <planTemplate ref="planTemplateRef"></planTemplate>
  <!-- 选择分类 -->
  <select-category ref="selectCategoryRef"></select-category>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { emitter } from '@/utils/eventBus'
import _ from 'lodash'
import Icon from '@/components/Icon.vue'
import planListTable from '../components/planListTable/index.vue'
import planListCalendar from '../components/planListCalendar/index.vue'
import planTemplate from '../components/PlanTemplate/index.vue'
import SelectCategory from '../components/SelectCategory/index.vue'
import checkPermission from '@/utils/permission'
import checkPermissionXK from '@/utils/permission_xk'
import useGlobalStore from '@/stores/global'
import { Search } from '@element-plus/icons-vue'

import 'driver.js/dist/driver.css'
import { driver } from 'driver.js'

const instance = getCurrentInstance()
const { $dayjs, $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const router = useRouter()

const globalStore = useGlobalStore()
const { isGroupProject, firstInShowGuide } = storeToRefs(globalStore)

const projectID = ref(route.query.projectID)
const categoryID = ref(Number(route.query.categoryID) || 0)
const subCategoryID = ref(Number(route.query.subCategoryID) || 0)
const atype = ref(route.query.atype)
const queryData = atype.value ? { atype: atype.value } : {}
const targetElementID = ref('')

const planTemplateRef = ref(null)
const styleType = ref(1)
const calendarSetting = reactive({
  date: $dayjs().format('YYYY-MM'),
  week: 1,
})
// 日历组件查询关键字
const calendarKeywords = ref('')

const selectCategoryRef = ref(null)
const planListTableRef = ref(null)

// 选中的项目
const multipleSelection = ref([])

// 自动营销
const searchFormData = reactive({
  projectID: projectID.value,
  type: ['4', '6'].includes(atype.value) ? 2 : 0,
  atype: +atype.value || 0,
  keywords: '',
})

// 营销状态
const searchFormData2 = reactive({
  aplanStatus: ['4', '5', '6'].includes(atype.value) ? 0 : 1,
  mplanStatus: 0,
})

// 日历筛选过滤
const calendarQueryData = computed(() => {
  let extraConfig = {}
  if (searchFormData.type === 0) {
    extraConfig = {}
  } else if (searchFormData.type === 1) {
    extraConfig = {
      mplanStatus: searchFormData2.mplanStatus,
    }
  } else if ([2, 3].includes(searchFormData.type)) {
    extraConfig = {
      aplanStatus: searchFormData2.aplanStatus,
    }
  }
  return {
    type: searchFormData.type,
    projectID: searchFormData.projectID,
    keywords: calendarKeywords.value,
    categoryID: categoryID.value,
    subCategoryID: subCategoryID.value,
    ...extraConfig,
    ...calendarSetting,
  }
})

const buttonName = computed(() => {
  if (['4', '6'].includes(atype.value)) {
    return '+创建营销规则'
  }
  return '+创建营销计划'
})

const pageName = computed(() => {
  if (['4'].includes(atype.value)) {
    return '营销规则'
  } else if (['5', '6'].includes(atype.value)) {
    return '营销插件'
  }
  return '营销计划'
})

const radio1List = computed(() => {
  const { defaultType_xk } = $commonJS.getPlanType()
  if (['4', '6'].includes(atype.value)) {
    return [] // 只有事件触发不展示下拉列表
  } else if (['5'].includes(atype.value)) {
    return [
      {
        label: '全部',
        value: 0,
      },
      {
        label: '事件触发',
        value: 2,
      },
      {
        label: '周期执行',
        value: 3,
      },
    ]
  } else {
    const defaultTypes = defaultType_xk.map((item) => {
      return {
        label: item.label,
        value: item.value,
      }
    })
    return [
      {
        label: '全部',
        value: 0,
      },
      ...defaultTypes,
    ]
  }
})

const radio2List = reactive([
  {
    label: '全部',
    value: 0,
  },
  {
    label: '未开始',
    value: 1,
  },
  {
    label: '运行中',
    value: 2,
  },
  {
    label: '已结束',
    value: 3,
  },
  {
    label: '发送失败',
    value: 5,
  },
])

const radio3List = reactive([
  {
    label: '全部',
    value: 0,
  },
  {
    label: '已启用',
    value: 1,
  },
  {
    label: '已禁用',
    value: 2,
  },
])

// 显示切换日历按钮
const showSwitchBtn = computed(() => {
  if (['4', '5', '6'].includes(atype.value)) return false
  return true
})

// 显示批量操作按钮
const showMutipleBtn = computed(() => {
  return true
})

// 显示创建营销计划按钮
const showAddPlanBtn = computed(() => {
  if (['5', '6'].includes(atype.value)) return false
  return true
})

// 计划列表查询参数
const planListQueryData = computed(() => {
  let otherSearchData: any = {}
  if (searchFormData.type === 1) {
    // 单次营销
    otherSearchData.mplanStatus = searchFormData2.mplanStatus
  } else if (searchFormData.type === 2 || searchFormData.type === 3) {
    // 事件营销 和 周期营销
    otherSearchData.aplanStatus = searchFormData2.aplanStatus
  }

  // 一级分类
  if (categoryID.value) {
    otherSearchData.categoryID = categoryID.value
  }

  // 二级分类
  if (subCategoryID.value) {
    otherSearchData.subCategoryID = subCategoryID.value
  }

  return {
    ...searchFormData,
    ...otherSearchData,
  }
})

const stepsData = ref([
  {
    element: '.el-menu-c-left .el-menu .js-el-menu-item-1 .el-menu-item__title--custom',
    show: true,
    popover: { title: '标签管理', description: '点击进入标签列表页，支持标签查看、新建、编辑、删除等', side: 'right', align: 'start' },
  },
  {
    element: '.el-menu-c-left .el-menu .js-el-menu-item-3 .el-menu-item__title--custom',
    show: checkPermission(2),
    popover: { title: '营销规则', description: '点击进入营销规则列表页，支持营销规则查看、新建、编辑、删除等', side: 'right', align: 'start' },
  },
  {
    element: '.el-menu-c-left .el-menu .js-el-menu-item-4 .el-menu-item__title--custom',
    show: checkPermission(3) && checkPermissionXK('YYsjims_All') && !isGroupProject.value,
    popover: { title: '运营管家', description: '点击进入运营管家列表页，支持针对ToB用户的运营计划管理', side: 'right', align: 'start' },
  },
  {
    element: '.el-menu-c-left .el-menu .js-el-menu-item-6 .el-menu-item__title--custom',
    show: checkPermission(6) || ((checkPermission(7) || checkPermission(19) || checkPermission(25) || checkPermission(27)) && !isGroupProject.value),
    popover: { title: '基础设置', description: '支持券库存预警方式设置、全局推送限制等操作', side: 'right', align: 'start' },
  },
  {
    element: '.el-menu-c-right .sub-menu-list .el-sub-menu:nth-child(1)',
    show: true,
    popover: {
      title: '营销分类',
      description: '点击分类，即可查看、管理当前分类下的营销计划，鼠标悬浮营销计划分类，支持分类编辑、删除',
      side: 'right',
      align: 'start',
    },
  },
  {
    element: '.el-dropdown-btns .el-dropdown-btn',
    show: checkPermission(14),
    popover: { title: '添加分类', description: '点击创建营销计划分类，创建后的营销计划分类，鼠标悬浮支持编辑、删除', side: 'right', align: 'start' },
  },
  {
    element: '#teleportHeadRight .el-button-group',
    show: showSwitchBtn.value,
    popover: { title: '日历视图', description: '点击切换当前列表页至日历视图，即按“日历”查看营销计划', side: 'left', align: 'start' },
  },
  {
    element: '.js-create-new-plan',
    show: checkPermission(9),
    popover: { title: '新建计划', description: '点击创建营销计划，支持选择不同场景的营销模板', side: 'left', align: 'start' },
  },
])

const filterSteps = stepsData.value.filter((item) => item.show)

const driverObj = driver({
  showProgress: true,
  allowClose: true,
  opacity: 0.5,
  keyboardControl: false,
  nextBtnText: '下一步',
  prevBtnText: '上一步',
  closeBtnText: '关闭',
  doneBtnText: '立即体验',
  steps: filterSteps,
  onDestroyStarted: () => {
    if (!driverObj.hasNextStep()) {
      destroyDriver()
    } else {
      driverObj.moveNext()
    }
  },
  onCloseClick: () => {
    destroyDriver()
  },
})

filterSteps[filterSteps.length - 1].onNextClick = function () {
  destroyDriver()
}

function destroyDriver() {
  driverObj.destroy()
  $commonJS.setLocalData('firstin_show_guide', 'true')
  globalStore.$patch({
    firstInShowGuide: true,
  })
}

const handleMutiSelect = (value) => {
  multipleSelection.value = value
}

// 批量操作
const batchOperations = () => {
  if (!multipleSelection.value.length) {
    ElMessage.error(`请选择${pageName.value}`)
    return
  }
  selectCategoryRef.value?.init({
    title: '批量操作',
    desc: `将当前所选${pageName.value}移动到：`,
    success: async ({ result, done }) => {
      const res: any = await updatePlanCategory({
        categoryID: result.categoryID,
        subCategoryID: result.subCategoryID,
        planIds: multipleSelection.value,
      })
      if (res.bizCode === 1) {
        done()
        ElMessage.success('操作成功')
        planListTableRef.value?.getData()
        emitter.emit('update-category')
      }
    },
  })
}

// 创建营销计划
const createPlan = () => {
  if (!categoryID.value) {
    ElMessage.error('请先选择或添加分类')
    return
  }
  if (['4'].includes(atype.value)) {
    const routeData = router.resolve({
      name: 'planEdit',
      query: {
        projectID: projectID.value,
        categoryID: categoryID.value,
        subCategoryID: subCategoryID.value,
        ...queryData,
      },
    })
    window.open(routeData.href, '_blank')
  } else {
    planTemplateRef.value?.init()
  }
}

const handleGetList = () => {
  if (!categoryID.value) return
  nextTick(() => {
    if (styleType.value === 1) {
      planListTableRef.value?.getData()
    }
  })
}

const handleSwitchStyleType = (type: number) => {
  if (!categoryID.value) {
    ElMessage.error('请先选择或添加分类')
    return
  }
  styleType.value = type
  handleGetList()
}

const handleChangeWeek = (value) => {
  calendarSetting.week = value
}

const handleDaychange = (e: any) => {
  calendarSetting.date = e
}

const handleInput = _.debounce(() => {
  handleGetList()
  calendarKeywords.value = searchFormData.keywords
}, 2000)

const changeMetaName = () => {
  emitter.emit('changeMetaName', {
    name: pageName.value + '列表',
  })
}

onMounted(() => {
  handleGetList()
  changeMetaName()
  nextTick(() => {
    targetElementID.value = '#teleportHeadRight'
    // 标准版-隐藏首次指引弹窗
    // if (!firstInShowGuide.value && categoryID.value) {
    //   setTimeout(() => {
    //     driverObj.drive()
    //   }, 1000)
    // }
  })
})
</script>

<style lang="scss" scoped></style>
