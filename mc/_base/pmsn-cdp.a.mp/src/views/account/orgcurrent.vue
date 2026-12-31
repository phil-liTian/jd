<template>
  <div>
    <el-button ref="selectref" type="text" size="small" @click="showDialog">{{ selectOrgName }}</el-button>

    <el-dialog
      v-if="dialog.visible"
      :title="`项目选择（已选择${selectCount}个项目）`"
      :visible.sync="dialog.visible"
      width="1000"
      class="group-dialog"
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
                  <el-tree
                    class="tree-for-group"
                    ref="treeForGroup"
                    :data="groupProjectOptions"
                    node-key="id"
                    show-checkbox
                    :default-checked-keys="selectUser.orgIdList"
                    :props="defaultProps"
                  />
                </div>
              </div>
            </el-tab-pane>
            <el-tab-pane label="2" name="2">
              <el-tree
                ref="treeForSingle"
                class="inline-tree tree-for-group"
                :data="singleProjectOptions"
                show-checkbox
                node-key="id"
                :default-checked-keys="selectUser.mallIdList"
                :props="defaultProps"
              />
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getInnerGroupList, getGroupProjectList, getSingleProjectList } from "@/api/organization/organization";
export default {
  props: {
    selectUser: { type: Object, default: () => { return {}; } },
  },
  data() {
    return {
      dialog: { visible: false, active: "1" }, // 弹窗选项
      selectOrgName: "",
      selectCount: 0,
      groups: [], // 集团列表
      groupAvtive: 0, // 当前选中的集团编号
      groupProjectOptions: [], // 当前加载的集团项目列表
      singleProjectOptions: [], // 单项目加载的项目列表
      defaultProps: {
        children: "children",
        label: "name",
      },
    };
  },
  async created() {
    this.selectOrgName = this.selectUser.orgName;
  },
  methods: {
    // 打开组织选择弹窗
    async showDialog() {
      this.dialog.visible = true;
      await this.loadGroup();
      await this.loadSingleProject();
      this.selectCount = this.selectUser.mallIdList.length;
    },
    // 加载集团列表
    async loadGroup() {
      try {
        await getInnerGroupList().then((res) => {
          this.groups = res.d.filter(x => this.selectUser.groupIdList.includes(x.code));
        });
      } catch (error) {
        this.groups = [];
      }
    },
    // 加载单项目列表
    async loadSingleProject() {
      try {
        await getSingleProjectList().then((res) => {
          this.singleProjectOptions = [];
          res.d.forEach((item) => {
            item.children = item.children.filter(x => this.selectUser.mallIdList.includes(x.id));
            if (item.children.length > 0) {
              item.children.push({ id: -1, name: "隐藏项", level: -1 });
              this.singleProjectOptions.push(item);
            }
          });
        });
      } catch (error) {
        this.singleProjectOptions = [];
      }
    },
    // 切换集团
    checkGroup(group) {
      var that = this;
      that.groupAvtive = group.id;
      that.groupProjectOptions = [];
      getGroupProjectList(group.code).then((res) => {
        if (res.d) {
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
        return x.parentId === id && (this.selectUser.orgIdList.includes(x.id) || x.id < 0);
      });
      if (list && list.length > 0) {
        list.forEach((item) => {
          item.children = this.initChild(d, item.id);
        });
      }
      if (list.length > 0) {
        list.push({ id: -1, code: -1, name: "隐藏", type: -1, });
      }
      return list;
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
