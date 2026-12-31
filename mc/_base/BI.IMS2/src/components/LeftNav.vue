<template>
  <div class="leftnav">
    <el-scrollbar>
      <div class="el-menu-c-left">
        <div class="logo">
          <img src="@/assets/images/logo_small.png" alt="" width="40" />
        </div>
        <el-menu :default-active="defaultActiveMain" :collapse="isCollapse" @select="handleSelectMainMenu">
          <el-menu-item
            v-for="(item, index) in filterMenuList"
            :class="'js-el-menu-item-' + item.type"
            :key="index"
            :index="index + 1 + ''"
            :style="item.hide ? { display: 'none' } : {}"
          >
            <div class="el-menu-item__title--custom">
              <i :class="'iconfont ' + item.icon"></i>
              <h4>{{ item.name }}</h4>
            </div>
          </el-menu-item>
        </el-menu>
      </div>

      <div class="el-menu-c-right">
        <el-menu :default-active="defaultActiveSub" :collapse="isCollapse" :unique-opened="isUniqueOpened" :default-openeds="defaultOpeneds">
          <a class="logo" :href="helpList.listLink" target="_blank">
            <img src="@/assets/images/logo.png" alt="" width="121" />
          </a>
          <template v-for="(mItem, mIndex) in filterMenuList" :key="mIndex">
            <template v-if="+defaultActiveMain === mIndex + 1">
              <!-- 动态菜单 -->
              <template v-if="mItem.showCategoryMenu">
                <div class="sub-menu-list">
                  <template v-for="(item, index) in mItem.children" :key="index">
                    <el-sub-menu :index="index + 1 + ''">
                      <template #title>
                        <el-icon class="el-icon-arrow" :size="12"><i-ep-ArrowRight /></el-icon>
                        <h4 :class="{ 'h4-nostandard': item.isStandard === 1 }" :title="item.name">{{ item.name }}</h4>
                        <el-dropdown
                          v-if="item.isStandard !== -1 && checkPermission(14)"
                          trigger="click"
                          @command="handleClickCommand"
                          @visible-change="handleVisibleChange"
                          popper-class="el-dropdown--popper"
                          :popper-options="{
                            modifiers: [
                              {
                                name: 'computeStyles',
                                options: { gpuAcceleration: false, adaptive: false },
                              },
                            ],
                          }"
                        >
                          <div
                            class="sandian-down-btn"
                            :class="{ 'sandian-down-btn--active': downIndex === index }"
                            @click.stop="handleClickDown(index)"
                            style="padding: 0 5px"
                          >
                            <Icon id="icon-sandian-down" :size="16"></Icon>
                          </div>
                          <template #dropdown>
                            <el-dropdown-menu>
                              <el-dropdown-item :command="{ menuType: 1, operateType: 'edit', rootMenu: null, parentMenu: mItem, menuData: item }">
                                <el-icon class="el-icon-edit" size="12"><i-ep-EditPen /></el-icon>编辑
                              </el-dropdown-item>
                              <el-dropdown-item
                                v-if="!item.children.length && item.canDelete && item.isStandard === 2"
                                :command="{ menuType: 1, operateType: 'delete', rootMenu: null, parentMenu: mItem, menuData: item }"
                              >
                                <el-icon class="el-icon-edit" size="12"><i-ep-CloseBold /></el-icon>删除
                              </el-dropdown-item>
                            </el-dropdown-menu>
                          </template>
                        </el-dropdown>
                      </template>
                      <template v-for="(sub, subidx) in item.children" :key="subidx">
                        <el-menu-item :index="index + 1 + '-' + (subidx + 1)" :class="{ 'is-active': categoryID == mItem.id && subCategoryID == sub.id }">
                          <h4 @click="gotoPageByCategoryID(item, sub, index, subidx)" :title="sub.name">
                            {{ sub.name }}{{ sub.count > 0 ? ' (' + sub.count + ')' : '' }}
                          </h4>
                          <el-dropdown
                            v-if="sub.isStandard !== -1 && checkPermission(14)"
                            trigger="click"
                            @command="handleClickCommand"
                            @visible-change="handleVisibleChange"
                            popper-class="el-dropdown--popper"
                            :popper-options="{
                              modifiers: [
                                {
                                  name: 'computeStyles',
                                  options: { gpuAcceleration: false, adaptive: false },
                                },
                              ],
                            }"
                          >
                            <div
                              class="sandian-down-btn"
                              :class="{ 'sandian-down-btn--active': downIndex === index + '-' + subidx }"
                              @click.stop="handleClickDown(index + '-' + subidx)"
                              style="padding: 0 13px 0 5px"
                            >
                              <Icon id="icon-sandian-down" :size="16"></Icon>
                            </div>
                            <template #dropdown>
                              <el-dropdown-menu>
                                <el-dropdown-item :command="{ menuType: 2, operateType: 'edit', rootMenu: mItem, parentMenu: item, menuData: sub }">
                                  <el-icon class="el-icon-edit" size="12"><i-ep-EditPen /></el-icon>编辑
                                </el-dropdown-item>
                                <el-dropdown-item
                                  v-if="sub.id !== categoryID && sub.canDelete && sub.isStandard === 2"
                                  :command="{ menuType: 2, operateType: 'delete', rootMenu: mItem, parentMenu: item, menuData: sub }"
                                >
                                  <el-icon class="el-icon-edit" size="12"><i-ep-CloseBold /></el-icon>删除
                                </el-dropdown-item>
                              </el-dropdown-menu>
                            </template>
                          </el-dropdown>
                        </el-menu-item>
                      </template>
                    </el-sub-menu>
                  </template>
                </div>
                <div class="el-dropdown-btns" v-if="mItem.showAddButton && checkPermission(14)">
                  <el-dropdown
                    class="el-dropdown-btn"
                    trigger="click"
                    @command="handleClickAddSubMenu"
                    :popper-options="{
                      modifiers: [
                        {
                          name: 'computeStyles',
                          options: { gpuAcceleration: false, adaptive: false },
                        },
                      ],
                    }"
                  >
                    <el-button plain :icon="Plus">添加分类</el-button>
                    <template #dropdown>
                      <el-dropdown-menu>
                        <el-dropdown-item :command="1" v-if="!['5', '6'].includes(atype)">一级分类</el-dropdown-item>
                        <el-dropdown-item :command="2">二级分类</el-dropdown-item>
                      </el-dropdown-menu>
                    </template>
                  </el-dropdown>
                </div>
              </template>
              <!-- 静态菜单 -->
              <template v-else>
                <template v-for="(item, index) in mItem.children" :key="index">
                  <el-menu-item :index="index + 1 + ''" v-if="!item.children?.length">
                    <template #title>
                      <el-icon class="el-icon-arrow" :size="12"><i-ep-ArrowRight /></el-icon>
                      <h4>{{ item.name }}</h4>
                    </template>
                  </el-menu-item>
                  <el-sub-menu :index="index + 1 + ''" v-else>
                    <template #title>
                      <el-icon class="el-icon-arrow" :size="12"><i-ep-ArrowRight /></el-icon>
                      <h4>{{ item.name }}</h4>
                    </template>
                    <template v-for="(sub, subidx) in item.children" :key="subidx">
                      <el-menu-item :index="index + 1 + '-' + (subidx + 1)" :class="{ 'is-active': isActive(item) }">
                        <h4 @click="gotoPageByRoutePath(sub, index + 1 + '-' + (subidx + 1))">{{ sub.name }}</h4>
                      </el-menu-item>
                    </template>
                  </el-sub-menu>
                </template>
              </template>
            </template>
          </template>
        </el-menu>
      </div>
    </el-scrollbar>
  </div>

  <!-- 一级目录弹窗 -->
  <el-dialog v-model="dialogVisible1" align-center :title="(formData1.id ? '修改' : '添加') + '一级分类'" width="500" style="max-width: 90%">
    <el-form ref="ruleformData1Ref" :model="formData1" :rules="rulesformData1" label-width="auto" style="width: 100%">
      <el-form-item label="一级分类：" prop="name">
        <el-input v-model.trim="formData1.name" maxlength="10" placeholder="不超过10个字" clearable style="width: 300px"></el-input>
      </el-form-item>
      <el-form-item label="权重顺序：" prop="sortWeight">
        <el-input v-model.number="formData1.sortWeight" v-input.int clearable style="width: 300px"></el-input>
        <el-popover placement="bottom-start" :width="200" content="数字越大越靠上">
          <template #reference>
            <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
          </template>
        </el-popover>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancelDialog(1)">取消</el-button>
        <el-button round type="primary" @click="handleConfirmDialog(1)"> 保存 </el-button>
      </div>
    </template>
  </el-dialog>

  <!-- 二级目录弹窗 -->
  <el-dialog v-model="dialogVisible2" align-center :title="(formData2.id ? '修改' : '添加') + '二级分类'" width="500" style="max-width: 90%">
    <el-form ref="ruleformData2Ref" :model="formData2" :rules="rulesformData2" label-width="auto">
      <el-form-item label="一级分类：" prop="parentID">
        <el-select v-model="formData2.parentID" clearable style="width: 300px" :disabled="formData2.id != 0" @change="handleChangeLevel1">
          <el-option v-for="item in level1List" :key="item.id" :label="item.name" :value="item.id"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="二级分类：" prop="name">
        <el-input v-model.trim="formData2.name" maxlength="10" placeholder="不超过10个字" clearable style="width: 300px"></el-input>
      </el-form-item>
      <el-form-item label="权重顺序：" prop="sortWeight">
        <el-input v-model.number="formData2.sortWeight" v-input.int clearable style="width: 300px"></el-input>
        <el-popover placement="bottom-start" :width="200" content="数字越大越靠上">
          <template #reference>
            <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
          </template>
        </el-popover>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancelDialog(2)">取消</el-button>
        <el-button round type="primary" @click="handleConfirmDialog(2)"> 保存 </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import common from '@/scripts/common'
