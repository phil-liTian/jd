<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div>
          <el-container>
            <el-aside class="aside-content scrollbar">
              <el-tree
                :data="nodeTree"
                :props="defaultProps"
                node-key="id"
                :default-expanded-keys="['0', 0]"
                @node-click="handleNodeClick"
              ></el-tree>
            </el-aside>
            <el-container class="container-style mg-l-15">
              <el-header class="mg-t-20" style="height: 25px">
                数据字典列表
                <el-button class="mg-l-20" type="primary" @click="addDialogVisible = true"
                  >新增</el-button
                >
              </el-header>
              <el-main>
                <div>
                  <div class="mg-con-box">
                    <div class="hasloading">
                      <el-table max-height="500" :data="table.pageData" ref="multipleTable" stripe>
                        <el-table-column prop="code" label="Code" width="80"> </el-table-column>
                        <el-table-column
                          prop="name"
                          label="名称"
                          width="150"
                          show-overflow-tooltip
                        ></el-table-column>
                        <el-table-column
                          prop="desc"
                          label="描述"
                          width="200"
                          show-overflow-tooltip
                        ></el-table-column>
                        <el-table-column
                          prop="createTime"
                          label="创建时间"
                          min-width="100"
                        ></el-table-column>
                        <el-table-column
                          prop="creator"
                          label="创建人"
                          min-width="100"
                        ></el-table-column>
                        <el-table-column prop="status" label="状态" width="80">
                          <template slot-scope="scope">
                            {{ statusEnum[scope.row.status] }}
                          </template>
                        </el-table-column>
                        <el-table-column label="操作">
                          <template slot-scope="scope">
                            <el-button type="text" size="small" @click="openEditDialog(scope.row)"
                              >编辑</el-button
                            >
                            <el-button
                              type="text"
                              size="small"
                              :disabled="scope.row.status == 1"
                              @click="showRemoveDialog(scope.row, scope.$index)"
                              >删除</el-button
                            >
                            <el-button type="text" size="small" @click="updateStatus(scope.row)">{{
                              scope.row.status == 1 ? "禁用" : "启用"
                            }}</el-button>
                            <!-- <el-button type="text" size="small" @click="operateHistory(scope.row)"
                              >操作历史</el-button
                            > -->
                          </template>
                        </el-table-column>
                      </el-table>
                    </div>
                  </div>

                  <!-- 操作记录弹窗 -->
                  <el-dialog
                    title="操作记录"
                    :visible.sync="dialogOperateVisible"
                    width="60%"
                    @close="dialogOperateVisible = false"
                  >
                    <el-table
                      ref="operateHistoryTable"
                      :data="operateHistoryTable.pageData"
                      v-loading="operateHistoryTable.listLoading"
                    >
                      <el-table-column prop="approveTime" label="操作人" width="200" />
                      <el-table-column prop="approveStatus" label="操作时间" width="200">
                      </el-table-column>
                      <el-table-column prop="remark" label="操作内容" width="300">
                      </el-table-column>
                    </el-table>
                  </el-dialog>

                  <!-- 新增字典弹窗 -->
                  <el-dialog
                    title="新增字典"
                    :visible.sync="addDialogVisible"
                    width="50%"
                    @close="close"
                  >
                    <div class="mg-con-box">
                      <div class="mg-edit-box">
                        <el-form :model="form" ref="addForm" :rules="rules" label-width="150px">
                          <el-form-item prop="code" label="code">
                            <el-input
                              v-model="form.code"
                              class="wd-400"
                              clearable
                              placeholder="请输入"
                            ></el-input>
                          </el-form-item>
                          <el-form-item prop="name" label="名称">
                            <el-input
                              v-model="form.name"
                              class="wd-400"
                              clearable
                              placeholder="请输入"
                            ></el-input>
                          </el-form-item>
                          <el-form-item prop="desc" label="描述">
                            <el-input
                              v-model="form.desc"
                              class="wd-400"
                              clearable
                              placeholder="请输入"
                            ></el-input>
                          </el-form-item>
                          <el-form-item>
                            <el-button type="primary" @click="close()">取消</el-button>
                            <el-button type="primary" @click="submit(1)">保存</el-button>
                          </el-form-item>
                        </el-form>
                      </div>
                    </div>
                  </el-dialog>

                  <!-- 编辑字典弹窗 -->
                  <el-dialog
                    title="编辑字典"
                    :visible.sync="editDialogVisible"
                    width="50%"
                    @close="close"
                  >
                    <div class="mg-con-box">
                      <div class="mg-edit-box">
                        <el-form :model="form" ref="editForm" :rules="rules" label-width="150px">
                          <el-form-item prop="code" label="code">
                            <el-input
                              v-model="form.code"
                              class="wd-400"
                              :disabled="true"
                            ></el-input>
                          </el-form-item>
                          <el-form-item prop="name" label="名称">
                            <el-input
                              v-model="form.name"
                              :disabled="form.status == 1"
                              class="wd-400"
                              clearable
                            ></el-input>
                          </el-form-item>
                          <el-form-item prop="desc" label="描述">
                            <el-input v-model="form.desc" class="wd-400" clearable></el-input>
                          </el-form-item>
                          <el-form-item>
                            <el-button type="primary" @click="close()">取消</el-button>
                            <el-button type="primary" @click="submit(2)">保存</el-button>
                          </el-form-item>
                        </el-form>
                      </div>
                    </div>
                  </el-dialog>

                  <!-- 删除提醒弹窗 -->
                  <el-dialog
                    title="温馨提示"
                    :visible.sync="removeDialogVisible"
                    width="30%"
                    @close="removeDialogVisible = false"
                  >
                    <span>删除后数据将无法恢复，确定删除吗？</span>
                    <span slot="footer" class="dialog-footer">
                      <el-button @click="removeDialogVisible = false">取 消</el-button>
                      <el-button type="primary" @click="remove()">确 定</el-button>
                    </span>
                  </el-dialog>
                </div>
              </el-main>
            </el-container>
          </el-container>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import {
  getBasicList,
  updateBasicData,
  updateBasicDataStatus,
  addBasicData,
  deleteBasicData
} from "@/api/basic";
export default {
  name: "basicData",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  created() {},
  mounted() {
    this.getBasicList();
  },
  data() {
    return {
      statusEnum: {
        0: "禁用",
        1: "启用"
      },
      form: {},
      rules: {
        code: [{ required: true, message: "请输入code", trigger: "blur" }],
        name: [{ required: true, message: "请输入名称", trigger: "blur" }],
        desc: [{ required: true, message: "请输入描述", trigger: "blur" }]
      },
      nodeTree: [],
      defaultProps: {
        children: "children",
        label: "name"
      },
      dialogOperateVisible: false,
      addDialogVisible: false,
      editDialogVisible: false,
      removeDialogVisible: false,
      removeId: null,
      removeIndex: null,
      table: {
        pageData: []
      },
      operateHistoryTable: {
        pageIndex: 1,
        pageSize: 99,
        total: 0,
        pageData: [],
        listLoading: false
      },
      addParentId: ""
    };
  },
  methods: {
    handleNodeClick(treeData) {
      if (treeData.hasOwnProperty("children") && treeData.children) {
        this.table.pageData = treeData.children;
      } else {
        this.$set(treeData, "children", []);
        this.table.pageData = treeData.children;
      }

      this.addParentId = treeData.id;
    },
    async getBasicList() {
      let req = { id: 0 };
      let res = await getBasicList(req);
      let nodeTree = res.d.data.nodeTree || {};
      this.nodeTree.push(nodeTree);
      this.table.pageData = nodeTree.children;
    },
    close() {
      this.addDialogVisible = false;
      this.editDialogVisible = false;
      this.form = {};
    },
    openEditDialog(row) {
      this.form = { ...row };
      this.editDialogVisible = true;
    },
    showRemoveDialog(row, index) {
      this.removeDialogVisible = true;
      this.removeId = row.id;
      this.removeIndex = index;
    },
    async remove() {
      let req = { id: this.removeId };
      await deleteBasicData(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("删除成功");
          this.table.pageData.splice(this.removeIndex, 1);
          this.removeDialogVisible = false;
        } else {
          this.$message.error(msg);
        }
      });
    },
    async updateStatus(row) {
      let status = 1 - row.status;
      let req = { status: status, id: row.id, parentId: row.parentId };
      await updateBasicDataStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("成功");
          row.status = status;
        } else {
          this.$message.error(msg);
        }
      });
    },
    async submit(type) {
      // type 1-新增 2-编辑
      if (type == 1) {
        this.$refs.addForm.validate(async valid => {
          if (!valid) {
            return;
          }

          this.form.parentId = this.addParentId;
          await addBasicData(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.table.pageData.push(res.d.data);
              this.$message.success("成功");
              this.addDialogVisible = false;
            } else {
              this.$message.error(msg);
            }
          });
        });
      } else {
        this.$refs.editForm.validate(async valid => {
          if (!valid) {
            return;
          }

          await updateBasicData(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("成功");
              this.editDialogVisible = false;
              let id = this.form.id;
              var index = this.table.pageData.findIndex(function (item) {
                return item.id == id;
              });
              this.$set(this.table.pageData[index], "name", this.form.name);
              this.$set(this.table.pageData[index], "desc", this.form.desc);
            } else {
              this.$message.error(msg);
            }
          });
        });
      }
    }
  }
};
</script>
<style lang="scss" scoped>
.container-style {
  border: 1px solid #ebeef5;
}
.aside-content {
  width: 280px;
  height: 600px;
  padding-left: 10px;
  border: 1px solid #ebeef5;
  overflow-y: hidden;
}
.aside-content:hover {
  overflow-y: auto;
}
.scrollbar::-webkit-scrollbar {
  width: 4px;
}
.scrollbar::-webkit-scrollbar-track-piece {
  background-color: #fff;
} /* 滚动条的内层滑轨背景颜色 */

.scrollbar::-webkit-scrollbar-track {
  background-color: #fff;
} /* 滚动条的外层滑轨背景颜色 */

.scrollbar::-webkit-scrollbar-thumb {
  background-color: #c2c2c2;
} /* 滚动条的内层滑块颜色 */

.scrollbar::-webkit-scrollbar-button {
  background-color: #fff;
  display: none;
} /* 滑轨两头的监听按钮颜色 */
</style>