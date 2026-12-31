<template>
  <div>
    <el-select ref="selectref" v-model="selectNames" size="small" style="width: 500px" multiple @focus="showDialog" />

    <el-dialog
      v-if="dialog.visible"
      :title="`项目选择（已选择${selectCount}个项目）`"
      :visible.sync="dialog.visible"
      width="1000px"
      top="50px"
      class="group-dialog"
      :before-close="closeDialog"
      :close-on-click-modal="false"
    >
      <div class="full-view">
        <div class="view-head">
          <el-button-group>
            <el-button size="small" :type="dialog.active == 1 ? 'primary' : ''" plain @click="dialog.active = '1'">集团项目</el-button>
            <el-button size="small" :type="dialog.active == 2 ? 'primary' : ''" plain @click="dialog.active = '2'">单项目</el-button>
          </el-button-group>
        </div>
        <div class="view-body">
          <el-tabs v-model="dialog.active">
            <el-tab-pane label="1" name="1">
              <div class="treeGroup">
                <ul>
                  <li
                    v-for="(group, index) in groups"
                    :key="index"
                    :class="{ active: groupAvtive == group.id }"
                    @click="checkGroup(group)"
                  >
                    {{ group.name }}
                  </li>
                </ul>
                <div>
                  <el-input
                    v-model="filterGroupProjectText"
                    placeholder="搜索"
                    class="input-with-select"
                    size="small"
                    style="width: 300px; margin-left: 20px"
                  >
                    <el-button slot="append" icon="el-icon-search" />
                  </el-input>
                  <el-tree
                    ref="treeForGroup"
                    class="tree-for-group"
                    :data="groupProjectOptions"
                    show-checkbox
                    node-key="id"
                    :default-checked-keys="selectGroupProjectIds"
                    :filter-node-method="filterNode"
                    :props="defaultProps"
                    @check="treeForGroupCheck"
                  />
                </div>
              </div>
            </el-tab-pane>
            <el-tab-pane label="2" name="2">
              <el-input
                v-model="filterSingleProjectText"
                placeholder="搜索"
                class="input-with-select"
                size="small"
                style="width: 300px; margin-left: 20px"
              >
                <el-button slot="append" icon="el-icon-search" />
              </el-input>
              <el-tree
                ref="treeForSingle"
                class="inline-tree tree-for-group"
                :data="singleProjectOptions"
                show-checkbox
                node-key="id"
                :default-checked-keys="selectSingleProjectIds"
                :filter-node-method="filterNode"
                :props="defaultProps"
                @check="treeForCityCheck"
              />
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="dialog.visible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="submitHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getInnerGroupList, getGroupProjectList, getSingleProjectList, getOrgListByIds, getProjectByIds } from "@/api/organization/organization";
export default {
  props: {
    userOrgIds: { type: Array, default: () => { return []; } },
    userProjectIds: { type: Array, default: () => { return []; } },
  },
  data() {
    return {
      dialog: { visible: false, active: "1" }, // 弹窗选项
      selectCount: 0,
      selectNames: [], // 所有已选项目的名称集合 包括集团项目、单项目
      selectGroupProjectIds: [], // 当前用户已选的集团项目ID集合
      selectSingleProjectIds: [], // 当前用户已选的单项目ID集合
      selectProjectCodes: [], // 当前用户已选的项目Code（包含集团项目中的项目Code和单项目种的项目ID）
      groups: [], // 集团列表
      groupAvtive: 0, // 当前选中的集团编号
      groupProjectOptions: [], // 当前加载的集团项目列表
      currentGroupProjectIds: [], // 存储当前加载的集团项目的ID
      currentGroupProjectCodes: [], // 存储当前加载集团项目的Code
      filterGroupProjectText: "", // 集团项目搜索关键字
      singleProjectOptions: [], // 单项目加载的项目列表
      singleProjectIds: [], // 存储当前加载的单项目的ID
      filterSingleProjectText: "", // 单项目搜索关键字
      defaultProps: {
        children: "children",
        label: "name",
      },
    };
  },
  watch: {
    filterGroupProjectText(val) {
      this.$refs.treeForGroup.filter(val);
    },
    filterSingleProjectText(val) {
      this.$refs.treeForSingle.filter(val);
    },
  },
  async created() {
    await this.getSelects(this.userOrgIds, this.userProjectIds);
  },
  methods: {
    getConcat(arr1, arr2) {
      if (!arr1) { arr1 = []; }
      if (!arr2) { arr2 = []; }
      return arr1.concat(arr2);
    },
    async getSelects(orgIds, projectIds) {
      var that = this;
      that.selectNames = [];
      // 存储集团项目的项目Code
      var groupProjectIds = [];
      if (orgIds && orgIds.length > 0) {
        await getOrgListByIds(orgIds).then(res => {
          if (res.d) {
            that.selectGroupProjectIds = [];
            res.d.forEach(item => {
              that.selectGroupProjectIds.push(item.id);
              that.selectNames.push("[" + item.code + "]" + item.name);
              if (item.type === 3) {
                groupProjectIds.push(item.code);
                this.selectProjectCodes.push(item.code);
              }
            });
          }
        });
      }
      // 当前用户的项目ID排除掉集团项目的项目Code既为单项目的项目ID，再以单项目ID查询单项目信息
      var singleProjectIds = projectIds.filter(id => !groupProjectIds.includes(id));
      if (singleProjectIds && singleProjectIds.length > 0) {
        await getProjectByIds(singleProjectIds).then(res => {
          if (res.d) {
            that.selectSingleProjectIds = [];
            res.d.forEach(item => {
              that.selectNames.push("[" + item.id + "]" + item.name);
              that.selectSingleProjectIds.push(item.id);
              that.selectProjectCodes.push(item.id);
            });
          }
        });
      }
    },
    // 打开组织选择弹窗
    async showDialog() {
      this.$refs.selectref.blur();
      this.dialog.visible = true;
      await this.loadGroup();
      await this.loadSingleProject();
      this.selectCount = this.selectGroupProjectIds.length + this.selectSingleProjectIds.length;
    },
    // 关闭弹窗
    closeDialog() {
      this.dialog.visible = false;
    },
    // 标识节点在搜索时是否显示
    filterNode(value, data) {
      if (!value) return true;
      return data.name.indexOf(value) !== -1;
    },
    // 加载集团列表
    async loadGroup() {
      try {
        await getInnerGroupList().then((res) => {
          this.groups = res.d;
        });
      } catch (error) {
        this.groups = [];
      }
    },
    // 加载单项目列表
    async loadSingleProject() {
      try {
        await getSingleProjectList().then((res) => {
          this.singleProjectIds = [];
          res.d.forEach((item) => {
            if (item.children && item.children.length > 0) {
              item.children.forEach(child => {
                this.singleProjectIds.push(child.id);
              });
              // 在每个城市项目后面增加一个隐藏项
              item.children.push({ id: -1, name: "隐藏项", level: -1 });
            }
          });
          this.singleProjectOptions = res.d;
        });
      } catch (error) {
        this.singleProjectOptions = [];
      }
    },
    // 切换集团
    checkGroup(group) {
      var that = this;
      that.saveGroupProjectChecked();
      that.groupAvtive = group.id;
      that.groupProjectOptions = [];
      that.currentGroupProjectIds = [];
      that.currentGroupProjectCodes = [];
      getGroupProjectList(group.code).then((res) => {
        if (res.d) {
          that.currentGroupProjectIds.push(group.id);
          that.currentGroupProjectCodes.push(group.code);
          const childlist = that.initChild(res.d, group.id);
          that.groupProjectOptions = res.d.filter((x) => {
            return x.id === group.id;
          });
          that.$set(that.groupProjectOptions[0], "children", childlist);
        } else {
          that.groupProjectOptions = [];
        }
      });
    },
    // 加载子集和
    initChild(res, id) {
      const d = JSON.parse(JSON.stringify(res));
      const list = d.filter((x) => {
        return x.parentId === id;
      });
      if (list && list.length > 0) {
        list.forEach((item) => {
          if ((item.orgType === 1 || item.orgType === 2) && item.id > 0) {
            this.currentGroupProjectIds.push(item.id);
            this.currentGroupProjectCodes.push(item.code);
          }
          if (item.orgType === 3 && item.id > 0) {
            this.currentGroupProjectIds.push(item.id);
            this.currentGroupProjectCodes.push(item.code);
          }
          item.children = this.initChild(d, item.id);
        });
      }
      if (list.length > 0) {
        list.push({ id: -1, code: -1, name: "隐藏", type: -1, });
      }
      return list;
    },
    treeForGroupCheck(data) {
      this.saveGroupProjectChecked();
      this.saveSingleProjectChecked();
      this.selectCount = this.selectGroupProjectIds.length + this.selectSingleProjectIds.length;
      if (data.orgType === 1) return;
      // 当前节点如被点击  其兄弟节点内的隐藏节点默认取消勾选
      var parent = this.$refs.treeForGroup.getNode(data.parentId);
      var hideNode = parent.childNodes[parent.childNodes.length - 1];
      hideNode.checked = false;
    },
    treeForCityCheck(data) {
      this.saveGroupProjectChecked();
      this.saveSingleProjectChecked();
      this.selectCount = this.selectGroupProjectIds.length + this.selectSingleProjectIds.length;
    },
    // 保存弹窗选择结果
    async submitHandle() {
      this.dialog.visible = false;
      this.saveGroupProjectChecked();
      this.saveSingleProjectChecked();
      await this.getSelects(this.selectGroupProjectIds, this.selectProjectCodes);
      console.log(this.selectProjectCodes);
      this.savaSelectIds();
    },
    // 保存集团项目选择
    saveGroupProjectChecked() {
      var treeGroup = this.$refs.treeForGroup;
      var that = this;
      if (treeGroup === undefined) {
        return;
      }
      // 当前集团项目已选择的ID
      var checkIds = [];
      // 当前集团项目已选择的项目Code
      var checkProjectCodes = [];

      treeGroup.getCheckedNodes().forEach((node) => {
        if (node.id > 0) {
          checkIds.push(node.id);
          if (node.orgType === 3) {
            checkProjectCodes.push(node.code);
          }
        }
      });
      // 当前用户已选择的集团项目ID先排除掉当前加载的集团项目的ID，之后再加进去当前集团项目已选择的ID
      that.selectGroupProjectIds = that.selectGroupProjectIds.filter(id => !that.currentGroupProjectIds.includes(id));
      checkIds.forEach((id) => {
        that.selectGroupProjectIds.push(id);
      });
      // 当前用户已选择的集团项目的项目Code 加入当前集团项目已选择的项目Code
      that.selectProjectCodes = that.selectProjectCodes.filter(id => !that.currentGroupProjectCodes.includes(id));
      checkProjectCodes.forEach((id) => {
        that.selectProjectCodes.push(id);
      });
      that.selectProjectCodes = Array.from(new Set(that.selectProjectCodes));
    },
    // 保存单项目选择
    saveSingleProjectChecked() {
      // 清空已选择的单项目ID，重新加入当前已选择的单项目ID
      this.selectSingleProjectIds = [];
      this.selectProjectCodes = this.selectProjectCodes.filter(id => !this.singleProjectIds.includes(id));
      this.$refs.treeForSingle.getCheckedNodes().forEach((node) => {
        if (node.level === 1) {
          this.selectSingleProjectIds.push(node.id);
          this.selectProjectCodes.push(node.id);
        }
      });
      this.selectProjectCodes = Array.from(new Set(this.selectProjectCodes));
    },
    // 将选中数据传递给父组件
    savaSelectIds() {
      this.$emit("saveOrgSelect", { orgIds: this.selectGroupProjectIds, mallIds: Array.from(new Set(this.selectProjectCodes)) });
    }
  },
};
</script>

<style lang="scss" scoped>
.inline-tree {
  ::v-deep .el-tree-node__children {
    .el-tree-node {
      display: inline-block;
    }
  }
}
.group-dialog {
  ::v-deep .el-dialog__body {
    padding: 0;
  }
  .view-head {
    padding: 20px 40px;
    background: #f5f5f5;
  }
  .view-body {
    padding: 20px 40px;
    max-height: 600px;
    overflow: scroll;
    .treeGroup {
      display: flex;
      ul {
        width: 150px;
        li {
          margin: 5px 0;
          cursor: pointer;
          &.active {
            color: #66b1ff;
          }
        }
      }
    }
  }
  ::v-deep .el-tabs__header {
    display: none;
  }
}
</style>

<style lang="scss">
.group-dialog {
  .el-dialog {
    min-height: 500px;
    .view-body {
      min-height: 300px;
    }
  }
}
.el-tree.tree-for-group {
  .el-tree-node__children {
    .el-tree-node {
      &:last-of-type {
        display: none;
      }
    }
  }
}
</style>
