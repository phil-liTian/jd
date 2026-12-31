<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box" />
        <div class="btns-box-custom">
          <el-button size="small" type="primary" plain @click="insertHandle()">新增</el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="ID" min-width="140" />
              <el-table-column prop="reason" label="冻结原因" min-width="180" />
              <el-table-column prop="updater" label="最后更新人" min-width="160" />
              <el-table-column prop="updateTime" label="更新时间" min-width="160" />
              <el-table-column prop="bizStatus" label="状态" min-width="120">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">
                    {{ bizStatus[scope.row.bizStatus] }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="操作" min-width="140" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="showDialog(scope.row.id, scope.row.reason)"
                  >
                    编辑
                  </el-button>
                  <el-button
                    v-if="scope.row.bizStatus === 2"
                    type="text"
                    size="small"
                    @click="bizStatusHandle(scope.row.id, 1)"
                  >
                    启用
                  </el-button>
                  <el-button
                    v-if="scope.row.bizStatus === 1"
                    type="text"
                    size="small"
                    @click="bizStatusHandle(scope.row.id, 2)"
                  >
                    禁用
                  </el-button>
                  <el-button
                    v-if="scope.row.bizStatus != 3"
                    type="text"
                    size="small"
                    @click="bizStatusHandle(scope.row.id, 3)"
                  >
                    删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>
      </div>
    </div>

    <el-dialog :title="dialogTitle" :visible.sync="dialogFormVisible" width="500px">
      <el-form ref="form" :model="form" :rules="rules" @submit.native.prevent>
        <el-form-item label="冻结备注" label-width="80px" prop="reason">
          <el-input v-model.trim="form.reason" autocomplete="off" maxlength="15" show-word-limit />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取 消</el-button>
        <el-button :disabled="disabled" type="primary" @click="insertOrUpdateHandle()"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  insertFreezeReason,
  updateFreezeReason,
  getFreezeReasonList,
  updateFreezeReasonBizStatus
} from "@/api/memberpool";
import { bizStatus, statusClass, originSystem, dataSource } from "@/utils/enum";

export default {
  name: "",
  props: {},
  data() {
    return {
      form: {},
      // 新增按钮状态
      disabled: false,
      dialogTitle: "",
      dialogFormVisible: false,
      total: 0,
      loading: false,
      tableData: [],
      contentHeight: window.innerHeight - 150,
      bizStatus,
      statusClass,
      rules: {
        reason: [{ required: true, message: "请输入冻结备注", trigger: "blur" }]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  watch: {},
  activated() {},
  created() {
    this.getList();
  },
  mounted() {},
  methods: {
    insertHandle() {
      // 重置表单内容
      this.form = {};
      this.dialogTitle = "新增冻结备注";
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.form.clearValidate();
      });
    },
    handleClose() {
      this.dialogFormVisible = false;
    },
    // 查询列表
    getList() {
      this.loading = true;
      getFreezeReasonList({ projectId: this.projectId })
        .then(res => {
          this.loading = false;
          const { bizCode, data, msg } = res || {};
          if (bizCode === 1) {
            this.tableData = data;
          } else {
            this.$message({
              type: "warning",
              message: msg
            });
          }
        })
        .catch(() => {
          this.loading = false;
        });
    },
    // 新增或编辑
    insertOrUpdateHandle() {
      this.$refs.form.validate(valid => {
        if (valid) {
          // 编辑
          if (this.form.id && this.form.id > 0) {
            this.update();
          } else {
            // 新增
            this.insert();
          }
        }
      });
    },
    // 新增
    insert() {
      this.disabled = true;

      const data = { projectId: this.projectId, reason: this.form.reason };
      insertFreezeReason(data)
        .then(res => {
          const { bizCode, msg } = res || {};
          if (bizCode === 1) {
            this.handleClose();
            this.getList();
            this.$message({
              type: "success",
              message: "新增成功"
            });
          } else {
            this.$message({
              type: "warning",
              message: msg
            });
          }
        })
        .finally(() => {
          this.disabled = false;
        });
    },
    // 编辑
    update() {
      const data = { id: this.form.id, reason: this.form.reason };
      updateFreezeReason(data).then(res => {
        const { bizCode, msg } = res || {};
        if (bizCode === 1) {
          this.handleClose();
          this.getList();
          this.$message({
            type: "success",
            message: "编辑成功"
          });
        } else {
          this.$message({
            type: "warning",
            message: msg
          });
        }
      });
    },
    // 取消
    cancelHandle() {
      this.handleClose();
    },
    showDialog(id, reason) {
      this.form = { id, reason };
      this.dialogTitle = "编辑冻结备注";
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.form.clearValidate();
      });
    },
    // 启用，禁用，删除
    bizStatusHandle(id, bizStatus) {
      let tip = "启用";
      switch (bizStatus) {
        case 2:
          tip = "禁用";
          break;
        case 3:
          tip = "删除";
          break;
      }
      this.$confirm("是否确认" + tip + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateFreezeReasonBizStatus({ id, bizStatus }).then(res => {
            const { bizCode, msg } = res || {};
            if (bizCode === 1) {
              this.getList();
              this.$message({
                type: "success",
                message: "操作成功"
              });
            } else {
              this.$message({
                type: "warning",
                message: msg
              });
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消"
          });
        });
    }
  }
};
</script>
<style scoped>
.btns-box-custom {
  margin: 0 20px;
  padding: 0 0 20px 0;
}
</style>
