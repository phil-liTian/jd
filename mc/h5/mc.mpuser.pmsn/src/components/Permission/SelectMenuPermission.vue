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
                    <div class="tab-row-head">
                      <el-tooltip
                        class="item"
                        effect="dark"
                        :content="_item.desc"
                        placement="top"
                      >
                        <el-button
                          :type="isGroupSelected(_item) ? 'primary' : 'info'"
                          @click="clickGroup(_item)"
                          >{{ _item.desc }}</el-button
                        >
                        <!-- <strong class="group-title" @click="clickGroup(_item)">{{ _item.desc }}</strong> -->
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
  },
  data() {
    return {
      siteIds: [],
      siteList: [],
      permissionData: [],
      checkPermissionList: [],
      checkPermissionIdList: [],
      permissionRequestId: 0,
    };
  },
  async created() {
    await this.getSiteList();
  },
  methods: {
    async onOpen(siteIds, permissions) {
      this.permissionData = [];
      await this.initData(siteIds || [], permissions || []);
      await this.getPermissionList(this.siteIds);
    },
    async initData(siteIds, permissions) {
      if (siteIds && permissions) {
        this.checkPermissionIdList = permissions.map((obj) => obj.id);
        this.siteIds = [...siteIds];
        this.checkPermissionList = [...permissions];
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
          this.siteList = d || [];
        }
      });
    },
    stateChangeHandle(siteIds) {
      const selectedSites = new Set(siteIds);
      const removedPermissionIds = new Set();
      this.permissionData.forEach((site) => {
        if (selectedSites.has(site.siteId)) return;
        (site.group || []).forEach((group) => {
          removedPermissionIds.add(group.id);
          (group.children || []).forEach((child) => removedPermissionIds.add(child.id));
        });
      });
      this.checkPermissionList = this.checkPermissionList.filter((permission) =>
        siteIds.length > 0 &&
        !removedPermissionIds.has(permission.id) &&
        (permission.siteId == null || selectedSites.has(permission.siteId))
      );
      this.checkPermissionIdList = this.checkPermissionList.map((permission) => permission.id);
      this.permissionData = this.permissionData.filter((site) => selectedSites.has(site.siteId));
      this.getPermissionList(siteIds);
    },
    getStateVal(id) {
      const obj = this.siteList.find((f) => f.id == id);
      return obj ? obj.name : "";
    },
    getPermissionList(siteIds) {
      const requestId = ++this.permissionRequestId;
      if (siteIds.length > 0) {
        return getPermissionListApi({ siteIds: [...siteIds] }).then((res = {}) => {
          if (requestId !== this.permissionRequestId) return;
          this.permissionData = res.d || [];
        });
      } else {
        this.permissionData = [];
      }
    },
    clickPermission(permission) {
      const index = this.checkPermissionList.findIndex(
        (obj) => obj.id === permission.id
      );
      if (index > -1) {
        this.checkPermissionList.splice(index, 1);
      } else {
        this.checkPermissionList.push(permission);
      }
      this.checkPermissionIdList = this.checkPermissionList.map((obj) => obj.id);
      this.syncGroupSelection();
    },
    isGroupSelected(_item) {
      return this.checkPermissionIdList.indexOf(_item.id) > -1;
    },
    // 点��分组标题，全选/全取消该组下所有子权限
    clickGroup(_item) {
      const children = _item.children || [];
      const anySelected = children.some(
        (child) => this.checkPermissionIdList.indexOf(child.id) > -1
      );
      const groupIndex = this.checkPermissionList.findIndex((obj) => obj.id === _item.id);
      if (anySelected) {
        // 取消：移除子项和组自身
        children.forEach((child) => {
          const index = this.checkPermissionList.findIndex((obj) => obj.id === child.id);
          if (index > -1) this.checkPermissionList.splice(index, 1);
        });
        if (groupIndex > -1) this.checkPermissionList.splice(groupIndex, 1);
      } else {
        // 选中：添加子项和组自身
        children.forEach((child) => {
          if (this.checkPermissionIdList.indexOf(child.id) === -1) {
            this.checkPermissionList.push(child);
          }
        });
        if (groupIndex === -1) this.checkPermissionList.push(_item);
      }
      this.checkPermissionIdList = this.checkPermissionList.map((obj) => obj.id);
      this.syncGroupSelection();
    },
    // 同步分组选中状态：仅移除已无子项被选中的 group，不主动添加 group 自身
    syncGroupSelection() {
      this.permissionData.forEach((item) => {
        (item.group || []).forEach((group) => {
          const children = group.children || [];
          const groupSelected = children.length > 0 && children.some(
            (child) => this.checkPermissionIdList.indexOf(child.id) > -1
          );
          const groupIndex = this.checkPermissionList.findIndex(
            (obj) => obj.id === group.id
          );
          // 只在无子项被选时移除 group，不主动将 group 加入列表
          if (!groupSelected && groupIndex > -1) {
            this.checkPermissionList.splice(groupIndex, 1);
          }
        });
      });
      console.log('this.checkPermissionList', this.checkPermissionList);
      
      this.checkPermissionIdList = this.checkPermissionList.map((obj) => obj.id);
    },
    save() {
      console.log("this.siteIds", this.siteIds, this.checkPermissionIdList);
      this.$parent.saveMenuPermission(this.siteIds, this.checkPermissionList);
      this.$emit("update:visible", false);
    },
    dilagHide() {
      this.$emit("update:visible", false);
    },
  },
};
</script>

<style lang="scss" scoped>
.group-title {
  cursor: pointer;
  &:hover {
    color: #409eff;
  }
}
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
