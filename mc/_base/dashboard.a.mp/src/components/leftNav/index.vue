<template>
  <div class="leftTree" v-loading="navloading" element-loading-background="rgba(0, 0, 0, 0.6)">
    <div class="tree" v-if="leftNav.length == 0">
      <div class="tree-box">
        <myScroll>
          <el-tree
            ref="treeList"
            v-if="leftMenu"
            :data="leftMenu"
            node-key="id"
            icon-class=""
            :default-expanded-keys="expandedid"
            :current-node-key="currentid"
            @node-drag-start="handleDragStart"
            @node-drag-enter="handleDragEnter"
            @node-drag-leave="handleDragLeave"
            @node-drag-over="handleDragOver"
            @node-drag-end="handleDragEnd"
            @node-drop="handleDrop"
            @node-click="debounce"
            @node-contextmenu="nodecontextmenu"
            draggable
            :allow-drop="allowDrop"
            :allow-drag="allowDrag"
            :props="defaultProps"
          >
            <span
              class="slottree"
              slot-scope="{ node, data }"
              :class="{ notfolder: data.nodeType !== 'Folder', currentid: data.id == currentid && data.nodeType === 'Page' }"
            >
              <i :class="data.nodeType === 'Folder' ? 'el-icon-caret-right' : ''"></i
              ><span v-if="data.isOutsideUrl" @click="tourl(data, data.url)">{{ node.label }}</span
              ><span v-if="!data.isOutsideUrl">{{ node.label }}</span>
            </span>
          </el-tree>
        </myScroll>
        <div class="editMenu" v-if="openeditMenu" :style="{ top: editMenuTop }">
          <ul v-if="isFile">
            <li v-if="['Owner', 'Maintainer'].includes(clickNode.folderRole)" @click="changeName"><i class="iconfont iconpeizhibeifen"></i>编辑文件夹</li>
            <li v-if="['Owner'].includes(clickNode.folderRole)" @click="delFile(clickNode)"><i class="iconfont iconshanchu"></i>删除文件夹</li>
            <li v-if="['Owner'].includes(clickNode.folderRole)" @click="lockpage('file', clickNode)">
              <i :class="clickNode.isLocked ? 'el-icon-unlock' : 'iconfont iconsuoding'"></i>{{ clickNode.isLocked ? '解锁文件夹' : '锁定文件夹' }}
            </li>
            <li v-if="clickNode.folderRole" @click="batchAuth(clickNode)"><i class="iconfont iconfenghuangxiangmutubiao_quanxian"></i>批量授权</li>
          </ul>
          <ul v-else-if="clickNode.pageType == 2">
            <li v-if="['Owner', 'Maintainer'].includes(clickNode.pageRole)" @click="changeName"><i class="iconfont iconpeizhibeifen"></i>编辑页面</li>
            <li v-if="['Owner'].includes(clickNode.pageRole)" @click="delDashboard(clickNode)"><i class="iconfont iconshanchu"></i>删除页面</li>
            <li v-if="['Owner'].includes(clickNode.pageRole)" @click="lockpage('page', clickNode)">
              <i class="iconfont iconsuoding"></i>{{ clickNode.isLocked ? '解锁页面' : '锁定页面' }}
            </li>
            <li v-if="['Owner', 'Maintainer'].includes(clickNode.folderRole)" @click="moveCard(clickNode)"><i class="iconfont iconyidong"></i>移动到</li>
            <li @click="batchAuth(clickNode)"><i class="iconfont iconfenghuangxiangmutubiao_quanxian"></i>权限管理</li>
          </ul>
          <ul v-else>
            <li v-if="['Owner', 'Maintainer'].includes(clickNode.pageRole)" @click="addCard"><i class="el-icon-circle-plus"></i>添加卡片</li>
            <li v-if="['Owner', 'Maintainer'].includes(clickNode.pageRole)" @click="changeName"><i class="iconfont iconpeizhibeifen"></i>编辑页面</li>
            <li v-if="['Owner'].includes(clickNode.pageRole)" @click="delDashboard(clickNode)"><i class="iconfont iconshanchu"></i>删除页面</li>
            <li v-if="['Owner'].includes(clickNode.pageRole)" @click="lockpage('page', clickNode)">
              <i :class="clickNode.isLocked ? 'el-icon-unlock' : 'iconfont iconsuoding'"></i>{{ clickNode.isLocked ? '解锁页面' : '锁定页面' }}
            </li>
            <li v-if="['Owner'].includes(clickNode.pageRole)" @click="setBookmarkLockStatus(clickNode, true)">
              <i class="iconfont iconsuoding"></i>锁定页面卡片
            </li>
            <li v-if="['Owner'].includes(clickNode.pageRole)" @click="setBookmarkLockStatus(clickNode, false)"><i class="el-icon-unlock"></i>解锁页面卡片</li>
            <li v-if="['Owner', 'Maintainer'].includes(clickNode.folderRole)" @click="moveCard(clickNode)"><i class="iconfont iconyidong"></i>移动到</li>
            <li @click="batchAuth(clickNode)"><i class="iconfont iconfenghuangxiangmutubiao_quanxian"></i>权限管理</li>
          </ul>
        </div>
        <div
          class="addbtn dis_flex_center"
          v-if="$commonJs._point('BI报表_文件夹_新建') || $commonJs._point('BI报表_仪盘表_新建') || $commonJs._point('DS_F0007')"
        >
          <el-dropdown szie="mini" placement="right" trigger="click" @command="openAdd">
            <span class="el-dropdown-link">+添加</span>
            <el-dropdown-menu class="thmemRightMenu" slot="dropdown">
              <el-dropdown-item v-if="$commonJs._point('BI报表_文件夹_新建')" icon="el-icon-circle-plus" command="file">添加文件夹</el-dropdown-item>
              <el-dropdown-item v-if="$commonJs._point('BI报表_仪盘表_新建') || $commonJs._point('DS_F0007')" icon="el-icon-circle-plus" command="dashboard">
                添加页面
              </el-dropdown-item>
            </el-dropdown-menu>
          </el-dropdown>
        </div>
      </div>
    </div>
    <div v-if="leftNav.length > 0">
      <ul>
        <li v-for="(item, index) in leftNav" :key="index">{{ item.title }}</li>
      </ul>
    </div>

    <el-dialog
      v-if="addvisible"
      class="choiceCardDialog thmemBottomMenu"
      title="选择分析模型"
      :visible.sync="addvisible"
      width="700px"
      :close-on-click-modal="false"
      :append-to-body="true"
      @close="cancel"
      element-loading-background="rgba(0, 0, 0, 0.6)"
    >
      <div class="dialog-body">
        <el-radio-group class="analysisRadio" v-model="analysisRadio">
          <div class="radio-item" v-for="list in analysisList" :key="list.category">
            <el-radio :label="list.category"
              >{{ list.name }} <i v-if="list.category === 'advance'" class="wenhao iconfont iconwenhao4 "><span>即原来的高级分析</span></i></el-radio
            >
            <span class="radio-tips">{{ list.content }}</span>
          </div>
        </el-radio-group>
        <div class="choiceBtn" @click="choiceCard">从已有卡片中选择 >></div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="cancel">取 消</el-button>
        <el-button type="primary" size="small" @click="next">下一步</el-button>
      </div>
    </el-dialog>
    <add-card-dialog
      ref="addcardref"
      :key="addcardkey"
      v-if="clickNode && clickNode.nodeType !== 'Folder' && openCard"
      :openCard="openCard"
      :cardData="cardData"
      :clickNode="clickNode"
      @savecard="savecard"
    ></add-card-dialog>
    <add-file
      v-if="dialogfile"
      :isAdd="isAdd"
      :isFile="isFile"
      :dialogfile="dialogfile"
      :clickNode="clickNode"
      @fileDialogClose="fileDialogClose"
      @changeMenu="changeMenu"
    />
    <!-- 批量授权 权限管理 -->
    <batch-auth-dialog
      v-if="dialogbatchauth"
      :isFile="isFile"
      :dialogfile="dialogbatchauth"
      :clickNode="clickNode"
      @batchAuthDialogClose="batchAuthDialogClose"
      @changeMenu="changeMenu"
    />
    <!-- 移动到 -->
    <move-card-dialog
      v-if="dialogmovecard"
      :dialogfile="dialogmovecard"
      :dashboard="dashboard"
      :clickNode="clickNode"
      @fileDialogClose="fileDialogClose"
      @changeMenu="changeMenu"
    />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { analysisData } from '@/datajs/static.js'