import { storeToRefs } from 'pinia'
import { emitter } from '@/utils/eventBus'
import Icon from '@/components/Icon.vue'
import { Plus } from '@element-plus/icons-vue'
import _ from 'lodash'
import useGlobalStore from '@/stores/global'
import config from '@/utils/config'
import checkPermission from '@/utils/permission'
import checkPermissionXK from '@/utils/permission_xk'

const globalStore = useGlobalStore()
const { isGroupProject, isCollapse } = storeToRefs(globalStore)

const router = useRouter()
const route = useRoute()

let defaultActiveMain = ref('')
let defaultActiveSub = ref('')
let projectID = ref(route.query.projectID || 0)
let categoryID = ref(route.query.categoryID || 0)
let subCategoryID = ref(route.query.subCategoryID || 0)
let atype = ref(route.query.atype || 0)
let dialogVisible1 = ref(false)
let dialogVisible2 = ref(false)
let isUniqueOpened = ref(true)

const helpList = reactive({
  listLink: `${config.appBase}/v2/list`,
  errorCheckLink: `${config.appBase}/v2/helpCenter/errorCheck?projectID=${projectID.value}`,
  reissueLink: `${config.appBase}/v2/helpCenter/resendMaterials?projectID=${projectID.value}`,
  consumeLink: `${config.appBase}/v2/helpCenter/purchaseTraceability?projectID=${projectID.value}`,
  ecommerceLink: `${config.appBase}/v2/helpCenter/shoppingTraceability?projectID=${projectID.value}`,
  tuanLink: `${config.appBase}/v2/helpCenter/tuanTraceability?projectID=${projectID.value}`,
  errorLink: `${config.appBase}/v2/error`,
})

