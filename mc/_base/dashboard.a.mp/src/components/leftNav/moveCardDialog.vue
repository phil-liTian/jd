<template>
  <el-dialog
    class="dialog-batchauth thmemBottomMenu"
    :title="'移动到'"
    :visible.sync="visible"
    width="600px"
    :close-on-click-modal="false"
    :append-to-body="true"
    @close="fileClose"
  >
    <div class="dialog-body">
      <el-form>
        <el-form-item :label="'文件夹：'" label-width="70px">
          <el-select v-model="folderId" size="small" placeholder="请选择文件夹">
            <el-option v-for="auth in dashboardList" :key="auth.id" :label="auth.name" :value="auth.id"> </el-option>
          </el-select>
        </el-form-item>
      </el-form>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" size="small" @click="visible = false">取 消</el-button>
      <el-button type="primary" size="small" @click="save">保 存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import { getMenuV3Load, RectifyOrder, putDashboardFolder } from '@/api/apiV2_dashboard'

export default {
  props: ['dialogfile', 'clickNode', 'dashboard'],
  data() {
    return {
      visible: false,
      folderId: '',
      currentFolder: '',
      dashboardList: [],
    }
  },
  computed: {
    ...mapState({
      leftNav: state => state.leftNav,
      projectID: state => state.projectID,
      system: state => state.system,
      basicInfo: state => state.basicInfo,
    }),
  },
  created() {
    // 如果当前用户非超级管理员 则只能操作有所有者权限的文件夹 this.basicInfo.authInfo.isSuperAdmin
    this.dashboardList = this.dashboard.filter(x => x.nodeType == 'Folder' && (this.basicInfo.authInfo.isSuperAdmin || x.folderRole == 'Owner'))
    this.init()
  },
  methods: {
    init() {
      this.visible = this.dialogfile

      // function findParentById(data, childId) {
      //   return data.find(parent => parent.children.some(child => child.id === childId))
      // }
      // this.currentFolder = findParentById(this.dashboardList, this.clickNode.id)
      // if (this.currentFolder) {
      //   this.folderId = this.currentFolder.id
      // }
    },
    fileClose() {
      this.$emit('fileDialogClose')
    },
    save() {
      const param = {
        dashboardID: this.clickNode.id,
        folderID: this.folderId,
      }
      putDashboardFolder(param).then(() => {
        this.$emit('changeMenu')
      })
    },
    save2(isFile) {
      function moveItem(array, itemId, sourceParentId, targetParentId) {
        const newArray = JSON.parse(JSON.stringify(array))
        // 找到源父级和目标父级
        const sourceParent = newArray.find(item => item.id === sourceParentId)
        const targetParent = newArray.find(item => item.id === targetParentId)

        // 在源父级中找到要移动的项的索引
        let itemIndex = 0
        if (sourceParent) {
          itemIndex = sourceParent && sourceParent.children.findIndex(child => child.id === itemId)
        } else {
          itemIndex = newArray.findIndex(child => child.id === itemId)
        }

        if (itemIndex == -1) {
          console.error('在源父级中未找到要移动的项')
          return array
        }

        if (sourceParent) {
          // 从源父级中移除该项
          const [movedItem] = sourceParent.children.splice(itemIndex, 1)
          // 将该项添加到目标父级
          targetParent.children.push(movedItem)
        } else {
          // 从源父级中移除该项
          const [movedItem] = newArray.splice(itemIndex, 1)
          // 将该项添加到目标父级
          targetParent.children.push(movedItem)
        }

        return newArray
      }

      // 使用示例：将id从父级1移动到父级2
      const newData = moveItem(this.dashboard, this.clickNode.id, this.currentFolder && this.currentFolder.id, this.folderId)
      const param = {
        projectID: this.projectID,
      }
      RectifyOrder(param, newData).then(() => {
        this.$emit('changeMenu')
      })
    },
  },
}
</script>

<style lang="scss">
.dialog-batchauth {
  .el-dialog {
    .el-dialog__body {
      .el-form {
        margin-bottom: 30px;
        .el-form-item {
          margin-bottom: 10px;
        }
      }
    }
  }
}
</style>

<style lang="scss" scoped>
.dialog-batchauth {
  .el-dialog {
    max-width: 715px;
    min-width: 500px;
    .el-form {
      width: 80%;
      margin: 0 auto;
    }
  }
}
.dialog-footer {
  margin-top: 30px !important;
}
</style>
