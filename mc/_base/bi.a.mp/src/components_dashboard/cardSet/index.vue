<template>
  <div class="grid-item-set">
    <i
      v-if="location !== 'FilterBar' && propitem.category == 'complexreport'"
      class="iconfont-btn iconfont iconquanping"
      style="font-size: 14px; margin-right: 5px"
      @click="fullScreen"
    ></i>
    <i v-if="location !== 'FilterBar'" class="iconfont-btn iconfont iconsandian-down-copy" @click="clickBtn" ref="eleBtnRef"></i>
    <i
      v-if="location && location == 'FilterBar'"
      class="iconfont-btn iconfont iconsandian-down-copy"
      style="font-size: 20px"
      @click="clickBtn"
      ref="eleBtnRef"
    ></i>
    <ul class="hoverul" v-if="activeid == propitem.id && !isHideSet">
      <template v-for="(item, index) in setList">
        <li
          class="item"
          v-if="(!item.usage || item.usage.includes(propitem.category)) && (!item.point || commonJs._point(item.point))"
          :key="index"
          @click="clickItem(item)"
        >
          <i class="iconfont" :class="item.icon"></i>
          <span>{{ item.name }}</span>
        </li>
      </template>
      <div class="width-set" :class="{ left: widthSetInLeft }" v-if="activeid == propitem.id && isShowWidthSet">
        <div style="flex-shrink: 0; margin-right: 10px">显示宽度</div>
        <el-input
          v-model="widthNum"
          type="number"
          :min="widthPlaceholder == '最小宽度150' ? 150 : 250"
          :placeholder="widthPlaceholder"
          @change="widthSetChange"
        />
      </div>
    </ul>
  </div>

  <!-- 筛选器/文本 -->
  <addEditEleDrawer v-if="drawer" :propsitem="eleitem" @updatebookmark="updatebookmark" @close="close" />
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import addEditEleDrawer from '../pageElements/addEditEleDrawer.vue'
import { pageEleItemSets, pageEleToolSets } from '@/jsondatas/cnChartData'
import { removeBookmark, putBookmark, postBookmark } from '@/api/biapi'
import commonJs from '@/script/common'
const router = useRouter()
const route = useRoute()
const dashboardID = route.query.dashboardID
const widthNum = ref('')
const isShowWidthSet = ref(false)
const widthSetInLeft = ref(false)
const eleBtnRef = ref(null)
/**
 * 设置：
 *
 */

const props = defineProps<{
  propitem?: any
  propactiveid?: any
}>()
const emit = defineEmits(['change-set', 'activebtn', 'delete', 'updatebookmark', 'copybookmark', 'refreshbookmark', 'widthChange', 'moveFilter', 'exportItem'])

const location = props.propitem.definition.settings.elementSet.location
const activeid = computed(() => props.propactiveid)
const setList = ref([])
const widthPlaceholder = ref('最小宽度150')
const drawer = ref(false)
const isHideSet = ref(false)
const eleitem = ref()

const widthSetChange = (val: any) => {
  if (!val) return
  isHideSet.value = true
  const content = props.propitem.definition.settings.elementSet.content
  content.filterConfig.filterWidth = val
  const definition = {
    parameter: {},
    settings: {
      elementSet: JSON.stringify({ content: props.propitem.definition.settings.elementSet.content, location: content.location }),
    },
  }
  let param = {
    id: props.propitem.id,
    category: props.propitem.category,
    definition,
    dashboardIDs: [dashboardID],
  }
  putBookmark(param).then((v) => {
    ElMessage.success('更新成功')
    emit('widthChange', val)
    hideWidthSet()
    widthNum.value = ''
    isHideSet.value = false
  })
}
const hideWidthSet = () => {
  isShowWidthSet.value = false
}

const clickBtn = () => {
  const rect = eleBtnRef.value.getBoundingClientRect()
  const settings = props.propitem.definition.settings
  widthSetInLeft.value = document.body.clientWidth - rect.x < 270
  hideWidthSet()
  setList.value = settings.elementSet?.location == 'FilterBar' ? JSON.parse(JSON.stringify(pageEleToolSets)) : JSON.parse(JSON.stringify(pageEleItemSets))
  if (settings.elementSet?.location == 'FilterBar') {
    const content = settings.elementSet.content
    if (content.filterType == 'select' && content.filterConfig.dispalyType != '0') {
      const findidx = setList.value.findIndex((f) => f.type == 'changewidth')
      if (findidx > -1) {
        setList.value.splice(findidx, 1)
      }
    }
  }
  emit('activebtn')
}
const fullScreen = () => {
  emit('change-set', { type: 'fullscreen' })
}