let menuList: any = ref([
  {
    name: '标签',
    type: 1,
    icon: 'icon-menu-qunzu',
    routePath: common.getTagUrl(projectID.value), // 跳BI自定义标签页
    children: [],
    showCategoryMenu: false,
    showAddButton: false,
    hasAuth: true,
  },
  {
    name: '营销',
    type: 2,
    icon: 'icon-menu-yingxiao',
    routePath: `${config.appBase}/v2/marketingPlan/planList`,
    children: [],
    showCategoryMenu: true,
    showAddButton: true,
    hasAuth: checkPermission(1),
    menuName: 'planList',
  },
  {
    name: '规则',
    type: 3,
    icon: 'icon-menu-guize',
    routePath: `${config.appBase}/v2/marketingPlan/planList`,
    query: {
      atypes: ['4'],
    },
    children: [],
    showCategoryMenu: true,
    showAddButton: true,
    hasAuth: checkPermission(2),
    menuName: 'planList',
  },
  {
    name: '运营',
    type: 4,
    icon: 'icon-menu-yunying',
    routePath: `${config.appBase}/v2/marketingPlan/noticeList`,
    children: [],
    query: {
      atypes: ['11'],
    },
    showCategoryMenu: true,
    showAddButton: true,
    hasAuth: checkPermission(3) && checkPermissionXK('YYsjims_All') && !isGroupProject.value,
    menuName: 'noticeList',
  },
  {
    name: '插件',
    type: 5,
    icon: 'icon-menu-chajian',
    routePath: `${config.appBase}/v2/marketingPlan/planList`,
    children: [],
    query: {
      atypes: ['6', '5'],
    },
    showCategoryMenu: true,
    showAddButton: true,
    hasAuth: checkPermission(4) && !isGroupProject.value,
    menuName: 'planList',
  },
  {
    name: '设置',
    type: 6,
    icon: 'icon-menu-shezhi',
    routePath: '',
    showCategoryMenu: false,
    showAddButton: false,
    hasAuth: checkPermission(6) || ((checkPermission(7) || checkPermission(19) || checkPermission(25) || checkPermission(27)) && !isGroupProject.value),
    children: [
      {
        id: 1,
        name: '系统设置',
        hasAuth: true,
        children: [
          {
            id: 1,
            name: '全局推送限制',
            routePath: `${config.appBase}/v2/systemSetting/pushLimit?projectID=${projectID.value}`,
            hasAuth: checkPermission(6),
            menuName: 'pushLimit',
          },
          {
            id: 2,
            name: '黑名单配置',
            routePath: `${config.appBase}/v2/systemSetting/blacklist?projectID=${projectID.value}`,
            hasAuth: checkPermission(25) && !isGroupProject.value,
            menuName: 'blacklist',
          },
          {
            id: 3,
            name: '券库存预警方式',
            routePath: `${config.appBase}/v2/systemSetting/couponInventoryAlert?projectID=${projectID.value}`,
            hasAuth: checkPermission(7) && !isGroupProject.value,
            menuName: 'couponInventoryAlert',
          },
          {
            id: 4,
            name: '营销事件配置',
            routePath: `${config.appBase}/v2/eventConfig/list?projectID=${projectID.value}`,
            hasAuth: checkPermission(19) && !isGroupProject.value,
            menuName: 'eventConfigList',
          },
          // || checkPermission(20)
          // {
          //   id: 5,
          //   name: '功能配置',
          //   routePath: `${config.appBase}/v2/systemSetting/baseConfig?projectID=${projectID.value}`,
          //   hasAuth: checkPermission(20),
          // },
          {
            id: 5,
            name: '第三方权益配置',
            routePath: `${config.appBase}/v2/systemSetting/thirdPartyBenefitConfig?projectID=${projectID.value}`,
            hasAuth: checkPermission(27),
            menuName: 'thirdPartyBenefitConfig',
          },
        ],
      },
    ],
  },
  {
    name: '帮助',
    type: 7,
    icon: '',
    routePath: '',
    showCategoryMenu: false,
    showAddButton: false,
    hide: true,
    hasAuth: checkPermission(5),
    children: [
      {
        id: 1,
        name: '帮助中心',
        hasAuth: true,
        children: [
          {
            id: 1,
            name: '异常排查指引',
            routePath: helpList.errorCheckLink,
            hasAuth: true,
          },
          {
            id: 2,
            name: '营销资源补发',
            routePath: helpList.reissueLink,
            hasAuth: checkPermission(15),
          },
          {
            id: 3,
            name: '消费满赠追溯',
            routePath: helpList.consumeLink,
            hasAuth: checkPermission(5),
          },
          {
            id: 4,
            name: '电商营销追溯',
            routePath: helpList.ecommerceLink,
            hasAuth: checkPermission(5),
          },
          {
            id: 5,
            name: '团购营销追溯',
            routePath: helpList.tuanLink,
            hasAuth: checkPermission(5),
          },
        ],
      },
    ],
  },
])

