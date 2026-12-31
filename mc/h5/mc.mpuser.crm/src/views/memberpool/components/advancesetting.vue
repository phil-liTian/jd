<template>
  <div class="mmp-level-main">
    <el-form :model="form" label-width="170px">
      <div class="mmp-l-title mmp-l-title-bg">
        <strong>升降级默认备注</strong>
      </div>
      
      <!-- 开关开启 -->
      <el-row>
          <el-form-item label="升降级备注配置：">
            <div class="inner-text">
              <el-switch
                v-model="form.isOpenGradeComment"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
                @change="preChangeSwitch"
              />
              <span
                >若开启，则在后台手动调整会员等级时，备注可选择以下配置的标准文案。</span
              >
            </div>
          </el-form-item>
      </el-row>

      <div v-if="form.isOpenGradeComment">
        <el-button
          v-if="checkPermission('MemberCardConfigEdit')"
          size="small"
          type="primary"
          :disabled="disabled"
          plain
          @click="addForm.dialogVisible = true"
          >新增</el-button
        >

        <!-- 备注配置项 -->
        <div class="mmp-l-table">
          <el-table v-loading="table.loading" :data="table.data" stripe>
            <el-table-column prop="id" width="100" label="编号" />
            <el-table-column prop="comment"  label="备注" />
            <el-table-column prop="updater" width="150" label="更新人" />
            <el-table-column prop="updateTime" width="150" label="更新时间" />
            <el-table-column v-if="!disabled"  width="150"  label="操作">
              <template slot-scope="{ row }">
                <el-button
                  v-if="checkPermission('MemberCardConfigEdit')"
                  type="text"
                  size="small"
                  @click="showEdit(row)"
                  >编辑</el-button
                >
                <el-button
                  v-if="checkPermission('MemberCardConfigDelete')"
                  class="delete-color"
                  type="text"
                  size="small"
                  @click="removeRule(row.id)"
                  >删除</el-button
                >
              </template>
          </el-table-column>
          </el-table>
          <div v-if="table.total" class="pg-pagination-box">
            <el-pagination
              :current-page.sync="tableSearchData.pageIndex"
              :page-size="tableSearchData.pageSize"
              layout="total, prev, pager, next"
              :total="table.total"
              @current-change="handleCurrentChange"
            />
          </div>
        </div>
      </div>

      <el-dialog
      title="升降级备注-新增"
      :visible.sync="addForm.dialogVisible"
      width="600px"
      :before-close="addFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form ref="addForm" :model="addForm" label-width="140px" :rules="formRules">
          <el-input
              v-model="addForm.comment"
              maxlength="50"
              type="textarea"
               :rows="3"
            />
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="addFormhandleClose">取 消</el-button>
        <el-button type="primary" :loading="addForm.loading" @click="addComment"
          >确 定</el-button
        >
      </span>
    </el-dialog>
    <el-dialog
      title="升降级备注-编辑"
      :visible.sync="editForm.dialogVisible"
      width="600px"
      :before-close="editFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form ref="editForm" :model="editForm" label-width="140px" :rules="formRules">
          <el-form-item label="ID：" prop="id" hidden>
            <span>{{ editForm.id }}</span>
          </el-form-item>
          <el-input
              v-model="editForm.comment"
              maxlength="50"
              type="textarea"
               :rows="3"
            />
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="editFormhandleClose">取 消</el-button>
        <el-button type="primary" :loading="editForm.loading" @click="editComment"
          >确 定</el-button
        >
      </span>
    </el-dialog>
    
    </el-form>
  </div>
</template>

<script>
import {
  switchGradeComment,
  saveGradeComment,
  removeGradeComment,
  getGradeCommentConfigList,
  getMemberBasicSet,
} from "@/api/memberpool";