import addCardDialog from '@/components/leftNav/addCardDialog.vue'
import addFile from '@/components/leftNav/addFile.vue'
import batchAuthDialog from '@/components/leftNav/batchAuthDialog.vue'
import moveCardDialog from '@/components/leftNav/moveCardDialog.vue'
import { unlockDashboard, lockDashboard, lockFolder, unlockFolder, setDashboardBookmarkLockStatus } from '@/api/apiV2_dashboard'
import { getMenuV3Load, deleteDashboard, RectifyOrder, deleteFolder, getBookmarkTab } from '@/api/apiV2_dashboard'

import BI_config from '@/utils/config'

// 先判断 新增 / 编辑  再判断 ==》 文件夹 / 页面

export default {
  props: ['dashboard', 'addDashboard'],
  components: { addCardDialog, addFile, batchAuthDialog, moveCardDialog },
  data() {
    return {
      leftMenu: '',
      navloading: false,
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      expandedid: [],
      currentid: '',

      openeditMenu: false,
      editMenuTop: '',
      currentFilder: null,

      addvisible: false,
      analysisRadio: 'behavior',
      analysisList: [],
      isAdd: false,
      isFile: false,
      isLinks: false,
      clickNode: '', // 编辑节点

      addcardkey: 0,
      openCard: false,
      cardData: [],

      dialogfile: false,
      dashboardID: this.$route.hash.replace('#/', '').split('?')[0],

      dialogbatchauth: false,

      dialogmovecard: false,

      debounce: t => this.$commonJs2.debounce(this.handleClick(t), 1000),
      isClick: false,
    }
  },
  computed: {
    ...mapState({
      leftNav: state => state.leftNav,
      projectID: state => state.projectID,
      basicInfo: state => state.basicInfo,
    }),
  },
  watch: {
    'dashboard.length': function() {
      this.init()
      if (this.dashboard.length > 0) {
        this.leftMenu = this.updateMenuParticipators(this.dashboard)
        let expandeds = this.dashboard.filter(x => {
          if (this.currentid) {
            let filters = x.children.filter(c => {
              return c.id == this.currentid
            })
            return x.id === this.currentid || (filters && filters.length > 0)
          } else {
            return (x.children && x.children.length > 0) || x.nodeType === 'Page'
          }
        })
        if (expandeds.length > 0) {
          this.expandedid.push(expandeds[0].id)
        }
        this.$nextTick(function() {
          this.$refs.treeList.setCurrentKey(this.currentid)
        })
      }
    },
    '$route.hash': function() {
      this.dashboardID = this.$route.query.dashboardID || this.$route.hash.replace('#/', '').split('?')[0]
      this.setStroePageRole(this.leftMenu)
      if (this.isClick) return
      //路由变化 渲染新的页面
      this.expandedid = []
      const dashboardID = this.$route.query.dashboardID || this.$route.hash.replace('#/', '').split('?')[0]
      let cur_menu = ''
      this.leftMenu.forEach(x => {
        if (x.nodeType === 'Folder' && x.children) {
          let menu = x.children.find(c => {
            return c.id == dashboardID
          })
          if (menu) {
            cur_menu = menu
            this.expandedid.push(x.id)
          }
        } else {
          if (x.id == dashboardID) {
            cur_menu = x
            this.expandedid.push(x.id)
          }
        }
      })
      if (cur_menu) {
        this.debounce(cur_menu)
      }
    },
  },
  created() {
    this.analysisList = analysisData.filter(x => this.$commonJs._point(x.code))
    this.currentid = this.$route.hash.replace('#/', '').split('?')[0]
  },
  methods: {
    handleDragStart() {}, //node, ev
    handleDragEnter(draggingNode, dropNode, ev) {
      //draggingNode, dropNode, ev
      // console.log('tree drag enter: ', dropNode)
    },
    handleDragLeave(draggingNode, dropNode, ev) {
      //draggingNode, dropNode, ev
      // console.log('tree drag leave: ', dropNode)
    },
    handleDragOver() {
      //draggingNode, dropNode, ev
      // console.log('tree drag enter: ', dropNode)
    },
    handleDragEnd() {
      //draggingNode, dropNode, dropType, ev
      let param = {
        projectID: this.projectID,
      }
      RectifyOrder(param, this.leftMenu).then(() => {
        // console.log('RectifyOrder', v)
      })
    },
    handleDrop() {
      //draggingNode, dropNode, dropType, ev
    },
    //右键
    // nodecontextmenu(event, dropNode, dropType, ev) {
    nodecontextmenu(event, dropNode) {
      if (this.isFile && !['Owner', 'Maintainer'].includes(dropNode.folderRole) && !(dropNode.isLockedclickNode && dropNode.isLockedclickNode.folderRole)) {
        return
      }
      if (
        !(
          this.$commonJs._point('BI报表_文件夹_编辑') ||
          this.$commonJs._point('BI报表_文件夹_删除') ||
          this.$commonJs._point('DS_F0001') ||
          this.$commonJs._point('DS_F0008') ||
          this.$commonJs._point('DS_F009') ||
          this.$commonJs._point('DS_F0010') ||
          this.$commonJs._point('BI报表_仪盘表_添加卡片') ||
          this.$commonJs._point('BI报表_仪盘表_配置') ||
          this.$commonJs._point('BI报表_仪盘表_删除') ||
          this.$commonJs._point('DS_F0002') ||
          this.$commonJs._point('BI_F0100')
        )
      ) {
        return
      }
      this.openeditMenu = true
      this.editMenuTop = event.clientY - 40 + 'px'
      this.clickNode = dropNode
      if (dropNode.nodeType === 'Folder') {
        this.isFile = true
      } else {
        this.isFile = false
      }

      if (dropNode.isOutsideUrl) {
        this.isLinks = true
      } else {
        this.isLinks = false
      }
    },
    changeName() {
      if (this.clickNode.isLocked) {
        let text = this.isFile ? '文件夹' : '页面'
        this.$alert(`该${text}已被锁定, 不允许当前操作~`, '提示', {
          confirmButtonText: '我知道了',
          type: 'warning',
          customClass: 'theme_message',
        })
        return
      }
      this.isAdd = false
      this.dialogfile = true
    },
    cancel() {
      this.addvisible = false
    },
    next() {
      let path = this.analysisRadio + '/' + this.projectID + '?dashboardID=' + this.clickNode.id + '&projectID=' + this.projectID
      let url = BI_config.analysisUrl + BI_config.analysisProxy + '/' + path
      window.location.href = url
    },
    delFile(clickNode) {
      if (this.clickNode.isLocked) {
        let text = this.isFile ? '文件夹' : '页面'
        this.$alert(`该${text}已被锁定, 不允许当前操作~`, '提示', {
          confirmButtonText: '我知道了',
          type: 'warning',
          customClass: 'theme_message',
        })
        return
      }

      this.$confirm('删除该文件夹, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
        closeOnClickModal: false,
        customClass: 'theme_message',
      })
        .then(() => {
          this.navloading = true
          deleteFolder(this.clickNode.id).then(
            () => {
              this.$message({
                type: 'success',
                message: '删除成功!',
              })
              this.openeditMenu = false
              const idList = this.leftMenu.map(x => {
                return x.id
              })
              const nodeIndex = idList.indexOf(clickNode.id)
              this.leftMenu.splice(nodeIndex, 1)
              this.navloading = false
              window.location.reload()
            },
            e => {
              this.openeditMenu = false
              this.navloading = false
            }
          )
        })
        .catch(() => {})
    },
    addCard() {
      if (this.clickNode.isLocked) {
        this.$alert(`该页面已被锁定，不允许当前操作~`, '提示', {
          confirmButtonText: '我知道了',
          type: 'warning',
          customClass: 'theme_message',
        })
        return
      }
      this.addvisible = true
      // this.openCard = true
    },
    choiceCard() {
      this.openCard = true
    },
    delDashboard(clickNode) {
      if (this.clickNode.isLocked) {
        this.$alert(`该页面已被锁定，不允许当前操作~`, '提示', {
          confirmButtonText: '我知道了',
          type: 'warning',
          customClass: 'theme_message',
        })
        return
      }

      this.$confirm(`删除 ${clickNode.name} 页面, 是否继续?`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
        closeOnClickModal: false,
        customClass: 'theme_message',
      })
        .then(() => {
          this.navloading = true
          deleteDashboard(this.clickNode.id).then(
            () => {
              this.$message({
                type: 'success',
                message: '删除成功!',
              })
              const dashboardID = this.$route.query.dashboardID || this.$route.hash.split('#/')[1]
              if (Number(dashboardID) === this.clickNode.id) {
                this.$router.push({ path: this.$route.path })
                window.location.reload()
              } else {
                this.leftMenu.forEach((x, xi) => {
                  if (x.nodeType === 'Folder') {
                    x.children.forEach((c, ci) => {
                      if (c.id == clickNode.id) {
                        this.leftMenu[xi].children.splice(ci, 1)
                      }
                    })
                  } else {
                    if (x.id == clickNode.id) {
                      this.leftMenu.splice(xi, 1)
                    }
                  }
                })
                this.navloading = false
              }
            },
            e => {
              this.navloading = false
            }
          )
        })
        .catch(() => {})
    },
    allowDrop(draggingNode, dropNode, type) {
      // 兼容处理：确保draggingNode.parent.data.children存在
      const ids = draggingNode.parent?.data?.children?.map(x => x.id) || []
      if (ids.length > 0 && ![...ids, draggingNode.data.id].includes(dropNode.data.id)) {
        return false
      }
      if (dropNode.data.nodeType === 'Folder' || draggingNode.data.nodeType === 'Page') {
        if (draggingNode.data.nodeType === 'Folder' || dropNode.data.nodeType === 'Page') {
          return type !== 'inner'
        } else {
          return true
        }
      }
    },
    allowDrag(draggingNode) {
      return ['Owner', 'Maintainer'].includes(draggingNode.data.folderRole)
    },
    handleClick(e) {
      if (e.nodeType === 'Folder') {
        // this.$refs.tree.setCheckedNodes([e])
      } else if (e.isOutsideUrl) {
        if (this.isClick) return
        this.isClick = true
        setTimeout(() => {
          this.isClick = false
        }, 500)
        const url = this.$router.resolve({ name: e.pageHref })
        window.open(url.location.name, '_blank')
      } else {
        this.isClick = true
        setTimeout(() => {
          this.isClick = false
        }, 500)
        this.$store.commit('setdashboardHash', e.id)
        this.currentid = e.id
        if (e.pageType == 2) {
          const url = `${BI_config.analysisUrl}/a/bi/dashboard?dashboardID=${e.id}&projectID=${this.projectID}`
          window.location.href = url
        } else {
          this.$router.push({ path: this.$route.path + '#/' + e.id, query: this.$route.query })
        }
      }
    },
    openAdd(command) {
      this.isAdd = true
      this.dialogfile = true
      if (command == 'file') {
        this.addFileType = true
        this.isFile = true
      } else {
        this.addFileType = false
        this.isFile = false
      }
    },
    fileDialogClose() {
      this.dialogfile = false
      this.dialogmovecard = false
      this.dialogbatchauth = false
    },
    changeMenu() {
      this.dialogfile = false
      this.dialogmovecard = false
      this.dialogbatchauth = false

      this.updataMenu()
    },
    lockpage(isFile, clickNode) {
      //锁定页面或者文件夹
      if (isFile == 'file') {
        let id = {
          folderID: this.clickNode.id,
        }
        if (this.clickNode.isLocked) {
          unlockFolder(id).then(() => {
            this.$set(clickNode, 'isLocked', false)
            this.$message({
              type: 'success',
              message: '解锁文件夹成功!',
            })
          })
        } else {
          lockFolder(id).then(() => {
            this.$set(clickNode, 'isLocked', true)
            this.$message({
              type: 'success',
              message: '锁定文件夹成功!',
            })
          })
        }
      } else {
        let id = {
          dashboardID: this.clickNode.id,
        }
        if (this.clickNode.isLocked) {
          unlockDashboard(id).then(() => {
            this.$set(clickNode, 'isLocked', false)
            this.$message({
              type: 'success',
              message: '解锁页面成功!',
            })
          })
        } else {
          lockDashboard(id).then(() => {
            this.$set(clickNode, 'isLocked', true)
            this.$message({
              type: 'success',
              message: '锁定页面成功!',
            })
          })
        }
      }
    },

    async setBookmarkLockStatus(clickNode, isLocked) {
      await setDashboardBookmarkLockStatus({ dashboardID: clickNode.id, isLocked: isLocked })
      let message = isLocked ? '页面卡片锁定成功~' : '页面卡片解锁成功~'
      this.$message({
        type: 'success',
        message: message,
      })
      let dashboardID = this.$route.query.dashboardID || this.$route.hash.replace('#/', '').split('?')[0]
      dashboardID = dashboardID.split('?')[0]
      if (dashboardID == clickNode.id) this.$eventBus.$emit('RefreshBookmarkLockStatus')
    },

    // 更新菜单
    updataMenu() {
      getMenuV3Load().then(v => {
        this.leftMenu = this.updateMenuParticipators(v.data.dashboards)
        this.navloading = false
      })
    },
    tourl(d, url) {
      if (!(url.includes('https://') || url.includes('http://'))) {
      }
      window.open(url)
    },
    init() {
      let param = {
        projectID: this.projectID,
      }
      getBookmarkTab(param).then(v => {
        this.cardData = v.data
        const cards = this.cardData[0] && this.cardData[0].summaries
        this.$store.commit('setAllcards', cards)
      })
    },

    // 移动到
    moveCard(clickNode) {
      this.dialogmovecard = true
    },

    // 批量授权
    batchAuth(clickNode) {
      this.dialogbatchauth = true
    },
    batchAuthDialogClose() {
      this.dialogbatchauth = false
    },
    updateMenuParticipators(menu) {
      const newMenu = menu.map(x => {
        x.children = x.children.map(c => {
          if (x.participators && x.participators.length && c.participators && c.participators.length) {
            c.participators[0].role = [x.participators[0].role, c.participators[0].role].includes('Owner')
              ? 'Owner'
              : [x.participators[0].role, c.participators[0].role].includes('Maintainer')
              ? 'Maintainer'
              : 'Guest'
            c.folderRole = x.participators[0].role
            c.pageRole = c.participators[0].role
          } else if (x.participators && x.participators.length && !(c.participators && c.participators.length)) {
            c.participators = x.participators
            c.folderRole = x.participators[0].role
            c.pageRole = c.participators[0].role
          } else if (!(x.participators && x.participators.length) && c.participators && c.participators.length) {
            c.folderRole = this.basicInfo.authInfo.isSuperAdmin ? 'Owner' : ''
            c.pageRole = c.participators[0].role
          } else {
            c.folderRole = this.basicInfo.authInfo.isSuperAdmin ? 'Owner' : ''
            c.pageRole = this.basicInfo.authInfo.isSuperAdmin ? 'Owner' : ''
          }
          return c
        })
        if (x.participators && x.participators.length) {
          if (x.nodeType == 'Folder') {
            x.folderRole = x.participators[0].role
          } else {
            x.folderRole = x.participators[0].role
            x.pageRole = x.participators[0].role
          }
        } else {
          if (x.nodeType == 'Folder') {
            x.folderRole = this.basicInfo.authInfo.isSuperAdmin ? 'Owner' : ''
          } else {
            x.folderRole = this.basicInfo.authInfo.isSuperAdmin ? 'Owner' : ''
            x.pageRole = this.basicInfo.authInfo.isSuperAdmin ? 'Owner' : ''
          }
        }

        return x
      })
      this.setStroePageRole(newMenu)
      return newMenu
    },
    setStroePageRole(menu) {
      let findPageRole = ''
      menu.forEach(x => {
        x.children.forEach(c => {
          if (c.id == this.dashboardID) {
            findPageRole = c.pageRole
          }
        })
        if (x.id == this.dashboardID) {
          findPageRole = x.pageRole
        }
      })
      this.$store.commit('setPageRole', findPageRole)
    },

    savecard(item) {
      this.openCard = false
      this.addcardkey++
      if (item) {
        this.addvisible = false
        this.$emit('getChangeDash', !this.addDashboard)
      }
    },
  },
  mounted() {
    document.addEventListener('click', e => {
      if (e.target.className != 'editMenu') {
        this.openeditMenu = false
      }
    })
  },
}
</script>