/*------------------------------------ 设置操作 start --------------------------------------------*/
const clickItem = (item: any) => {
  const propitem = props.propitem
  switch (item.type) {
    case 'edit':
      editSet(item, propitem, item.type)
      break
    case 'linkage':
      editSet(item, propitem, item.type)
      break
    case 'refresh':
      refreshSet(item, propitem)
      break
    case 'export':
      exportSet(item, propitem)
      break
    case 'copy':
      copySet(item, propitem)
      break
    case 'mototool':
      moveFilter('FilterBar', propitem)
      break
    case 'delete':
      deleteSet(item, propitem)
      break
    case 'lock':
      lockSet(item, propitem)
      break
    case 'changewidth':
      changeWidthSet(item, propitem)
      break
    case 'motopage':
      moveFilter('Dashboard', propitem)
      break
  }
}
const editSet = (item, propitem, editType) => {
  if (propitem.category == 'complexreport') {
    router.push({
      path: `/analysis/complexreport`,
      query: { ...route.query, bookmarkID: propitem.id },
    })
  } else {
    if (['text', 'filter'].includes(propitem.category)) {
      eleitem.value = {
        id: propitem.id,
        name: propitem.name,
        type: propitem.category,
        editType: editType,
        elementSet: propitem.definition.settings.elementSet,
      }
    }
    drawer.value = true
  }
}
const refreshSet = (item, propitem) => {
  emit('refreshbookmark')
}
const exportSet = (item, propitem) => {
  emit('exportItem')
}
const copySet = (item, propitem) => {
  let param = {
    nameCN: propitem.name + '_副本',
    category: 'complexreport',
    definition: propitem.definition,
    dashboardIDs: [dashboardID],
  }
  ElMessageBox.confirm('创建副本, 是否继续?', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    closeOnClickModal: false,
    customClass: 'theme_message',
  })
    .then(() => {
      postBookmark(param).then((v) => {
        ElMessage.success('创建副本成功')
        emit('copybookmark')
      })
    })
    .catch(() => {})
}
const changeWidthSet = (item, propitem) => {
  const content = propitem.definition.settings.elementSet.content
  widthPlaceholder.value = content.filterType == 'date' ? '最小宽度250' : '最小宽度150'
  isShowWidthSet.value = true
}
const deleteSet = (item, propitem) => {
  let tempName = ''
  switch (propitem.category) {
    case 'text':
      tempName = '文本'
      break
    case 'filter':
      tempName = '筛选器'
      break
    case 'complexreport':
      tempName = '报表'
      break
  }
  isHideSet.value = true
  ElMessageBox.confirm(`即将删除当前${tempName}, 是否继续?`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    closeOnClickModal: false,
    customClass: 'theme_message',
  })
    .then(() => {
      isHideSet.value = false
      const param = {
        dashboardID: dashboardID,
        bookmarkID: props.propitem.id,
      }
      removeBookmark(param).then(
        () => {
          ElMessage.success('删除成功!')
          emit('delete')
        },
        (e) => {},
      )
    })
    .catch(() => {
      isHideSet.value = false
    })
}
const moveFilter = (location: string, propitem: any) => {
  isHideSet.value = true
  propitem.definition.settings.elementSet.content.location = location
  const definition = {
    parameter: {},
    settings: {
      elementSet: JSON.stringify({ content: propitem.definition.settings.elementSet.content, location: location }),
    },
  }
  let param = {
    id: propitem.id,
    category: propitem.category,
    definition,
    dashboardIDs: [dashboardID],
  }
  putBookmark(param).then((v) => {
    ElMessage.success('更新成功')
    isHideSet.value = false
    emit('moveFilter')
  })
}
const lockSet = (item, propitem) => {}
/*------------------------------------ 设置操作 end --------------------------------------------*/

const updatebookmark = (item) => {
  emit('updatebookmark', item)
}
const close = () => {
  drawer.value = false
}

onMounted(() => {})
</script>

<style lang="scss" scoped>
.grid-item-set {
  height: 22px;
  margin: 0 0 0 5px;
  position: reactive;
  user-select: none;
  display: flex;
  .item {
    cursor: pointer;
    font-size: 12px;
    line-height: 26px;
    text-align: left;
    &:hover {
      @include high_color1($highcolor-cheng);
    }
    i {
      margin-right: 5px;
      font-size: 12px;
      color: #adb5bd;
    }
  }
}
.hoverul {
  position: absolute;
  z-index: 223;
  top: 23px;
  right: 0;
  width: 125px;
  @include theme_bg1($theme-light);
  @include theme_color2($highcolor-cheng);
  box-shadow: 0 0 15px 0 rgba(136, 152, 170, 0.15);
  border-radius: 6px;
  padding: 10px 0 10px 15px;
}
.iconfont-btn {
  cursor: pointer;
  font-size: 20px;
}
.width-set {
  width: 230px;
  display: flex;
  position: absolute;
  align-items: center;
  z-index: 223;
  top: 48px;
  left: 125px;
  @include theme_bg1($theme-light);
  box-shadow: 0 0 15px 0 rgba(136, 152, 170, 0.15);
  border-radius: 6px;
  padding: 10px;
  &.left {
    left: -230px;
  }
}
</style>
