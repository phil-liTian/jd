<template>
  <div v-if="project" class="bindMall">
    <div class="info">
      <el-form ref="baseInfo" :model="project" :rules="rules" label-width="142px">
        <el-form-item label="BI项目ID：" prop="projectID">
          <span>{{ project.projectID }}</span>
        </el-form-item>
        <el-form-item label="BI项目名称：" prop="name">
          <span>{{ project.name }}</span>
        </el-form-item>
        <el-form-item label="BI项目类型：" prop="name">
          <span v-if="project.projectType == 'Single'">单项目</span>
          <span v-if="project.projectType == 'Group'">项目组</span>
        </el-form-item>
        <el-form-item label="所属集团：" :key="selectedGroupID">
          <el-select v-model="selectedGroupID" filterable placeholder="请选择所属集团" size="large" @change="onGroupChange" style="width:300px">
            <el-option v-for="item in groupList" :key="item.code" :label="item.name" :value="item.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="绑定节点：" prop="groupIDs">
          <div class="project-list">
            <div class="mall-item" v-for="(mallitem, mallIdx) in showMalls" :key="mallitem.id">
              <span :title="mallitem.name && mallitem.name.length > 11 ? mallitem.name : false">{{ mallitem.name }}</span>
              <i class="el-icon-close" @click="delMall(mallitem, mallIdx)" />
            </div>
          </div>
          <el-button type="text" v-if="(project.projectType == 'Single' && showMalls.length == 0) || project.projectType == 'Group'" @click="addGroup">
            +绑定节点
          </el-button>
        </el-form-item>
      </el-form>
    </div>
    <div class="footerbtn">
      <el-button size="large" @click="cancel()">返 回</el-button>
      <el-button type="primary" size="large" @click="submitProjectInfo('baseInfo')">保 存</el-button>
    </div>

    <el-dialog title="绑定节点" :close-on-click-modal="false" :visible.sync="dialogVisible">
      <div class="bind-dialog-main">
        <el-input placeholder="请输入组织节点名称" v-model="filterText" style="margin-bottom: 10px;" />
        <el-tree
          ref="tree"
          class="filter-tree"
          :data="showTreedata"
          :props="defaultProps"
          show-checkbox
          node-key="id"
          :default-expanded-keys="defaultExpandedKeys"
          :default-checked-keys="defaultCheckedKeysIds"
          :filter-node-method="filterNode"
          @check="handleCheckChange"
        >
        </el-tree>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <!-- <el-button type="primary" @click="addProject">确 定</el-button> -->
      </div>
    </el-dialog>
  </div>
