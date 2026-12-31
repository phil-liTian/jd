<template>
  <div class="mmp-level-main">
    <div class="mmp-l-title">
      <strong>卡等级（生效中）</strong>
      <el-button
        v-if="checkPermission('MemberCardConfigEdit')"
        size="small"
        type="primary"
        :disabled="disabled"
        plain
        @click="addForm.dialogVisible = true"
        >新增</el-button
      >
    </div>
    <div class="mmp-l-table">
      <el-table ref="multipleTable" v-loading="table1.loading" :data="table1.data" stripe>
        <el-table-column prop="id" label="CardTypeID" width="100px" />
        <el-table-column prop="title" label="等级名称" width="100px" />
        <el-table-column prop="cardLevel" label="CardLevel" width="100px" />
        <el-table-column prop="isDefault" label="默认等级" width="100px">
          <template slot-scope="{ row }">
            <span>{{ row.isDefault == 1 ? "是" : "否" }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="creater" label="创建人" />
        <el-table-column prop="createTime" label="创建时间" />
        <el-table-column prop="updater" label="最后修改人" />
        <el-table-column prop="updateTime" label="最后修改时间" />
        <el-table-column v-if="!disabled" label="操作">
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
              @click="showDelete(row)"
              >删除</el-button
            >
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mmp-l-title">
      <strong>卡等级（已删除）</strong>
    </div>
    <div class="mmp-l-table">
      <el-table ref="multipleTable" v-loading="table2.loading" :data="table2.data" stripe>
        <el-table-column prop="id" label="CardTypeID" width="100px" />
        <el-table-column prop="title" label="等级名称" width="100px" />
        <el-table-column prop="cardLevel" label="CardLevel" width="100px" />
        <el-table-column prop="creater" label="创建人" />
        <el-table-column prop="createTime" label="创建时间" />
        <el-table-column prop="updater" label="删除人" />
        <el-table-column prop="updateTime" label="删除时间" />
      </el-table>
    </div>
    <el-dialog
      title="会员等级"
      :visible.sync="addForm.dialogVisible"
      width="600px"
      :before-close="addFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form ref="addForm" :model="addForm" label-width="140px" :rules="formRules">
          <el-form-item label="会员等级Level：" prop="cardLevel">
            <div class="inner-box">
              <el-select v-model="addForm.cardLevel">
                <el-option v-for="item in 20" :key="item" :value="item" :label="item" />
              </el-select>
              <div class="gray-tip">Level数字越小，等级越低，不能有相同Level的等级</div>
            </div>
          </el-form-item>
          <el-form-item label prop="isDefault">
            <el-checkbox v-model="addForm.isDefault" :true-label="1" :false-label="0"
              >是默认等级</el-checkbox
            >
          </el-form-item>
          <el-form-item label="会员等级名称：" prop="title">
            <el-input
              v-model="addForm.title"
              maxlength="20"
              @change="formatName($event, 'addForm')"
            />
            <div class="gray-tip">若后续修改会员等级名称，将会影响数据侧的统计，请慎重修改。</div>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="addFormhandleClose">取 消</el-button>
        <el-button type="primary" :loading="addForm.loading" @click="addMemberLevel"
          >确 定</el-button
        >
      </span>
    </el-dialog>
    <el-dialog
      title="会员等级"
      :visible.sync="editForm.dialogVisible"
      width="600px"
      :before-close="editFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form ref="editForm" :model="editForm" label-width="140px" :rules="formRules">
          <el-form-item label="CardTypeID：" prop="id">
            <span>{{ editForm.id }}</span>
          </el-form-item>
          <el-form-item label="会员等级Level：" prop="cardLevel">
            <div class="inner-box">
              <el-select v-model="editForm.cardLevel" class="wd-300">
                <el-option v-for="item in 20" :key="item" :value="item" :label="item" />
              </el-select>
              <div class="gray-tip">Level数字越小，等级越低，不能有相同Level的等级</div>
            </div>
          </el-form-item>
          <el-form-item label prop="isDefault">
            <el-checkbox v-model="editForm.isDefault" :true-label="1" :false-label="0"
              >是默认等级</el-checkbox
            >
          </el-form-item>
          <el-form-item label="会员等级名称：" prop="title">
            <el-input
              v-model="editForm.title"
              maxlength="20"
              class="wd-300"
              @change="formatName($event, 'editForm')"
            />
            <div class="gray-tip">若后续修改会员等级名称，将会影响数据侧的统计，请慎重修改。</div>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="editFormhandleClose">取 消</el-button>
        <el-button type="primary" :loading="editForm.loading" @click="editMemberLevel"
          >确 定</el-button
        >
      </span>
    </el-dialog>
    <el-dialog
      title="删除会员等级"
      :visible.sync="deleteForm.dialogVisible"
      width="600px"
      :before-close="deleteFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form :model="deleteForm" label-width="140px">
          <el-form-item label="CardTypeID：" prop="id">
            <span>{{ deleteForm.id }}</span>
          </el-form-item>
          <el-form-item label="会员等级Level：" prop="cardLevel">
            <span>{{ deleteForm.cardLevel }}</span>
          </el-form-item>
          <el-form-item label="会员等级名称：" prop="title">
            <span>{{ deleteForm.title }}</span>
          </el-form-item>
          <div class="tip">会员等级删除不可恢复。确定要删除该会员等级？</div>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="deleteFormhandleClose">取 消</el-button>
        <el-button type="primary" :loading="deleteForm.loading" @click="deleteMemberLevel"
          >确 定</el-button
        >
      </span>
    </el-dialog>
  </div>
</template>

<script>
import {
  getMemberCardLevel,
  addMemberLevel,
  editMemberLevel,
  deleteMemberLevel,
  getMemberCardDeleteLevel
} from "@/api/memberpool";
export default {
  name: "Level",
  props: ["id", "disabled"],
  data() {
    return {
      table1: {
        loading: false,
        data: []
      },
      table2: {
        loading: false,
        data: []
      },
      addForm: {
        dialogVisible: false,
        cardLevel: "",
        code: "",
        isDefault: "",
        title: "",
        loading: false
      },
      formRules: {
        cardLevel: [{ required: true, trigger: "change", message: "请选择会员等级Level" }],
        title: [{ required: true, trigger: "blur", message: "请输入会员等级名称" }]
      },
      editForm: {
        dialogVisible: false,
        loading: false,
        cardLevel: "",
        code: "",
        isDefault: "",
        title: "",
        id: ""
      },
      deleteForm: {
        dialogVisible: false,
        loading: false,
        cardLevel: "",
        title: "",
        id: ""
      }
    };
  },
  created() {
    this.getTable1();
    this.getTable2();
  },
  methods: {
    changeEditDefault(val, id) {
      if (val) {
        this.$message({
          type: "info",
          message: "将该会员卡设为新会员等级"
        });
      } else {
        const flag = this.table1.data.some(s => s.isDefault == 1 && id != s.id);
        if (!flag) {
          this.$message.closeAll();
          this.$message({
            type: "error",
            message: "至少有一个默认等级"
          });
          this.$nextTick(() => {
            this.editForm.isDefault = 1;
          });
        }
      }
    },
    formatName(value, type) {
      this[type].title = value.replace(/^\s+|\s+$/g, "");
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
    deleteFormhandleClose() {
      this.deleteForm.dialogVisible = false;
    },
    showEdit(row) {
      Object.assign(this.editForm, row);
      this.editForm.dialogVisible = true;
    },
    showDelete(row) {
      Object.assign(this.deleteForm, row);
      this.deleteForm.dialogVisible = true;
    },
    getTable1() {
      this.table1.loading = true;
      getMemberCardLevel({ businessPoolId: this.id, bizStatus: 1 })
        .then(res => {
          this.table1.loading = false;
          if (res && res.bizCode == 1) {
            this.table1.data = res.data;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.table1.loading = false;
        });
    },
    getTable2() {
      this.table2.loading = true;
      getMemberCardDeleteLevel({ businessPoolId: this.id })
        .then(res => {
          this.table2.loading = false;
          if (res && res.bizCode == 1) {
            this.table2.data = res.data;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.table2.loading = false;
        });
    },
    addMemberLevel() {
      this.$message.closeAll();
      this.$refs.addForm.validate(val => {
        if (val) {
          this.addForm.loading = true;
          // if(!this.table1.data.length) {
          //   this.addForm.isDefault = 1
          // }
          addMemberLevel({
            memberPoolId: this.id,
            cardLevel: this.addForm.cardLevel,
            code: this.addForm.code,
            groupId: this.$store.getters.groupId || this.$route.query.groupId,
            isDefault: this.addForm.isDefault,
            title: this.addForm.title
          })
            .then(res => {
              this.addForm.loading = false;
              if (res && res.bizCode == 1) {
                this.addFormhandleClose();
                this.getTable1();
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
    editMemberLevel() {
      this.$message.closeAll();
      this.$refs.editForm.validate(val => {
        if (val) {
          this.editForm.loading = true;
          editMemberLevel({
            id: this.editForm.id,
            cardLevel: this.editForm.cardLevel,
            code: this.editForm.code,
            isDefault: this.editForm.isDefault,
            title: this.editForm.title
          })
            .then(res => {
              this.editForm.loading = false;
              if (res && res.bizCode == 1) {
                this.editFormhandleClose();
                this.getTable1();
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
    deleteMemberLevel() {
      this.deleteForm.loading = true;
      deleteMemberLevel({
        id: this.deleteForm.id
      })
        .then(res => {
          this.deleteForm.loading = false;
          if (res && res.bizCode == 1) {
            this.deleteFormhandleClose();
            this.getTable1();
            this.getTable2();
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.deleteForm.loading = false;
        });
    }
  }
};
</script>

<style lang="scss" scoped>
.mmp-level-main {
  .mmp-l-title {
    display: flex;
    justify-content: space-between;
    strong {
      line-height: 32px;
      font-size: 16px;
    }
  }
  .mmp-l-table {
    margin: 20px 0 60px;
    ::v-deep .delete-color {
      &.el-button--text {
        color: #f56c6c;
      }
    }
  }
  .inner-box {
    display: inline-block;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #e4e7ed;
  }
  .tip {
    color: #f56c6c;
  }
  .gray-tip {
    color: #a0a0a0;
  }
}
</style>
