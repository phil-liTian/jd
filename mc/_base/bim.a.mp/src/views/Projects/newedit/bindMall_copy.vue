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
        <el-form-item label="绑定项目：" prop="groupIDs">
          <div class="project-list">
            <div class="mall-item" v-for="(mallitem, mallIdx) in showMalls" :key="mallitem.id">
              <span :title="mallitem.name && mallitem.name.length > 11 ? mallitem.name : false">{{ mallitem.name }}</span>
              <i class="el-icon-close" @click="delMall(mallitem, mallIdx)" />
            </div>
          </div>
          <el-button type="text" v-if="(project.projectType == 'Single' && showMalls.length == 0) || project.projectType == 'Group'" @click="addGroup">
            +添加项目
          </el-button>
        </el-form-item>
      </el-form>
    </div>
    <div class="footerbtn">
      <el-button size="large" @click="cancel()">返 回</el-button>
      <el-button type="primary" size="large" @click="submitProjectInfo('baseInfo')">保 存</el-button>
    </div>

    <el-dialog title="绑定项目" :close-on-click-modal="false" :visible.sync="dialogVisible">
      <div class="bind-dialog-main">
        <el-input placeholder="请输入组织节点名称" v-model="filterText" style="margin-bottom: 10px;" />
        <el-tree
          ref="tree"
          class="filter-tree"
          :data="treedata"
          :props="defaultProps"
          show-checkbox
          node-key="id"
          :default-expanded-keys="defaultExpandedKeys"
          :default-checked-keys="defaultCheckedKeysIds"
          :filter-node-method="filterNode"
        >
        </el-tree>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="addProject">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getBindedMalls, bindMall, unBindMall, updateImportSourceMode, getProjectBindingMallOptions } from '../../../api/api'
import { getPmsnOrganizationGroupList, getPmsnOrganizationProjectList, postProjectBindMalls } from '@/api/baseapi'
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
      treedata: [],
      defaultProps: {
        children: 'children',
        label: 'name',
        isLeaf: 'leaf',
      },
      defaultExpandedKeys: [],
      defaultCheckedKeys: [], // 默认选中的节点code
      defaultCheckedKeysIds: [], //默认选中节点id
      filterText: '',
      treekey: 0,
      malls: [],
      showMalls: [],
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
    await this.getBindedMallList()
    this.loading = false
  },
  methods: {
    async getBindedMallList() {
      let res = await getBindedMalls(this.project.projectID)
      this.malls = res.data.map(x => {
        return {
          id: x.mallID,
          name: x.mallName,
        }
      })
      this.showMalls = _.cloneDeep(this.malls)
      this.defaultCheckedKeysIds = []
      this.defaultCheckedKeys = this.malls.map(x => x.id)
    },
    addGroup() {
      this.defaultCheckedKeysIds = []
      this.dialogVisible = true
      this.getGroupList()
    },
    filterNode(value, data) {
      if (!value) return true
      return data.name.indexOf(value) !== -1
    },
    async getGroupList() {
      const res = await getPmsnOrganizationGroupList()
      this.treedata =
        (res.d &&
          res.d.map(x => {
            return {
              id: x.code,
              parentId: null,
              name: x.name,
              children: [],
              leaf: x.leaf,
            }
          })) ||
        []

      this.defaultExpandedKeys = this.treedata.map(x => x.id)

      const getarrs = this.treedata.map(x => getPmsnOrganizationProjectList(x.id))
      Promise.all([...getarrs]).then(values => {
        values.forEach((c, i) => {
          const codes = this.showMalls.map(x => x.id)
          c.d &&
            c.d.forEach(s => {
              if (codes.includes(s.code) && s.leaf) {
                this.defaultCheckedKeysIds.push(s.id)
              }
            })
          const projectList = c.d && this.convertToTree(c.d)
          this.treedata[i].children = projectList[0].children
        })
        // 在数据加载完成后设置选中的节点
        this.$nextTick(() => {
          this.$refs.tree.setCheckedKeys(this.defaultCheckedKeysIds)
        })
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
          // if (self.defaultCheckedKeysIds.includes(node.id)) {
          //   node.disabled = true
          // }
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

    async submitProjectInfo() {
      let self = this
      const newMallsList = this.showMalls
      const oldMallsList = this.defaultCheckedKeys

      // 单项目只能绑定一个项目
      if (this.project.projectType == 'Single' && newMallsList.length > 1) {
        this.$message.error('单项目类型只能绑定一个项目!')
        return
      }
      if (!newMallsList.length) {
        this.$message.error('绑定项目不能为空!')
        return
      }

      // 旧的存在新的不存在的列表
      const removedMalls = oldMallsList
        .filter(id => !newMallsList.map(c => c.id).includes(id))
        .map(x => {
          return {
            op: 'D',
            id: x,
          }
        })
      // 新的存在旧的不存在的列表
      const addedMalls = newMallsList
        .filter(x => !oldMallsList.includes(x.id))
        .map(x => {
          return {
            op: 'C',
            id: x.id,
            name: x.name,
          }
        })
      // 新旧都存在的列表
      const unchangedMalls = newMallsList
        .filter(x => oldMallsList.includes(x.id))
        .map(x => {
          return {
            op: 'U',
            id: x.id,
            name: x.name,
          }
        })
      const param = {
        projectID: this.project.projectID,
        malls: [...unchangedMalls, ...addedMalls, ...removedMalls],
      }

      postProjectBindMalls(param)
        .then(v => {
          this.$message.success('项目绑定更新成功')
          this.getBindedMallList() // 刷新绑定的项目列表
          self.$message.success('保存成功！')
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