<style lang="scss" scoped>
.leftTree {
  .tree {
    height: 100%;
    min-height: calc(100% - 60px);
    .tree-box {
      height: 100%;
      min-height: 100%;
      padding-bottom: 80px;
      position: relative;
      @include theme_border_color($theme-border-light);
      border-left: none !important;
      border-top: none !important;
      border-bottom: none !important;
      padding-top: 15px;
    }
    .el-tree {
      height: calc(100% - 60px);
      padding-top: 0;
      padding-left: 10px;
      @include theme_bg1($theme-light);
      border-radius: 10px;
    }
    .addbtn {
      width: 249px;
      position: absolute;
      bottom: 0;
      left: 0;
      @include theme_bg1($theme-light);
      box-shadow: 0 0 8px 0 rgba(136, 152, 170, 0.15);
      padding: 20px 0;
      text-align: center;
      transition: 0.3s ease-in-out;
      .el-dropdown {
        width: 100px;
        .el-dropdown-link {
          display: block;
          border-radius: 22px;
          @include high_color1($highcolor-cheng);
          @include high_border1($highcolor-cheng);
          width: 100px;
          height: 32px;
          line-height: 32px;
          cursor: pointer;
        }
      }
    }
  }
}
.choiceCardDialog {
  .analysisRadio {
    padding-left: 60px;
    .radio-item {
      display: block;
      margin-bottom: 10px;
      ::v-deep .el-radio {
        .el-radio__label {
          @include theme_color2($theme-dark);
        }
      }
      .radio-tips {
        display: block;
        line-height: 24px;
        color: #aaa;
        padding-left: 25px;
      }
    }
  }
  .choiceBtn {
    display: inline-block;
    margin-left: 85px;
    cursor: pointer;
    @include high_color1($highcolor-cheng);
  }
}
</style>