let defaultOpeneds = ref([''])
let downIndex = ref('')
let isClickDropDown = ref(false)
const ruleformData1Ref = ref<FormInstance>()
const ruleformData2Ref = ref<FormInstance>()

let formData1 = ref({
  id: 0,
  isStandard: 2, // 非标准
  name: '',
  parentID: 0,
  projectID: projectID.value,
  sortWeight: 0,
  type: 0,
})

let formData2 = ref({
  id: 0,
  isStandard: 2, // 非标准
  name: '',
  parentID: '',
  projectID: projectID.value,
  sortWeight: 0,
  type: 0,
})

const rulesformData1 = reactive<FormRules<RuleForm>>({
  name: [
    { required: true, message: '请输入一级分类', trigger: 'blur' },
    { message: '输入字符长度不能大于10', trigger: 'blur' },
  ],
  sortWeight: [{ required: true, message: '请输入权重顺序', trigger: 'blur' }],
})

const rulesformData2 = reactive<FormRules<RuleForm>>({
  parentID: [{ required: true, message: '请选择一级分类', trigger: 'change' }],
  name: [
    { required: true, message: '请输入二级分类', trigger: 'blur' },
    { message: '输入字符长度不能大于10', trigger: 'blur' },
  ],
  sortWeight: [{ required: true, message: '请输入权重顺序', trigger: 'blur' }],
})

const filterMenuList = ref([])

const getSubActive = () => {
  let i0 = 0
  let j0 = 0
  for (let i = 0; i < filterMenuList.value.length; i++) {
    const item = filterMenuList.value[i]
    if (item.showCategoryMenu && item.children?.length && (route.query?.atype ? item.query?.atypes.includes(route.query.atype) : !item.query?.atypes)) {
      for (let j = 0; j < item.children.length; j++) {
        const subItem = item.children[j]
        for (let k = 0; k < subItem.children.length; k++) {
          const innerSubItem = subItem.children[k]
          if (
            subItem.id == categoryID.value &&
            innerSubItem.id == subCategoryID.value &&
            (route.query.atype ? innerSubItem.atype == route.query.atype : true)
          ) {
            i0 = j + 1
            j0 = k + 1
            break
          }
        }
      }
    } else if (!item.showCategoryMenu && item.children?.length) {
      for (let j = 0; j < item.children.length; j++) {
        const subItem = item.children[j]
        if (subItem.children.length) {
          for (let k = 0; k < subItem.children.length; k++) {
            const innerSubItem = subItem.children[k]
            if (
              innerSubItem.routePath.includes(route.path) ||
              (innerSubItem.menuName && route.meta.activeMenu && innerSubItem.menuName === route.meta.activeMenu)
            ) {
              i0 = j + 1
              j0 = k + 1
              break
            } else {
              if (innerSubItem.children?.length) {
                for (let t = 0; t < innerSubItem.children.length; t++) {
                  if (
                    innerSubItem.children[t].routePath.includes(route.path) ||
                    (innerSubItem.children[t].menuName && route.meta.activeMenu && innerSubItem.children[t].menuName === route.meta.activeMenu)
                  ) {
                    i0 = j + 1
                    j0 = k + 1
                    break
                  }
                }
              }
            }
          }
        } else {
          if (item.routePath.includes(route.path)) {
            i0 = j + 1
            break
          }
        }
      }
    }
  }
  if (i0 > 0 && j0 > 0) {
    defaultActiveSub.value = `${i0}-${j0}`
  } else {
    // 如果没有匹配到二级页面,跳转到错误页面
    if (categoryID.value) {
      router.replace({
        path: helpList.errorLink,
        query: {
          projectID: projectID.value,
        },
      })
    } else {
      getList()
    }
  }
}

