<template>
  <div class="app-container">
    <div class="mg-main">
      <div class="title border-bot">
        {{ title }}
      </div>
      <div class="inner-box">
        <el-form
          ref="formData"
          :model="formData"
          :rules="rules"
          label-width="167px"
        >
          <div class="title"><strong>基础信息</strong></div>
          <el-row>
            <div class="col">
              <el-form-item prop="mallId" label="选择项目：">
                <el-select
                  v-model="formData.mallId"
                  size="small"
                  clearable
                  filterable
                  placeholder="请选择"
                  style="width: 100%"
                  @change="mallChange"
                >
                  <el-option
                    v-for="item in malls"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
            </div>
          </el-row>
          <el-row>
            <div class="col">
              <el-form-item prop="shopIds" label="开户商家：">
                <el-button type="text" @click="dialogSelectInfoVisible = true"
                  >已选择{{ formData.shopIds.length }}家商户</el-button
                >
              </el-form-item>
            </div>
            <div class="col">
              <el-form-item prop="notRepeat">
                <el-checkbox
                  v-model="formData.notRepeat"
                  size="small"
                  placeholder="请选择"
                  label="已有账号的商家不开户"
                  style="width: 100%"
              /></el-form-item>
            </div>
          </el-row>
          <div v-if="roleList !== null" class="title">
            <strong>选择角色</strong>
          </div>
          <div class="inner-table-box" style="padding-left: 20px">
            <el-collapse v-model="activeNames">
              <el-collapse-item
                v-if="
                  roleList &&
                  roleList.currencyRole &&
                  roleList.currencyRole.length > 0
                "
                class="tab-main"
                title="通用角色"
                name="通用角色"
              >
                <div class="tab-body">
                  <div
                    v-for="role in roleList.currencyRole"
                    :key="role.id"
                    class="tab-item item-tags"
                    :class="{ active: role.check, grey: !role.enable }"
                    @click="clickRole(role)"
                  >
                    <el-tooltip
                      class="item"
                      effect="dark"
                      :content="role.desc ? role.desc : role.name"
                      placement="top"
                    >
                      <div class="span">
                        <span>{{ role.name }}</span>
                      </div>
                    </el-tooltip>
                  </div>
                </div>
              </el-collapse-item>
            </el-collapse>
            <el-collapse
              v-if="roleList && roleList.mallGroupRole"
              v-model="activeNames"
            >
              <el-collapse-item
                v-for="(groupRole, key) in roleList.mallGroupRole"
                :key="key"
                class="tab-main"
                :title="'集团角色：' + key"
                :name="'集团角色：' + key"
              >
                <div class="tab-body">
                  <div
                    v-for="role in groupRole"
                    :key="role.id"
                    class="tab-item item-tags"
                    :class="{ active: role.check, grey: !role.enable }"
                    @click="clickRole(role)"
                  >
                    <el-tooltip
                      class="item"
                      effect="dark"
                      :content="role.desc === '' ? role.name : role.desc"
                      placement="top"
                    >
                      <div class="span">
                        <span>{{ role.name }}</span>
                      </div>
                    </el-tooltip>
                  </div>
                </div>
              </el-collapse-item>
            </el-collapse>
            <el-collapse
              v-if="roleList && roleList.mallRole"
              v-model="activeNames"
            >
              <el-collapse-item
                v-for="(mallRole, key) in roleList.mallRole"
                :key="key"
                class="tab-main"
                :title="'项目角色：' + key"
                :name="'项目角色：' + key"
              >
                <div class="tab-body">
                  <div
                    v-for="role in mallRole"
                    :key="role.id"
                    class="tab-item item-tags"
                    :class="{ active: role.check, grey: !role.enable }"
                    @click="clickRole(role)"
                  >
                    <el-tooltip
                      class="item"
                      effect="dark"
                      :content="role.desc === '' ? role.name : role.desc"
                      placement="top"
                    >
                      <div class="span">
                        <span>{{ role.name }}</span>
                      </div>
                    </el-tooltip>
                  </div>
                </div>
              </el-collapse-item>
            </el-collapse>
            <div class="btns">
              <el-button type="primary" size="small" @click="save()"
                >确认</el-button
              >
              <el-button size="small" @click="reset()">重置</el-button>
            </div>
          </div>
        </el-form>
      </div>
    </div>
    <el-dialog
      :title="'适用商户选择'"
      :visible.sync="dialogSelectInfoVisible"
      width="800px;"
    >
      <iframe
        v-if="dialogSelectInfoVisible"
        ref="iframewindow"
        :src="siteHost + 'a/commpage/shop?mallId=' + formData.mallId"
        style="
          width: 100%;
          min-height: 500px;
          border: 0 none;
          overflow-y: scroll;
        "
        @load="loadHandle"
      />
    </el-dialog>
  </div>
</template>

