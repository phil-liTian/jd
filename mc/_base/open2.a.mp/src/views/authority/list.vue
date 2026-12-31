<template>
  <div class="app-container">
    <div class="mg-box mg-main">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-result-box">
        <el-form class="item" size="large" label-width="0px">
          <el-form-item class="mg-t-30">
            <el-button
              v-if="checkPermission('AddAuthorityClassify')"
              type="primary"
              plain
              size="small"
              @click="showAuthorityClassifyDialog"
              >新增权限分类</el-button
            >
            <el-button
              v-if="checkPermission('AddAuthority')"
              type="primary"
              plain
              size="small"
              @click="showAuthorityDialog"
              >新增权限</el-button
            >
          </el-form-item>
        </el-form>

        <div class="inner-table-box">
          <div v-for="(item, index) in authorityList" :key="index" class="tab-main mg-b-20">
            <div class="tab-head">
              <strong>{{ item.name }}</strong>
              <span>
                <el-button
                  type="text"
                  icon="el-icon-edit"
                  v-if="checkPermission('EditAuthorityClassify')"
                  @click="showAuthorityClassifyDialog(item)"
                  >编辑</el-button
                >
                <el-button
                  v-if="checkPermission('DeleteAuthorityClassify')"
                  type="text"
                  icon="el-icon-delete"
                  @click="delAuthorityClassify(item)"
                  >删除</el-button
                >
              </span>
            </div>
            <div class="tab-body">
              <label
                v-for="(child, indexc) in item.authorityDTOList"
                :key="indexc"
                class="label-item mg-r-30"
              >
                {{ child.name }}[{{ child.apiName }}]
                <el-button
                  v-if="checkPermission('EditAuthority')"
                  type="text"
                  icon="el-icon-edit"
                  @click="showAuthorityDialog(child)"
                  >编辑</el-button
                >
                <el-button
                  v-if="checkPermission('DeleteAuthority')"
                  type="text"
                  icon="el-icon-delete"
                  @click="delAuthority(child)"
                  >删除</el-button
                >
              </label>
            </div>
          </div>
        </div>
      </div>
      <el-dialog
        title="新增权限分类"
        :visible.sync="authorityClassify.dialogVisible"
        :before-close="closeAuthorityClassifyDialog"
        :close-on-click-modal="false"
        width="40%"
      >
        <el-form
          ref="authorityClassifyForm"
          :model="authorityClassify.form"
          label-width="120px"
          :rules="authorityClassifyRules"
        >
          <el-form-item prop="name" label="">
            <el-input
              v-model="authorityClassify.form.name"
              class="wd-300"
              placeholder="请输入权限分类名称"
            />
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="authorityClassify.dialogVisible = false">取 消</el-button>
          <el-button type="primary" size="small" @click="saveAuthorityClassify">确 定</el-button>
        </span>
      </el-dialog>

      <el-dialog
        title="新增权限"
        :visible.sync="authority.dialogVisible"
        :before-close="closeAuthorityDialog"
        :close-on-click-modal="false"
        width="40%"
      >
        <el-form
          ref="authorityForm"
          :model="authority.form"
          label-width="120px"
          :rules="authorityRules"
        >
          <el-form-item prop="authorityClassifyID" label="权限分类">
            <el-select
              v-model="authority.form.authorityClassifyID"
              placeholder="请选择权限分类"
              size="small"
              class="wd-300"
              filterable
              clearable
            >
              <el-option
                v-for="item in classifyList"
                :key="item.id"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item prop="name" label="权限名称">
            <el-input v-model="authority.form.name" class="wd-300" placeholder="请输入权限名称" />
          </el-form-item>
          <el-form-item prop="apiName" label="接口名称">
            <el-input
              v-model="authority.form.apiName"
              class="wd-300"
              placeholder="请输入接口名称(例：/coupon/getcoupon/)"
            />
            <el-popover placement="top-start" width="250" trigger="hover" content="">
              <div>
                <p>
                  接口名称应以/开头和结尾，全部小写，且不包含中间的版本号(V1、V2等)。例如/coupon/getcoupon/
                </p>
              </div>
              <i slot="reference" class="el-icon-question mg-l-10"></i>
            </el-popover>
          </el-form-item>
          <el-form-item prop="apiDesc" label="接口描述">
            <el-input
              v-model="authority.form.apiDesc"
              class="wd-300"
              placeholder="请输入接口描述"
            />
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="authority.dialogVisible = false">取 消</el-button>
          <el-button type="primary" size="small" @click="saveAuthority">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import {
  getAuthorityList,
  addAuthority,
  updateAuthority,
  deleteAuthority,
  addAuthorityClassify,
  updateAuthorityClassify,
  deleteAuthorityClassify,
  getAuthorityClassifyList
} from "@/api/authority";
export default {
  name: "authorityList",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  created() {},
  mounted() {
    this.getAuthorityList();
    this.getAuthorityClassifyList();
  },
  data() {
    return {
      authorityList: [],
      classifyList: [],
      authorityClassify: {
        dialogVisible: false,
        form: {
          id: "",
          name: ""
        }
      },
      authorityRules: {
        authorityClassifyID: [
          { required: true, message: "请选择权限分类", trigger: "blur" },
          {
            pattern: /^[0-9a-zA-Z_]{1,}$/,
            message: "参数名只能包含字母、数字或下划线"
          }
        ],
        name: [{ required: true, message: "请输入权限名称", trigger: "blur" }],
        apiName: [
          { required: true, message: "请输入接口名称", trigger: "blur" },
          {
            pattern: /^\/[a-z0-9\/]+\/$/,
            message: "接口名称不符合规则"
          }
        ],
        apiDesc: [{ required: true, message: "请输入接口描述", trigger: "blur" }]
      },
      authorityClassifyRules: {
        name: { required: true, message: "请输入权限分类名称", trigger: "blur" }
      },
      authority: {
        dialogVisible: false,
        form: {
          id: "",
          authorityClassifyID: "",
          name: "",
          apiName: "",
          apiDesc: "",
          isRedirect: true
        }
      }
    };
  },
  methods: {
    async getAuthorityList() {
      let res = await getAuthorityList({});
      this.authorityList = res.d.data;
    },
    async getAuthorityClassifyList() {
      let res = await getAuthorityClassifyList({});
      this.classifyList = res.d.data;
    },
    async saveAuthorityClassify() {
      this.$refs.authorityClassifyForm.validate(val => {
        if (!val) {
          return;
        }

        if (this.authorityClassify.form.id > 0) {
          updateAuthorityClassify(this.authorityClassify.form).then(res => {
            let { bizCode, msg, data } = res.d || {};
            if (bizCode == 1) {
              this.closeAuthorityClassifyDialog();
              this.refresh();
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        } else {
          addAuthorityClassify(this.authorityClassify.form).then(res => {
            let { bizCode, msg, data } = res.d || {};
            if (bizCode == 1) {
              this.closeAuthorityClassifyDialog();
              this.refresh();
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        }
      });
    },
    saveAuthority() {
      this.$refs.authorityForm.validate(val => {
        if (!val) {
          return;
        }

        if (this.authority.form.id > 0) {
          updateAuthority(this.authority.form).then(res => {
            let { bizCode, msg, data } = res.d || {};
            if (bizCode == 1) {
              this.closeAuthorityDialog();
              this.getAuthorityList();
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        } else {
          addAuthority(this.authority.form).then(res => {
            let { bizCode, msg, data } = res.d || {};
            if (bizCode == 1) {
              this.closeAuthorityDialog();
              this.getAuthorityList();
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        }
      });
    },
    showAuthorityClassifyDialog(item) {
      if (item) {
        this.authorityClassify.form = { ...item };
      }

      this.authorityClassify.dialogVisible = true;
    },
    showAuthorityDialog(item) {
      if (item) {
        this.authority.form = { ...item };
      }
      this.authority.dialogVisible = true;
    },
    closeAuthorityDialog() {
      this.authority.dialogVisible = false;
      this.authority.form = this.$options.data().authority.form;
    },
    closeAuthorityClassifyDialog() {
      this.authorityClassify.dialogVisible = false;
      this.authorityClassify.form = this.$options.data().authorityClassify.form;
    },
    delAuthorityClassify(item) {
      this.$confirm("权限分类删除后不可恢复，你确定要删除吗？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        deleteAuthorityClassify({ id: item.id }).then(res => {
          let { bizCode, msg } = res.d || {};
          if (bizCode == 1) {
            this.refresh();
            this.$message.success("删除成功");
          } else {
            this.$message.error(msg);
          }
        });
      });
    },
    delAuthority(item) {
      this.$confirm("权限删除后不可恢复，你确定要删除吗？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        deleteAuthority({ id: item.id }).then(res => {
          let { bizCode, msg } = res.d || {};
          if (bizCode == 1) {
            this.getAuthorityList();
            this.$message.success("删除成功");
          } else {
            this.$message.error(msg);
          }
        });
      });
    },
    refresh() {
      this.getAuthorityList();
      this.getAuthorityClassifyList();
    }
  }
};
</script>

<style lang="scss" scoped>
.mg-main {
  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }
  .label-item {
    display: inline-block;
  }
  .border-bot {
    border-bottom: 1px solid #ccc;
  }
  .inner-box {
    padding: 20px;
    font-size: 14px;
  }
  ::v-deep .el-dialog__header {
    border-bottom: 1px solid #eee;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #eee;
  }
  .inner-table-box {
    .tab-main {
      border: 1px solid #dcdfe6;
      border-radius: 2px;
    }
    .tab-head {
      display: flex;
      justify-content: space-between;
      line-height: 40px;
      padding: 0 20px;
      background: #f5f7fa;
      border-bottom: 1px solid #dcdfe6;
      strong {
        margin-right: 10px;
      }
    }
    .tab-body {
      padding: 20px;
      .functionbtn {
        margin-left: 0px;
        margin-right: 10px;
      }
    }
  }
}
</style>