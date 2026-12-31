<template>
  <el-dialog
    :title="'选择权限'"
    :visible="visible"
    width="80%"
    :before-close="dilagHide"
  >
    <div class="app-container">
      <div class="mg-main mg-box">
        <el-form ref="Form" label-width="170px" size="large">
          <div class="inner-box border-bot">
            <el-form-item label="选择站点" prop="state">
              <el-select
                v-model="siteIds"
                placeholder="请选择站点"
                class="wd-300"
                :multiple="true"
                @change="stateChangeHandle"
                filterable
                clearable
              >
                <el-option
                  v-for="item in siteList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </div>
          <div class="inner-box">
            <div class="inner-table-box">
              <div
                v-for="(item, index) in permissionData"
                :key="index"
                class="tab-main mg-b-20"
              >
                <div class="tab-head">
                  <strong>{{ getStateVal(item.siteId) }}</strong>
                </div>
                <div class="tab-body">
                  <div
                    v-for="(_item, _index) in item.group"
                    :key="_index"
                    class="tab-row"
                  >
                    <div class="tab-row-head mg-b-10">
                      <el-tooltip
                        class="item"
                        effect="dark"
                        :content="_item.desc"
                        placement="top"
                      >
                        <strong>{{ _item.desc }}</strong>
                      </el-tooltip>
                    </div>
                    <div class="tab-body">
                      <el-tooltip
                        v-for="(child, indexc) in _item.children"
                        :key="indexc"
                        class="item mg-b-10"
                        effect="dark"
                        :content="child.desc"
                        placement="top"
                      >
                        <el-button
                          :type="
                            checkPermissionIdList.indexOf(child.id) > -1
                              ? 'primary'
                              : 'info'
                          "
                          @click="clickPermission(child)"
                          >{{ child.desc }}</el-button
                        >
                      </el-tooltip>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <el-form-item label-width="190px">
            <el-button type="primary" @click="save">保存</el-button>
            <el-button icon="el-icon-solid" @click="dilagHide">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </el-dialog>
</template>

<script>
import {
  getSiteListApi,
  getPermissionListApi,
} from "@/api/permission/permission";
export default {
  props: {
    visible: {
      type: Boolean,
      default: false,
    },
    multiple: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {
      siteIds: [],
      siteList: [],
      permissionData: [],
      checkPermissionList: [],
      checkPermissionIdList: [],
    };
  },
  async created() {
    await this.getSiteList();
  },
  methods: {
    async onOpen(siteIds, permissions) {
      this.siteIds = [];
      this.permissionData = [];
      if (siteIds && siteIds.length > 0) {
        await this.initData(siteIds, permissions);
        await this.getPermissionList(this.siteIds);
      }
    },
    async initData(siteIds, permissions) {
      if (siteIds && permissions) {
        this.checkPermissionIdList = permissions.map((obj) => {
          return obj.id;
        });
        this.siteIds = siteIds;
        this.checkPermissionList = permissions;
      } else {
        this.siteIds = [];
        this.checkPermissionList = [];
        this.checkPermissionIdList = [];
      }
    },

    getSiteList() {
      getSiteListApi().then((res) => {
        const { m, d } = res;
        if (m == 1) {
          const data = d || [];
          this.siteList = data;
        }
      });
    },
    // 选择站点
    stateChangeHandle(siteIds) {
      if (this.multiple == false && siteIds.length > 1) {
        siteIds = [siteIds[1]];
        this.siteIds = siteIds;
      }
      this.getPermissionList(siteIds);

      this.checkPermissionList = [];
      this.checkPermissionIdList = [];
    },
    getStateVal(id) {
      const obj = this.siteList.find((f) => f.id == id);
      return obj.name || "";
    },
    //查询权限
    getPermissionList(siteIds) {
      if (siteIds.length > 0) {
        const requestData = { siteIds: siteIds };
        getPermissionListApi(requestData).then((res = {}) => {
          const data = res.d || [];
          this.permissionData = data;
        });
      } else {
        this.permissionData = [];
      }
    },
    //判断权限点是否选中
    permissionCheck(permission) {
      const index = this.checkPermissionList.findIndex(
        (obj) => obj.id === permission.id
      );
      if (index > -1) {
        return true;
      } else {
        return false;
      }
    },
    clickPermission(permission) {
      const index = this.checkPermissionList.findIndex(
        (obj) => obj.id === permission.id
      );
      if (index > -1) {
        this.checkPermissionList.splice(index, 1);
      } else {
        if (this.multiple) {
          this.checkPermissionList.push(permission);
        } else {
          this.checkPermissionList = [permission];
        }
      }
      this.checkPermissionIdList = this.checkPermissionList.map((obj) => {
        return obj.id;
      });
    },
    save() {
      this.$parent.savePermission(this.siteIds, this.checkPermissionList);
      this.$emit("update:visible", false);
    },

    dilagHide() {
      this.$emit("update:visible", false);
    },
  },
};
</script>

<style lang="scss" scoped>
.tab-body .el-button--info {
  .el-button:focus,
  .el-button:hover {
    background: #fff;
    border: 1px solid #dcdfe6;
    color: #606266;
  }
  background: #fff;
  border: 1px solid #dcdfe6;
  color: #606266;
}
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
    .item {
      margin-bottom: 24px;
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
      border: 1px solid #dcdfe6;
      border-radius: 2px;
    }
    .tab-head {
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
    }
  }
  .check-list {
    ::v-deep .el-checkbox {
      display: block;
      margin-top: 10px;
    }
    .hide {
      display: none;
    }
  }
  .tab-row-content {
    padding-left: 20px;
    .tab-row-item {
      display: inline-block;
      margin-left: 20px;
    }
  }
}
</style>