<script>
import {
  batchAddApi,
  getMallApi,
  getShopApi,
  loaddingRoleApi,
} from "@/api/account/edit";
import { MessageBox } from "element-ui";
import config from "@/utils/config";
export default {
  data() {
    return {
      formData: {
        mallId: null,
        shopIds: [],
        notRepeat: true,
        roleIds: [],
      },
      rules: {
        mallId: [{ required: true, trigger: "change", message: "请选择项目" }],
        shopIds: [
          { required: true, trigger: "change", message: "请选择开户商家" },
        ],
        roleIds: [{ required: true, trigger: "change", message: "请选择角色" }],
      },
      platformRequest: {
        pageIndex: 1,
        pageSize: 2000,
      },
      loadingRoleRequest: {
        mallIds: [],
      },
      malls: [],
      shops: [],
      roleList: null,
      selectRoles: [],
      activeNames: [],
      title: "批量开账号",
      dialogSelectInfoVisible: false,
      siteHost: "",
    };
  },
  created() {
    this.getMallList();
    this.loaddingRole();
    this.siteHost = config.mpBase;
  },
  mounted() {
    this.getMessage();
  },
  methods: {
    // 重置
    reset() {
      Object.assign(this.formData, this.$options.data().formData);
      this.loaddingRole();
    },
    async mallChange() {
      this.getShopList();
      this.loaddingRole();
    },
    // 加载项目
    async getMallList() {
      this.malls = [];
      try {
        await getMallApi().then((res) => {
          if (res.m === 1) {
            this.malls = res.d;
          }
        });
      } catch (e) {
        this.malls = [];
      }
    },
    async getShopList() {
      if (!this.formData.mallId) {
        return;
      }
      this.platformRequest.mallIds = [this.formData.mallId];
      try {
        const res = await getShopApi(this.platformRequest);

        if (res.m === 1) {
          this.shops = res.d;
        } else {
          this.shops = [];
        }
      } catch (e) {
        this.shops = [];
      }
    },
    // 加载角色
    async loaddingRole() {
      try {
        if (this.formData.mallId) {
          this.loadingRoleRequest.mallIds = [this.formData.mallId];
        }

        const res = await loaddingRoleApi(this.loadingRoleRequest);

        if (res.m === 1) {
          this.roleList = res.d;
          this.activeNames = ["通用角色"];
          for (var key1 in res.d.mallGroupRole) {
            this.activeNames.push("集团角色：" + key1);
          }
          for (var key2 in res.d.mallRole) {
            this.activeNames.push("项目角色：" + key2);
          }
        }
      } catch (e) {
        this.roleList = null;
      }
    },
    clickRole(role) {
      role.check = !role.check;
      if (role.check) {
        this.formData.roleIds.push(role.id);
      } else {
        var index = this.formData.roleIds.findIndex(function (item) {
          return item === role.id;
        });
        this.formData.roleIds.splice(index, 1);
      }
    },
    async save() {
      this.$refs.formData.validate(async (valid) => {
        if (!(this.formData.roleIds.length > 0)) {
          this.$message({
            message: "请选择角色",
          });
          return;
        }
        if (valid) {
          try {
            const res = await batchAddApi(this.formData);
            debugger;
            if (res.m === 1 && res.d && res.d.userCount) {
              MessageBox.alert(
                "增加帐号：" + res.d.userCount + "个，点击确定下载开户二维码",
                "添加成功",
                {
                  confirmButtonText: "确定",
                }
              ).then(() => {
                this.exportOpenUser(res.d.guid);
              });
            } else {
              MessageBox.alert("选择的商家都已经添加帐号", {
                confirmButtonText: "确定",
              });
            }
          } catch (e) {
            console.log(e);
          }
        }
      });
    },
    exportOpenUser(guid) {
      var params = "?guid=" + guid;
      var baseUrl = config.mpBase;
      var router = "api/pmsn/account/exportOpenUser";
      var url = baseUrl + router + params;
      window.location.href = url;
    },
    loadHandle() {
      if (this.formData.mallId > 0) {
        var searchData = this.formData.shopIds;
        this.$refs.iframewindow.contentWindow.postMessage(
          {
            type: "mp-pagemessage",
            fromSource: { searchData },
          },
          "*"
        );
      }
    },

    getMessage() {
      window.addEventListener("message", (e) => {
        this.dialogSelectInfoVisible = false;
        const { type, fromSource } = e.data;
        if (type === "mp-shopmessage") {
          this.formData.shopIds = fromSource;
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-main {
  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }
  .border-bot {
    border-bottom: 1px solid #ccc;
  }
  .inner-box {
    padding: 20px;
    font-size: 14px;
    ::v-deep .el-input--small .el-input__inner {
      height: 40px;
      line-height: 40px;
    }
    ::v-deep .el-form-item__content {
      width: 235px;
      max-width: 100%;
    }
    .col {
      display: inline-block;
    }
  }
  ::v-deep .el-dialog__header {
    border-bottom: 1px solid #eee;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #eee;
  }
  .inner-table-box {
    margin-top: 20px;
    .tab-main {
      border-left: 1px solid #dcdfe6;
      border-right: 1px solid #dcdfe6;
      border-radius: 2px;
    }
    .btns {
      margin-top: 20px;
    }
    ::v-deep .el-collapse-item__header {
      line-height: 47px;
      padding: 0 15px;
      background: #f5f7fa;
      border-bottom: 1px solid #dcdfe6;
    }
    .tab-body {
      padding: 20px;
      .tab-item {
        display: inline-block;
        margin-right: 10px;
        margin-bottom: 10px;
        cursor: pointer;
        &.item-tags {
          border: 1px solid #e4e7ed;
          border-radius: 4px;
          width: 130px;
          height: 34px;
          text-align: center;
          overflow: hidden;
          font-size: 12px;
        }
        .span {
          display: flex;
          flex-direction: column;
          justify-content: center;
          height: 100%;
          padding: 2px 0;
        }
        span {
          line-height: 1;
        }
        &.active {
          color: #3aa0ff;
          border-color: #3aa0ff;
        }
        &.grey {
          opacity: 0.5;
          background: #f5f5f5;
        }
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
    }
    ::v-deep .el-tabs__header {
      display: none;
    }
  }
}
</style>
