<template>
  <div class="editMenu" v-loading="navloading" :style="{ top: editMenuTop }">
    <ul v-if="isFile">
      <li v-if="commonJs._point('BI报表_文件夹_编辑')" @click="changeName"><i class="iconfont iconpeizhibeifen"></i>编辑文件夹</li>
      <li v-if="commonJs._point('BI报表_文件夹_删除')" @click="delFile(clickNode)"><i class="iconfont iconshanchu"></i>删除文件夹</li>
      <li v-if="commonJs._point('DS_F0001')" @click="lockpage('file', clickNode)">
        <i :class="clickNode.isLocked ? 'el-icon-unlock' : 'iconfont iconsuoding'"></i>{{ clickNode.isLocked ? '解锁文件夹' : '锁定文件夹' }}
      </li>
    </ul>
    <ul v-else>
      <!-- <li v-if="clickNode.pageType === 0 && commonJs._point('BI报表_仪盘表_添加卡片')" @click="addCard">
        <el-icon><CirclePlus /></el-icon>添加卡片
      </li> -->
      <template v-if="clickNode.pageType === 2">
        <li v-if="commonJs._point('DS_F0008')" @click="changeName"><i class="iconfont iconpeizhibeifen"></i>编辑页面</li>
        <li v-if="commonJs._point('DS_F0009')" @click="delDashboard(clickNode)"><i class="iconfont iconshanchu"></i>删除页面</li>
        <li v-if="commonJs._point('DS_F0010')" @click="lockpage('page', clickNode)">
          <i :class="clickNode.isLocked ? 'iconfont icondujiayuniconzhenggao-' : 'iconfont iconsuoding'"></i>{{ clickNode.isLocked ? '解锁页面' : '锁定页面' }}
        </li>
      </template>
      <template v-else>
        <li v-if="clickNode.pageType !== 2 && commonJs._point('BI报表_仪盘表_配置')" @click="changeName"><i class="iconfont iconpeizhibeifen"></i>编辑页面</li>
        <li v-if="clickNode.pageType !== 2 && commonJs._point('BI报表_仪盘表_删除')" @click="delDashboard(clickNode)">
          <i class="iconfont iconshanchu"></i>删除页面
        </li>
        <li v-if="commonJs._point('DS_F0002')" @click="lockpage('page', clickNode)">
          <i :class="clickNode.isLocked ? 'iconfont icondujiayuniconzhenggao-' : 'iconfont iconsuoding'"></i>{{ clickNode.isLocked ? '解锁页面' : '锁定页面' }}
        </li>
        <li v-if="commonJs._point('BI_F0100')" @click="setBookmarkLockStatus(clickNode, true)"><i class="iconfont iconsuoding"></i>锁定页面卡片</li>
        <li v-if="commonJs._point('BI_F0100')" @click="setBookmarkLockStatus(clickNode, false)">
          <i class="iconfont icondujiayuniconzhenggao-"></i>解锁页面卡片
        </li>
      </template>
    </ul>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import bus from '@/plugin/bus'
import BI_config from '@/utils/config'
import commonJs from '@/script/common'
import { deleteDashboard, deleteFolder, unlockFolder, lockFolder, lockDashboard, unlockDashboard, setDashboardBookmarkLockStatus } from '@/api/biapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const router = useRouter()
const route = useRoute()

const projectID = route.query.projectID
const dashboards = computed(() => globalStore.dashboards)

const props = defineProps<{
  propsRightInfo?: any
}>()
const emit = defineEmits(['edit'])
const { editMenuTop, isFile, isLinks, clickNode } = props.propsRightInfo

const navloading = ref(false)
const changeName = () => {
  if (clickNode.isLocked) {
    let text = isFile ? '文件夹' : '页面'
    ElMessageBox.alert(`该${text}已被锁定, 不允许当前操作~`, '提示', {
      confirmButtonText: '我知道了',
      type: 'warning',
      customClass: 'theme_message',
    })
    return
  }
  emit('edit')
}
const delFile = (clickNode) => {
  if (clickNode.isLocked) {
    ElMessageBox.alert(`该文件夹已被锁定，不允许当前操作~`, '提示', {
      confirmButtonText: '我知道了',
      type: 'warning',
      customClass: 'theme_message',
    })
    return
  }

  ElMessageBox.confirm('删除该文件夹, 是否继续?', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    closeOnClickModal: false,
    customClass: 'theme_message',
  })
    .then(() => {
      navloading.value = true
      deleteFolder(clickNode.id).then(
        () => {
          ElMessage.success('删除成功!')
          bus.emit('update-menu')
          navloading.value = false
        },
        (e) => {
          navloading.value = false
        },
      )
    })
    .catch(() => {})
}

const delDashboard = (clickNode) => {
  if (clickNode.isLocked) {
    ElMessageBox.alert(`该页面已被锁定，不允许当前操作~`, '提示', {
      confirmButtonText: '我知道了',
      type: 'warning',
      customClass: 'theme_message',
    })
    return
  }

  ElMessageBox.confirm('删除该页面, 是否继续?', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    closeOnClickModal: false,
    customClass: 'theme_message',
  })
    .then(() => {
      deleteDashboard(clickNode.id).then(
        () => {
          ElMessage.success('删除成功!')
          const dashboardID = route.query.dashboardID || route.hash.split('#/')[1]
          if (Number(dashboardID) === clickNode.id) {
            bus.emit('update-menu')
          } else {
            bus.emit('update-menu')
          }
        },
        (e) => {},
      )
    })
    .catch(() => {})
}
const lockpage = (isFile, clickNode) => {
  //锁定页面或者文件夹
  if (isFile == 'file') {
    let id = {
      folderID: clickNode.id,
    }
    if (clickNode.isLocked) {
      unlockFolder(id).then(() => {
        clickNode.isLocked = false
        ElMessage.success('解锁文件夹成功!')
      })
    } else {
      lockFolder(id).then(() => {
        clickNode.isLocked = true
        ElMessage.success('锁定文件夹成功!')
      })
    }
  } else {
    let id = {
      dashboardID: clickNode.id,
    }
    if (clickNode.isLocked) {
      unlockDashboard(id).then(() => {
        clickNode.isLocked = false
        ElMessage.success('解锁页面成功!')
      })
    } else {
      lockDashboard(id).then(() => {
        clickNode.isLocked = true
        ElMessage.success('锁定页面成功!')
      })
    }
  }
}

const setBookmarkLockStatus = async (clickNode, isLocked) => {
  await setDashboardBookmarkLockStatus({ dashboardID: clickNode.id, isLocked })
  let message = isLocked ? '页面卡片锁定成功!' : '页面卡片解锁成功!'
  ElMessage.success(message)
}

onMounted(() => {})
</script>

<style lang="scss" scoped>
.editMenu {
  position: absolute;
  left: 120px;
  width: 126px;
  padding: 10px;
  z-index: 9;
  border-radius: 6px;
  @include theme_bg1($theme-light);
  border: 1px solid rgba(0, 0, 0, 0.05);
  box-shadow: 0 0 8px 0 rgba(136, 152, 170, 0.15);
  ul {
    li {
      font-size: 14px;
      @include theme_color2($theme-light);
      cursor: pointer;
      line-height: 24px;
      display: flex;
      align-items: center;
      i {
        color: #adb5bd;
        font-size: 12px;
        margin-right: 5px;
      }
      .el-icon {
        font-size: 14px;
        margin-left: -1px;
      }
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