const getMainActive = () => {
  let index = 0
  for (let i = 0; i < filterMenuList.value.length; i++) {
    const item = filterMenuList.value[i]
    if (
      ((item.routePath && item.routePath.includes(route.path)) ||
        (item.menuName && route.meta.activeMenu && item.menuName === (['11'].includes(route.query.atype) ? 'noticeList' : route.meta.activeMenu))) &&
      (route.query?.atype ? item.query?.atypes.includes(route.query.atype) : true)
    ) {
      index = i + 1
    } else if (item.children?.length && !item.showCategoryMenu) {
      if (
        item.children.some((item) =>
          item.children.some(
            (item) =>
              item.routePath.includes(route.path) ||
              (item.menuName && route.meta.activeMenu && item.menuName === route.meta.activeMenu) ||
              item.children?.some((item) => item.routePath.includes(route.path))
          )
        )
      ) {
        index = i + 1
      }
    }
    if (index > 0) {
      defaultActiveMain.value = index + ''
      break
    }
  }
}

watch(
  () => route.fullPath,
  () => {
    // 更新当前分类ID
    categoryID.value = route.query.categoryID || 0
    subCategoryID.value = route.query.subCategoryID || 0
    if (filterMenuList.value.length) {
      getMainActive() // 标记一级菜单
      getSubActive() // 标记二级菜单
    }
    atype.value = route.query.atype || 0
  },
  {
    deep: true,
    immediate: true,
  }
)

const level1List = computed(() => {
  if (defaultActiveMain.value) {
    const list = filterMenuList.value[defaultActiveMain.value - 1]?.children || []
    return list.filter((item) => item.isStandard === 2)
  } else {
    return []
  }
})

const handleSelectMainMenu = (index) => {
  const routeItem = filterMenuList.value[index - 1]
  if (routeItem.showCategoryMenu) {
    if (routeItem.children.length) {
      const atype = routeItem.children[0]?.atype
      // 动态二级菜单跳转
      const atypeQuery = atype ? { atype } : {}
      let idQuery = {}
      if (routeItem.children[0]?.children?.length) {
        const id = routeItem.children[0]?.id
        const subId = routeItem.children[0]?.children[0]?.id
        idQuery = { categoryID: id, subCategoryID: subId }
      }
      router.replace({
        path: routeItem.routePath,
        query: {
          projectID: projectID.value,
          ...idQuery,
          ...atypeQuery,
        },
      })
    } else {
      // 如果没有二级菜单，则取一级菜单中的atype跳转至对应的一级页面，防止切换了一级菜单页面没有切换
      const atypeQuery = routeItem.query?.atypes?.length ? { atype: routeItem.query.atypes[0] } : {}
      router.replace({
        path: routeItem.routePath,
        query: {
          projectID: projectID.value,
          ...atypeQuery,
        },
      })
    }
  } else {
    if (!routeItem.children?.length) {
      // 一级菜单直接跳转
      if (/^(https:|http:|)\/\//i.test(routeItem.routePath)) {
        const beforeActiveMain = defaultActiveMain.value
        defaultActiveMain.value = index + ''
        setTimeout(() => {
          nextTick(() => {
            defaultActiveMain.value = beforeActiveMain + ''
            gotoLink(routeItem.routePath)
          })
        }, 0)
      }
    } else {
      // 普通二级菜单跳转
      let routePath = ''
      if (!routeItem.children[0].children?.length) {
        routePath = routeItem.children[0].routePath
      } else {
        routePath = routeItem.children[0].children[0].routePath
      }
      gotoLink(routePath)
    }
  }
}