export default {
  name: "AdvanceSetting",
  props: ["id", "disabled"],
  data() {
    return {
      loading: false,
      form: {
        isOpenGradeComment: 0,
      },
      table: {
        loading: false,
        total: 0,
        currentPage: 1,
        data: []
      },
      tableSearchData: {
        pageIndex: 1,
        pageSize: 10
      },
      addForm: {
        dialogVisible: false,
        id: "",
        comment: "",
        loading: false
      },
      formRules: {
        comment: [{ required: true, trigger: "blur", message: "请输入备注内容" }]
      },
      editForm: {
        dialogVisible: false,
        id: "",
        comment: "",
        loading: false
      },
    };
  },
  mounted() {
    this.getIsOpenGradeComment();
    this.getGradeCommentConfigList();
  },
  methods: {
    preChangeSwitch(val) {
      const title = val ? "确认是否开启升降级备注配置开关？" : "确认是否关闭升降级备注配置开关？";
      this.$confirm(title, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.changeSwitch();
        })
        .catch(() => {
          this.form.isOpenGradeComment = val == 1 ? 0 : 1;
        });
    },
    // 修改开关
    changeSwitch() {
      this.loading = true;
      const submitData = {
        memberPoolId: this.id,
        isOpenGradeComment: this.form.isOpenGradeComment
      };
      switchGradeComment(submitData).then(res => {
        this.loading = false;
        if (res && res.bizCode == 1) {
          this.$message({
            message: "保存成功",
            type: "success"
          });
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 查询升降级备注配置开关
    getIsOpenGradeComment() {
      getMemberBasicSet({ memberPoolId: this.id }).then(res => {
        if (res && res.bizCode == 1) {
          this.form.isOpenGradeComment = res.data.isOpenGradeComment;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 列表查询
    getGradeCommentConfigList(submitData) {
      this.table.loading = true;
      submitData = submitData || {
        memberPoolId: this.id,
        groupId: this.$store.getters.groupId,
        ...this.tableSearchData
      };
      getGradeCommentConfigList(submitData).then(res => {
        this.table.loading = false;
        if (res && res.bizCode == 1) {
          this.table.data = res.data.list || [];
          this.table.total = res.data.totalCount;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
     // 上一页、下一页
    handleCurrentChange(currentpage) {
      this.tableSearchData.pageIndex = currentpage;
      this.tableSearchData.prePageIndex = currentpage;
      this.getGradeCommentConfigList();
    },

    addFormhandleClose() {
      Object.assign(this.addForm, this.$options.data().addForm);
      this.addForm.dialogVisible = false;
      this.$nextTick(() => {
        this.$refs.addForm.clearValidate();
      });
    },
    editFormhandleClose() {
      this.editForm.dialogVisible = false;
      this.$refs.editForm.clearValidate();
    },
    showEdit(row) {
      Object.assign(this.editForm, row);
      this.editForm.dialogVisible = true;
    },
    addComment() {
      this.$message.closeAll();
      this.$refs.addForm.validate(val => {
        if (val) {
          this.addForm.loading = true;
          saveGradeComment({
            memberPoolId: this.id,
            id: 0,
            comment:  this.addForm.comment,
          })
            .then(res => {
              this.addForm.loading = false;
              if (res && res.bizCode == 1) {
                this.addFormhandleClose();
                this.getGradeCommentConfigList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.addForm.loading = false;
            });
        }
      });
    },
    editComment() {
      this.$message.closeAll();
      this.$refs.editForm.validate(val => {
        if (val) {
          this.editForm.loading = true;
          saveGradeComment({
            memberPoolId: this.id,
            id: this.editForm.id,
            comment:  this.editForm.comment,
          })
            .then(res => {
              this.editForm.loading = false;
              if (res && res.bizCode == 1) {
                this.editFormhandleClose();
                this.getGradeCommentConfigList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.editForm.loading = false;
            });
        }
      });
    },

    removeRule(id) {
      this.$confirm("是否确定删除该备注内容?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {    
          removeGradeComment({
            id: id,
          }).then(res => {
              if (res && res.bizCode == 1) {
               this.$message.success("保存成功");
               this.tableSearchData.pageIndex=1;
               this.tableSearchData.prePageIndex = 1;
              this.getGradeCommentConfigList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.$message.error(err);
            });
      });
    },
    // 备注变更
    commentChangeHangle(index) {
      this.form.gradeCommentList[index].hasChanged=true;
    },
  }
};
</script>

<style lang="scss" scoped>

</style>