<style lang="scss">
.leftTree {
  .el-tree {
    .el-tree-node {
      .el-tree-node__content {
        height: 34px;
        line-height: 34px;
        background: none;
        .el-tree-node__expand-icon {
          display: none;
        }
      }
      // &.is-current{
      //   .el-tree-node__content{
      //     .slottree{
      //       &.notfolder{
      //         span{
      //           font-size: 14px;
      //           @include high_color1($highcolor-cheng);
      //           font-weight: bold;

      //         }
      //       }

      //     }
      //   }
      // }
      .currentid {
        span {
          font-size: 14px;
          @include high_color1($highcolor-cheng);
          font-weight: bold;
        }
      }
      &.is-expanded {
        .el-tree-node__content {
          .slottree {
            .el-icon-caret-right:before {
              content: '\e790';
            }
          }
        }
      }
    }
    .el-tree-node__children {
      .el-tree-node {
        .el-tree-node__content {
          height: 34px;
          line-height: 34px;
          &:hover,
          &:focus {
            @include high_color1($highcolor-cheng);
            .el-tree-node__label {
              @include high_color1($highcolor-cheng);
            }
          }
          .el-tree-node__label {
            @include theme_color2($theme-light);
            font-weight: normal;
          }
        }
        &.is-current,
        &.is-checked {
          .el-tree-node__content {
            .el-tree-node__label {
              @include high_color1($highcolor-cheng);
            }
          }
        }
      }
    }
    .slottree {
      width: 100%;
      display: flex;
      align-items: center;
      span {
        display: inline-block;
        width: calc(100% - 40px);
        font-size: 14px;
        @include theme_color2($theme-light);
        font-weight: bold;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      i {
        display: inline-block;
        width: 24px;
        padding: 6px;
        font-size: 14px;
        color: #d1d1d1;
      }
      &.notfolder {
        span {
          font-weight: normal;
          max-width: 190px;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
        }
      }
    }
  }
}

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
        &.el-icon-unlock {
          font-size: 14px;
          margin-right: 4px;
          margin-left: -1px;
        }
      }
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
.dialogfile {
  .el-dialog {
    .el-dialog__body {
      .el-form {
        .el-form-item {
          .el-form-item__label {
            line-height: 40px;
          }
          .el-form-item__content {
            line-height: 40px;
          }
          .el-textarea {
            min-height: 60px;
            font-size: 12px;
            textarea {
              min-height: 60px !important;
              background: none;
              border: none;
              resize: none;
              @include theme_color2($theme-dark);
            }
          }
        }
      }
    }
  }
}
</style>