function getCategoryListData(atype) {
  return new Promise(async (resolve) => {
    const res: any = await getCategoryList({
      projectID: projectID.value,
      atype,
    })
    if (res.bizCode === 1 && res.data) {
      let children: any = res.data
        .filter((item) => item.parentID === 0)
        .map((item) => {
          return {
            id: item.id,
            name: item.name,
            parentID: item.parentID,
            children: [],
            route: '',
            sortWeight: item.sortWeight,
            isStandard: item.isStandard,
            canDelete: item.canDelete,
            atype: item.type,
            hasAuth: true,
          }
        })
      // 二级分类
      res.data.forEach((item) => {
        let target = children.find((cItem) => cItem.id === item.parentID)
        if (target) {
          target.children.push({
            id: item.id,
            name: item.name,
            parentID: item.parentID,
            route: '',
            sortWeight: item.sortWeight,
            isStandard: item.isStandard,
            canDelete: item.canDelete,
            count: item.type === 11 ? item.noticeCount : item.planCount,
            noticeCount: item.noticeCount,
            planCount: item.planCount,
            atype: item.type,
            hasAuth: true,
          })
        }
      })
      // 新增二级全部分类
      children.forEach((item) => {
        if (item.children?.length) {
          item.children.unshift({
            id: 0,
            name: '全部',
            parentID: item.id,
            route: '',
            sortWeight: '',
            isStandard: -1,
            canDelete: false,
            count: item.children.reduce((total, cur) => (total += item.atype === 11 ? cur.noticeCount : cur.planCount), 0),
            atype: item.atype,
            hasAuth: true,
          })
        }
      })
      resolve(children)
    } else {
      resolve([])
    }
  })
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      callback && callback()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const resetForm = (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  formEl.resetFields()
  callback && callback()
}

const handleCancelDialog = (type) => {
  if (type === 1) {
    resetForm(ruleformData1Ref.value, () => {
      dialogVisible1.value = false
    })
  } else if (type === 2) {
    resetForm(ruleformData2Ref.value, () => {
      dialogVisible2.value = false
    })
  }
}

const handleConfirmDialog = (type) => {
  if (type === 1) {
    submitForm(ruleformData1Ref.value, async () => {
      const res: any = await addOrEditCategory(formData1.value)
      if (res.bizCode === 1) {
        dialogVisible1.value = false
        ElMessage.success('保存成功')
        getList()
      } else {
        ElMessage.error(res?.msg || '保存失败')
      }
    })
  } else if (type === 2) {
    submitForm(ruleformData2Ref.value, async () => {
      const res: any = await addOrEditCategory(formData2.value)
      if (res.bizCode === 1) {
        dialogVisible2.value = false
        ElMessage.success('保存成功')
        getList()
      } else {
        ElMessage.error(res?.msg || '保存失败')
      }
    })
  }
}

const editMenu = (menuType, operateType, rootMenu, parentMenu, menuData) => {
  if (menuType === 1) {
    if (operateType === 'edit') {
      dialogVisible1.value = true
      formData1.value = {
        id: menuData.id,
        isStandard: 2,
        name: menuData.name,
        parentID: 0,
        projectID: projectID.value,
        sortWeight: menuData.sortWeight,
        type: menuData.atype,
      }
    } else if (operateType === 'delete') {
      if (parentMenu.children?.length === 1) {
        ElMessage.error('删除失败！营销计划一级分类至少保留一个')
        return
      }
      ElMessageBox.confirm('是否删除当前一级分类', '提示', {
        type: 'warning',
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        center: true,
        roundButton: true,
        showClose: false,
      })
        .then(async () => {
          const res: any = await deleteCategory({
            id: menuData.id,
          })
          if (res.bizCode === 1) {
            ElMessage.success('删除成功')
            if (categoryID.value == menuData.id) {
              router.replace({
                path: parentMenu.routePath,
                query: {
                  projectID: projectID.value,
                  categoryID: parentMenu.children[0].id,
                  subCategoryID: 0,
                },
              })
            } else {
              getList()
            }
          } else {
            ElMessage.error(res?.msg || '删除失败')
          }
        })
        .catch((res) => {})
    }
  } else if (menuType === 2) {
    if (operateType === 'edit') {
      dialogVisible2.value = true
      formData2.value = {
        id: menuData.id,
        isStandard: 2,
        name: menuData.name,
        parentID: menuData.parentID,
        projectID: projectID.value,
        sortWeight: menuData.sortWeight,
        type: menuData.atype,
      }
    } else if (operateType === 'delete') {
      if (([5, 6].includes(+parentMenu.atype) || rootMenu.children.length === 1) && parentMenu.children.length === 2) {
        ElMessage.error('删除失败！营销计划二级分类至少保留一个')
        return
      }
      ElMessageBox.confirm('是否删除当前二级分类', '提示', {
        type: 'warning',
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        center: true,
        roundButton: true,
      })
        .then(async () => {
          const res: any = await deleteCategory({
            id: menuData.id,
          })
          if (res.bizCode === 1) {
            ElMessage.success('删除成功')
            if (categoryID.value == parentMenu.id && subCategoryID.value == menuData.id) {
              router.replace({
                path: rootMenu.routePath,
                query: {
                  projectID: projectID.value,
                  categoryID: parentMenu.id,
                  subCategoryID: 0,
                },
              })
            } else {
              getList()
            }
          } else {
            ElMessage.error(res?.msg || '删除失败')
          }
        })
        .catch((res) => {})
    }
  }
}

const getList = async () => {
  const childrenGroup: any = await getCategoryListData(-1)

  const children0 = childrenGroup.filter((item) => item.atype === 0) // 营销
  const children4 = childrenGroup.filter((item) => item.atype === 4) // 规则
  const children5 = childrenGroup.filter((item) => item.atype === 5) // 插件-营销
  const children6 = childrenGroup.filter((item) => item.atype === 6) // 插件-规则
  const children11 = childrenGroup.filter((item) => item.atype === 11) // 运营

  menuList.value.forEach(async (item) => {
    // 处理动态分类菜单
    if (item.showCategoryMenu) {
      if (item.query?.atypes) {
        if (item.query.atypes.includes('5') || item.query.atypes.includes('6')) {
          item.children = [...children6, ...children5]
        } else {
          let children: any = []
          if (item.query.atypes.includes('4')) {
            children = children4
          } else if (item.query.atypes.includes('11')) {
            children = children11
          }
          item.children = children
        }
      } else {
        item.children = children0
      }
    }
  })

  // 只显示有访问权限的菜单
  filterMenuList.value = menuList.value
    .filter((item) => item.hasAuth)
    .map((item) => {
      const { children = [], ...params } = item
      return {
        ...params,
        children: children
          .filter((item) => item.hasAuth)
          .map((item2) => {
            const { children = [], ...params } = item2
            return {
              ...params,
              children: children.filter((item3) => item3.hasAuth),
            }
          }),
      }
    })

  // 标记一级菜单
  getMainActive()

  // 如果是分类列表,地址栏没有分类id,则补充一级分类id和二级分类id
  const item = filterMenuList.value[+defaultActiveMain.value - 1]
  if (item?.showCategoryMenu && !route.query.categoryID && !route.meta.activeMenu) {
    // 如果请求地址没有一级分类，不刷新页面路由
    if (!item.children?.length) return
    // 将页面跳转到一级分类的二级分类
    let id = 0
    let subId = 0
    // 营销插件在插件的第二个子元素
    if (item.type === 5 && route.query.atype === '5') {
      id = item.children?.[1]?.id
      if (item.children?.[1]?.children?.length) {
        subId = item.children?.[1]?.children[0]?.id
      } else {
        return
      }
    } else {
      id = item.children?.[0]?.id
      if (item.children?.[0]?.children?.length) {
        subId = item.children?.[0]?.children[0]?.id
      } else {
        return
      }
    }
    const obj = {}
    if (route.query?.atype) {
      obj.atype = route.query.atype
    } else if (item.query?.atypes?.length) {
      obj.atype = item.query.atypes[0]
    }
    router.replace({
      path: item.routePath,
      query: {
        projectID: projectID.value,
        categoryID: id,
        subCategoryID: subId,
        ...obj,
      },
    })
  } else {
    getSubActive()
  }
}

const gotoPageByCategoryID = (item, subItem) => {
  const params = subItem.atype ? { atype: subItem.atype } : {}
  router.replace({
    path: filterMenuList.value[+defaultActiveMain.value[0] - 1].routePath,
    query: {
      projectID: projectID.value,
      categoryID: item.id,
      subCategoryID: subItem.id,
      ...params,
    },
  })
}

const gotoPageByRoutePath = (item, sub) => {
  if (/^(https:|http:|)\/\//i.test(item.routePath)) {
    const beforeActiveSub = defaultActiveSub.value
    defaultActiveSub.value = sub
    setTimeout(() => {
      nextTick(() => {
        defaultActiveSub.value = beforeActiveSub
        gotoLink(item.routePath)
      })
    }, 0)
  } else {
    gotoLink(item.routePath)
  }
}

const handleClickAddSubMenu = (e) => {
  if (e == 1) {
    formData1.value = {
      id: 0,
      isStandard: 2, // 非标准
      name: '',
      parentID: 0,
      projectID: projectID.value,
      sortWeight: 0,
      type: +atype.value,
    }
    dialogVisible1.value = true
  } else if (e == 2) {
    formData2.value = {
      id: 0,
      isStandard: 2, // 非标准
      name: '',
      parentID: '',
      projectID: projectID.value,
      sortWeight: 0,
      type: 0,
    }
    dialogVisible2.value = true
  }
}

const handleClickCommand = (e) => {
  editMenu(e.menuType, e.operateType, e.rootMenu, e.parentMenu, e.menuData)
}

const handleVisibleChange = (value) => {
  if (!value) {
    if (isClickDropDown.value) return
    downIndex.value = ''
  } else {
    isClickDropDown.value = false
  }
}

const handleClickDown = (index) => {
  isClickDropDown.value = true
  downIndex.value = index
}

const isActive = (item) => {
  return item?.routePath?.includes(route.path) || false
}

const gotoLink = (url) => {
  if (/^(https:|http:|)\/\//i.test(url)) {
    window.open(url, 'blank')
  } else {
    router.push(url)
  }
}

const handleChangeLevel1 = (e) => {
  const atype = level1List.value.find((item) => item.id === e).atype
  formData2.value.type = atype
}

onMounted(() => {
  getList()
  emitter.on('update-category', () => {
    getList()
  })
})

onUnmounted(() => {
  emitter.off('update-category')
})
</script>

<style lang="scss">
.el-dropdown--popper {
  z-index: 1 !important;
}
.layout {
  &.side-spread {
    .leftnav {
      .el-menu-c-left {
        min-width: auto;
        .el-menu-item {
          i {
            margin-right: 0;
          }
          h4 {
            opacity: 0;
            width: 0;
            overflow: hidden;
          }
        }
      }
      .el-menu-c-right {
        width: 0 !important;
        overflow: hidden;
        .logo {
          opacity: 0;
        }
        .el-menu {
          h4 {
            opacity: 0;
            transition: 0.3s linear;
          }
        }
      }
    }
  }
  &.side-spread-sub {
    .leftnav {
      .el-menu-c-right {
        width: 0 !important;
        overflow: hidden;
        .logo {
          opacity: 0;
        }
        .el-menu {
          h4 {
            opacity: 0;
            transition: 0.3s linear;
          }
        }
      }
    }
  }
}

.leftnav {
  position: relative;

  .el-scrollbar {
    height: 100% !important;
    border-right: 0 !important;
  }

  .logo {
    width: 100%;
    height: 60px;
    opacity: 1;
    transition: 0.3s linear;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .el-menu {
    border-right: 0;
    background: none;
    &.el-menu--collapse {
      .el-submenu__popper {
        display: none !important;
      }
      h4 {
        width: 100%;
        opacity: 0;
      }
    }
  }

  .el-menu-c-left {
    position: relative;
    min-width: 92px;
    display: inline-block;
    vertical-align: top;
    background: var(--sidebar-el-color-primary);
    height: 100vh;
    border-right: 0;
    border-top: 0;
    transition: width 0.3s linear;
    z-index: 2;

    .el-menu {
      height: calc(100vh - 120px);
      overflow-y: auto;
      &::-webkit-scrollbar {
        width: 0 !important;
        display: none !important;
      }
    }

    .el-menu-item {
      height: 42px;
      background: var(--sidebar-el-color-primary);
      padding: 0 !important;
      user-select: none;
      &.is-active {
        background: #fff;
        .el-menu-item__title--custom {
          color: var(--el-color-primary);
          font-weight: 600;
          background: #fff;
        }
      }
      .el-menu-item__title--custom {
        display: flex;
        align-items: center;
        justify-content: center;
        flex: 1;
        min-width: 0;
        width: 100%;
        width: 100%;
        height: 42px;
        font-size: 14px;
        color: #fff;
        font-weight: 400;
        padding: 0 20px;
        i {
          line-height: 42px;
          font-weight: bold;
          font-size: 15px;
          margin-right: 8px;
        }
        h4 {
          opacity: 1;
          line-height: 42px;
          transition: 0.3s linear;
        }
      }
    }
  }

  .el-menu-c-right {
    width: 150px;
    display: inline-block;
    vertical-align: top;
    background: #fff;
    height: 100vh;
    overflow-y: auto;
    transition: width 0.3s linear;
    .sub-menu-list {
      height: calc(100vh - 120px);
      overflow-y: auto;
      overflow-x: hidden;
      &::-webkit-scrollbar {
        width: 0 !important;
        display: none !important;
      }
    }
    .el-dropdown-btns {
      text-align: center;
      .el-dropdown-btn {
        margin-top: 10px;
      }
    }
    .logo {
      border-right: 1px solid var(--el-border-color-lighter);
      border-bottom: 1px solid var(--el-border-color-lighter);
    }
    .el-sub-menu {
      background: #fff;

      &.is-opened {
        .el-sub-menu__title {
          .el-icon-arrow {
            transform: rotate(90deg);
            transition: all 0.3 ease-in;
          }
        }
      }

      .el-sub-menu__title {
        opacity: 0.82;
        height: 42px;
        line-height: 42px;
        padding: 0 8px;
        font-size: 14px;
        color: #303133;
        font-weight: 400;
        text-overflow: ellipsis;
        overflow: hidden;
        white-space: nowrap;
        .sandian-down-btn {
          display: none;
          &.sandian-down-btn--active {
            display: block !important;
            color: var(--el-menu-hover-text-color);
          }
        }
        h4 {
          flex: 1;
          min-width: 0;
          font-weight: 600;
          text-overflow: ellipsis;
          overflow: hidden;
          white-space: nowrap;
          opacity: 1;
          transition: 0.3 linear;
        }
        &:hover {
          background: none !important;
          h4 {
            .h4-nostandard {
              width: 94px;
              min-width: 94px;
            }
          }
          .el-icon-edit {
            display: inline-block;
          }
          .sandian-down-btn {
            display: block;
          }
        }
        .el-icon-arrow {
          margin-right: 2px;
          width: auto;
        }
        .el-icon-edit {
          display: none;
          width: auto;
        }
        .el-sub-menu__icon-arrow {
          display: none;
        }
      }
      .el-menu {
        .el-menu-item {
          height: 42px;
          line-height: 42px;
          padding: 0;
          user-select: none;
          &.is-active {
            color: var(--el-menu-hover-text-color);
            h4 {
              color: var(--el-menu-hover-text-color);
            }
          }
          .sandian-down-btn {
            display: none;
            &.sandian-down-btn--active {
              display: block !important;
              color: var(--el-menu-hover-text-color);
            }
          }
          &:hover {
            background: none;
            color: var(--el-menu-hover-text-color);
            .el-icon-edit {
              display: inline-block;
            }
            h4 {
              max-width: 100%;
              color: currentColor;
              color: var(--el-menu-hover-text-color);
            }
            .sandian-down-btn {
              display: block;
            }
          }
          h4 {
            width: 100%;
            padding-left: 22px;
            color: #606266;
            text-overflow: ellipsis;
            overflow: hidden;
            white-space: nowrap;
            opacity: 1;
            transition: 0.3 linear;
          }
          .el-icon-edit {
            display: none;
            width: auto;
          }
        }
      }
    }
  }
}

.el-menu--vertical {
  &.el-menu--popup-container {
    .el-menu--popup {
      .el-menu-item {
        height: 42px;
        line-height: 42px;
      }
    }
  }
}
</style>