</template>
<script>
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getPmsnOrganizationGroupList, getPmsnOrganizationProjectList, postProjectBindOrgAndMalls } from '@/api/baseapi'
export default {
  name: 'BindMall',
  props: {
    project: {
      type: Object,
      default: function() {
        return null
      },
    },
  },
  data() {
    return {
      dialogVisible: false,
      originData: [],
      treedata: [],
      showTreedata: [],
      defaultProps: {
        children: 'children',
        label: 'name',
        isLeaf: 'leaf',
      },
      defaultExpandedKeys: [],
      defaultCheckedKeysIds: [], //默认选中节点id
      filterText: '',
      treekey: 0,
      malls: [],
      showMalls: [],
      groupList: [],
      selectedGroupID: '',
      prevSelectedGroupID: '',
      rules: {
        groupIDs: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入项目名称'))
              }
              callback()
            },
            required: true,
            message: '请输入项目名称',
            trigger: 'blur',
          },
        ],
      },
    }
  },
  watch: {
    filterText(val) {
      this.$refs.tree.filter(val)
    },
  },
  async created() {
    await this.getGroupList()
    this.loading = false
  },
  methods: {
    onGroupChange(val) {
      if (this.project && this.project.groupIDs.length) {
        this.$confirm('所属集团切换后，需要重新刷数据，请谨慎操作！', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(() => {
            this.prevSelectedGroupID = val
            this.showMalls = []
            this.showTreedata = this.treedata.filter(x => x.code == val)
          })
          .catch(() => {
            this.selectedGroupID = this.prevSelectedGroupID
          })
      } else {
        this.showMalls = []
        this.showTreedata = this.treedata.filter(x => x.code == val)
      }
    },

    getBindedOrgs() {
      const findItems = this.originData.filter(x => this.project.orgIDs.includes(x.id))
      this.malls = findItems.map(x => {
        return {
          id: x.id,
          code: x.code,
          name: x.name,
        }
      })
      this.showMalls = _.cloneDeep(this.malls)
    },

    addGroup() {
      this.defaultCheckedKeysIds = this.showMalls.map(x => x.id)
      this.dialogVisible = true
      // 在数据加载完成后设置选中的节点
      setTimeout(() => {
        this.$refs.tree.setCheckedKeys(this.defaultCheckedKeysIds)
      }, 100)
    },
    filterNode(value, data) {
      if (!value) return true
      return data.name.indexOf(value) !== -1
    },
    async getGroupList() {
      const res = await getPmsnOrganizationGroupList()
      this.groupList = res.d || []
      // 编辑时回显取数组第一项
      if (this.project.projectID && Array.isArray(this.project.groupIDs) && this.project.groupIDs.length > 0) {
        this.selectedGroupID = this.project.groupIDs[0]
        this.prevSelectedGroupID = this.selectedGroupID
      }
      // 新增时如果只有一条数据默认选中
      if (!this.project.projectID && this.groupList.length === 1) {
        this.selectedGroupID = this.groupList[0].code
        this.prevSelectedGroupID = this.selectedGroupID
      }
      this.originData = this.originData.concat(res.d)
      this.treedata =
        (res.d &&
          res.d.map(x => {
            return {
              id: x.id,
              code: x.code,
              parentId: null,
              name: x.name,
              children: [],
              leaf: x.leaf,
            }
          })) ||
        []
      if (this.selectedGroupID) {
        this.showTreedata = this.treedata.filter(x => x.code == this.selectedGroupID)
      }
      this.defaultExpandedKeys = this.treedata.map(x => x.id)

      const getarrs = this.treedata.map(x => getPmsnOrganizationProjectList(x.code))
      Promise.all([...getarrs]).then(values => {
        values.forEach((c, i) => {
          this.originData = this.originData.concat(c.d)
          const projectList = c.d && this.convertToTree(c.d)
          this.treedata[i].children = projectList[0].children
          if (this.project.projectType == 'Single' && !this.treedata[i].leaf) {
            this.treedata[i].disabled = true
          }
        })
        // 在数据加载完成后设置选中的节点
        // this.$nextTick(() => {
        //   this.$refs.tree.setCheckedKeys(this.defaultCheckedKeysIds)
        // })
        // 根据id去重
        this.originData = this.originData.filter((item, index, arr) => index === arr.findIndex(t => t.id === item.id))
        this.getBindedOrgs()
      })
    },
    convertToTree(flatArray) {
      let self = this
      // 创建一个映射表，用于快速查找节点
      const map = {}
      const result = []
      // 首先将所有项添加到映射表中
      flatArray.forEach(item => {
        // 为每个节点创建children数组
        map[item.id] = { ...item, children: [] }
      })
      // 构建树形结构
      flatArray.forEach(item => {
        const node = map[item.id]
        if (item.parentId === null) {
          // 如果是根节点，直接添加到结果数组
          result.push(node)
        } else {
          if (map[item.parentId]) {
            map[item.parentId].children.push(node)
          }
        }
      })
      const cleanEmptyChildren = nodes => {
        nodes.forEach(node => {
          if (this.project.projectType == 'Single' && !node.leaf) {
            node.disabled = true
          }
          if (node.children.length === 0) {
          } else {
            cleanEmptyChildren(node.children)
          }
        })
        return nodes
      }

      return cleanEmptyChildren(result)
    },
    addProject() {
      const checkedNodes = this.$refs.tree.getCheckedNodes()
      const newMallsList = checkedNodes.filter(x => x.leaf)
      this.showMalls = newMallsList.map(x => {
        return {
          id: x.code,
          name: x.name,
        }
      })
      this.dialogVisible = false
    },
    delMall(item, idx) {
      this.showMalls.splice(idx, 1)
    },
    handleCheckChange(currentnode, { checkedKeys }) {
      if (checkedKeys.includes(currentnode.id)) {
        this.showMalls = [
          {
            id: currentnode.id,
            code: currentnode.code,
            name: currentnode.name,
          },
        ]
        this.defaultCheckedKeysIds = this.showMalls.map(x => x.id)
        this.dialogVisible = false
      } else {
      }
    },

    async submitProjectInfo() {
      let self = this
      const newMallsList = this.showMalls

      if (!newMallsList.length) {
        this.$message.error('绑定节点不能为空!')
        return
      }

      const param = {
        projectID: this.project.projectID,
        orgIDs: newMallsList.map(x => x.id),
        orgMallIDs: this.project.projectType == 'Single' ? newMallsList.map(x => x.code) : [],
      }

      postProjectBindOrgAndMalls(param)
        .then(v => {
          self.$message.success('保存成功')
          self.getBindedMallList() // 刷新绑定的项目列表
          // self.$message.success('保存成功！')
        })
        .catch(error => {})
    },
    cancel() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/project/list` })
    },
  },
}
</script>
<style lang="scss">
.mallList {
  .tagc {
    margin-right: 10px;
    border-radius: 5px;
    background: #e9f3ff;
    border: 1px solid #cdd6e1;
    font-size: 14px;
    color: #666;
    cursor: pointer;
    height: 26px;
    line-height: 26px;
  }
  .el-select {
    .el-input {
      .el-input__inner {
        height: 26px;
        line-height: 26px;
      }
    }
  }
}
.filter-tree {
  max-height: 300px;
  overflow: auto;
}
</style>
<style lang="scss" scoped>
.bindMall {
  display: flex;
  flex-direction: column;
  .row_item {
    display: flex;
    > span {
      display: inline-block;
      line-height: 40px;
      width: 85px;
      text-align: right;
    }
    > div {
      max-width: 800px;
      display: flex;
      flex-wrap: wrap;
      align-items: center;
    }
    .mallList {
      .el-tag {
        margin-right: 5px;
        margin-top: 8px;
      }
      .el-select {
        margin-top: 8px;
      }
    }
  }
  .project-list {
    display: flex;
    flex-wrap: wrap;
    .mall-item {
      flex-shrink: 0;
      width: 185px;
      height: 30px;
      line-height: 30px;
      text-align: center;
      background: #e9f3fe;
      border: 1px solid #ddd;
      margin: 0 10px 10px 0;
      cursor: pointer;
      position: relative;
      i {
        position: absolute;
        right: 10px;
        font-size: 16px;
        top: 6px;
        color: #999;
        &:hover {
          color: #409fff;
        }
      }
      span {
        width: 100%;
        display: inline-block;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
    }
  }
  .add_btn {
    margin-top: 20px;
    margin-bottom: 20px;
  }
  .footerbtn {
    margin-top: 20px;
    display: flex;
    margin-left: 142px;
  }
}
</style>
