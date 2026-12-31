<template>
  <div class="app-container">
    <div class="mg-main mg-box">
      <el-form
        ref="Form"
        :model="formData"
        label-width="170px"
        :rules="formRules"
        size="large"
      >
        <page-head :name="$route.meta.title" :link="-1" />
        <div class="inner-box border-bot">
          <el-form-item label="角色类型" prop="role">
            <el-radio-group v-model="formData.role" :disabled="roleDisabled">
              <el-radio v-if="checkUserAddRole(1)" :label="1"
                >通用角色</el-radio
              >
              <el-radio v-if="checkUserAddRole(2)" :label="2"
                >集团角色</el-radio
              >
              <el-radio v-if="checkUserAddRole(3)" :label="3"
                >商场角色</el-radio
              >
            </el-radio-group>
          </el-form-item>
          <el-form-item
            v-if="formData.role == 2"
            label="所属集团"
            prop="groupId"
            :rules="[{ required: true, message: '必填', trigger: 'blur' }]"
          >
            <el-select
              v-model="formData.groupId"
              class="wd-300"
              placeholder="请选择"
              clearable
              filterable
              :disabled="groupDisabled"
            >
              <el-option
                v-for="item in groupIds"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="formData.role == 3"
            label="所属商场"
            prop="mallId"
            :rules="[{ required: true, message: '必填', trigger: 'blur' }]"
          >
            <el-select
              v-model="formData.mallId"
              class="wd-300"
              clearable
              placeholder="请选择"
              filterable
              :disabled="mallDisabled"
            >
              <el-option
                v-for="item in mallIds"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="角色名称" prop="name">
            <el-input
              v-model="formData.name"
              :disabled="nameDisabled"
              style="width: 300px"
              placeholder="请输入"
            />
          </el-form-item>
          <el-form-item label="角色描述" prop="desc">
            <el-input
              v-model="formData.desc"
              style="width: 300px"
              placeholder="请输入"
            />
          </el-form-item>
          <el-form-item label="选择站点" prop="state">
            <el-select
              v-model="group.checkList"
              multiple
              filterable
              placeholder="请选择站点"
              class="wd-300"
              @change="stateChangeHandle"
            >
              <el-option
                v-for="item in siteIds"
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
              v-for="(item, index) in options"
              :key="index"
              class="tab-main mg-b-20"
            >
              <div class="tab-head">
                <strong>{{ getStateVal(item.siteId) }}</strong>
                <el-checkbox
                  v-if="optionsAll[item.siteId].length"
                  v-model="checkAll[item.siteId]"
                  :indeterminate="checkIndeter[item.siteId]"
                  @change="selectAllHandle(item.siteId, $event)"
                  >全选</el-checkbox
                >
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
                  <div class="tab-row-content">
                    <div
                      v-for="(itemSec, indexSec) in _item.children"
                      :key="indexSec"
                      class="tab-row-item"
                    >
                      <el-tooltip
                        class="item"
                        effect="dark"
                        :content="itemSec.desc"
                        placement="top"
                      >
                        <el-checkbox-group
                          v-model="dataModel[item.siteId]"
                          @change="singleHandle(item.siteId)"
                        >
                          <el-checkbox
                            v-if="
                              userType === 1 || checkPermission(itemSec.name)
                            "
                            :label="itemSec.id"
                            >{{ itemSec.desc }}</el-checkbox
                          >
                          <el-checkbox-button
                            v-else
                            :label="itemSec.id"
                            disabled
                            >{{ itemSec.desc }}</el-checkbox-button
                          >
                        </el-checkbox-group>
                      </el-tooltip>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
        <el-form-item label-width="190px">
          <el-button type="primary" @click="save">保存</el-button>
          <el-button icon="el-icon-solid" @click="clearForm">重置</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import {
  getSiteListApi,
  getPermissionListApi,
} from "@/api/permission/permission";
import { insertRoleApi, updateRoleApi, getRoleApi } from "@/api/role/role";
import { getMallListApi, getGroupListApi } from "@/api/authconfig/login";
import { Store } from "vuex";
export default {
  name: "EditRole",
  data() {
    return {
      formData: { state: [1] },
      formRules: {
        role: [{ required: true, message: "必填", trigger: "change" }],
        name: [{ required: true, message: "必填", trigger: "change" }],
        state: [{ required: true, message: "必填", trigger: "change" }],
      },
      role: "",
      name: "",
      desc: "",
      dataModel: {},
      checkAll: {},
      optionsAll: {},
      checkIndeter: {},
      siteIds: [],
      options: [],
      defaultProps: {
        children: "children",
        label: "label",
      },
      group: {
        dialogVisible: false,
        search: "",
        checkList: [1],
      },
      rules: {
        name: [],
      },
      tagType: "info",
      groupDisabled: false,
      mallDisabled: false,
      nameDisabled: false,
      roleDisabled: false,
      groupIds: [],
      mallIds: [],
      userType: 0,
    };
  },
  created() {
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name:"noauth",
      });
    }
    this.getGroupList();
    this.getMallList();
    this.getSiteList();
  },
  methods: {
    checkUserAddRole(roleType) {
      this.userType = this.$store.getters.userType;
      if (roleType === 1) {
        // 仅内部用户展示通用角色按钮
        return this.userType === 1;
      }
      if (roleType === 2) {
        // 仅内部用户、运营用户、集团用户展示集团角色按钮
        return (
          this.userType === 1 || this.userType === 6 || this.userType === 8
        );
      }
      if (roleType === 3) {
        // 仅内部用户、运营用户、集团用户、商场用户展示商场角色按钮
        return (
          this.userType === 1 ||
          this.userType === 6 ||
          this.userType === 8 ||
          this.userType === 2 ||
          this.userType === 4
        );
      }
    },
    // 单选
    singleHandle(siteId) {
      const { optionsAll, dataModel } = this;
      if (optionsAll[siteId].length == dataModel[siteId].length) {
        this.checkAll[siteId] = true;
      } else {
        this.checkAll[siteId] = false;
      }
    },
    // 全选
    selectAllHandle(siteId, checked) {
      const { dataModel, optionsAll } = this;
      this.dataModel[siteId] = checked ? optionsAll[siteId] : [];
    },
    async setData() {
      const id = this.$route.query && this.$route.query.ID;
      const isCopy = this.$route.query && this.$route.query.IsCopy;
      if (id) {
        this.getRole(id);
        this.groupDisabled = false;
        this.mallDisabled = false;
        this.roleDisabled = true;
        if (!isCopy) {
          this.id = id;
          this.nameDisabled = true;
        } else {
          this.nameDisabled = false;
        }
      } else {
        this.formData = { state: [1] };
        this.getPermissionList();
      }
    },
    save() {
      this.$refs.Form.validate((val) => {
        if (val) {
          if (!this.id) {
            this.insertRole();
          } else {
            this.updateRole(this.id);
          }
        }
      });
    },
    clearForm() {
      this.setData();
    },
    // 获取所有站点的权限
    getPermissionList(permissions) {
      const requestData = { siteIds: this.formData.state };
      const id = this.$route.query && this.$route.query.ID;
      const isCopy = this.$route.query && this.$route.query.IsCopy;
      if (!isCopy) {
        requestData.roleId = id;
      }
      getPermissionListApi(requestData).then((res = {}) => {
        const data = res.d || [];
        this.options = data;

        if (!data.length) {
          return;
        }

        // 先清空所有的数据
        for (const key in this.optionsAll) {
          this.optionsAll[key] = [];
        }

        const currentUserPermissions = this.$store.getters.roles;
        var isInnerUser = this.$store.getters.userType === 1;

        // 获取所有复选框的值
        data.forEach((site) => {
          site.group.forEach((group) => {
            group.children.forEach((option) => {
              var hasPermission =
                isInnerUser ||
                currentUserPermissions.some((role) => {
                  return role.Name === option.name;
                });
              if (hasPermission) {
                this.optionsAll[site.siteId].push(option.id);
              }
            });
          });
        });

        this.dataModel = this.getDetailPermission(isCopy, permissions);

        // 初始化全选按钮是否选中
        const { siteIds, optionsAll, dataModel } = this;
        siteIds.forEach((item) => {
          if (optionsAll[item.id].length == dataModel[item.id].length) {
            this.checkAll[item.id] = true;
          } else {
            this.checkAll[item.id] = false;
          }
        });
      });
    },
    getSiteList() {
      getSiteListApi().then((res) => {
        const { m, d } = res;
        if (m == 1) {
          const data = d || [];
          this.siteIds = data;
          if (data.length) {
            data.forEach((item) => {
              this.$set(this.dataModel, item.id, []);
              this.$set(this.checkAll, [item.id], false);
              this.$set(this.checkIndeter, [item.id], false);
              this.$set(this.optionsAll, [item.id], []);
            });
          }
          this.setData();
        }
      });
    },
    // 选择站点
    stateChangeHandle() {
      const { checkList } = this.group;
      const { dataModel } = this;
      const arr = Object.keys(dataModel);

      arr.forEach((item) => {
        if (!checkList.includes(Number(item))) {
          dataModel[item] = [];
        }
      });

      this.dataModel = dataModel;
      this.formData.state = [...checkList];

      this.getPermissionList();
    },
    getStateVal(id) {
      const obj = this.siteIds.find((f) => f.id == id);
      return obj.name || "";
    },
    getRole(id) {
      getRoleApi(id).then((res) => {
        if (res.m === 141) {
          this.$router.push({
            name:"noauth",
          });
        }
        if (res.m === 1) {
          const permissions = res.d.permissions || [];
          const checkSites = [];

          permissions.forEach((item) => {
            checkSites.push(item.siteId);
          });

          this.formData = {
            role: res.d.roleType,
            groupId: res.d.groupId,
            mallId: res.d.mallId,
            name: res.d.name,
            desc: res.d.desc,
            state: checkSites,
          };

          // 初始化选择站点
          this.group.checkList = checkSites;
          this.getPermissionList(permissions);
        }
      });
    },
    async insertRole() {
      try {
        const permissionIds = this.getAllPermission();
        const requestData = {
          roleType: this.formData.role,
          groupId: this.formData.groupId,
          mallId: this.formData.mallId,
          name: this.formData.name,
          desc: this.formData.desc,
          siteIds: this.formData.state,
          permissionIds,
        };
        if (this.formData.role !== 2) {
          this.$delete(requestData, "groupId");
        }
        if (this.formData.role !== 3) {
          this.$delete(requestData, "mallId");
        }
        const res = await insertRoleApi(requestData);
        if (res.d) {
          this.$message({
            message: "保存成功",
            duration: 2000,
            type: "success",
            onClose: () => {
              this.$router.push({
                name: "roleList",
              });
            },
          });
        }
      } catch (e) {}
    },
    // 获取详情权限点
    getDetailPermission(isCopy, result = []) {
      const { dataModel, optionsAll } = this;
      const newobj = {};
      Object.assign(newobj, dataModel);

      if (!result.length) {
        return dataModel;
      }
      result.forEach((item) => {
        const newarr = [];
        const arr = [];
        item.permissionIds.forEach((value) => {
          if (optionsAll[item.siteId].includes(value)) {
            newarr.push(value);
          } else {
            arr.push(value);
          }
        });
        if (!isCopy) {
          newobj[`${item.siteId}-1`] = arr;
        }

        newobj[item.siteId] = newarr;
      });

      return newobj;
    },
    // 获取所有的权限点
    getAllPermission() {
      const { dataModel } = this;
      let arr = Object.values(dataModel);
      arr = arr.flat();
      return arr;
    },
    async updateRole(id) {
      try {
        const permissionIds = this.getAllPermission();
        const requestData = {
          roleType: this.formData.role,
          groupId: this.formData.groupId,
          mallId: this.formData.mallId,
          name: this.formData.name,
          desc: this.formData.desc,
          siteIds: this.formData.state,
          permissionIds,
        };
        if (this.formData.role !== 2) {
          this.$delete(requestData, "groupId");
        }
        if (this.formData.role !== 3) {
          this.$delete(requestData, "mallId");
        }
        const res = await updateRoleApi(id, requestData);

        if (res.d) {
          this.$message({
            message: "保存成功",
            duration: 2000,
            type: "success",
            onClose: () => {
              this.$router.push({
                name: "roleList",
              });
            },
          });
        }
      } catch (e) {}
    },
    async getGroupList() {
      try {
        const res = await getGroupListApi();
        if (res.d) {
          this.groupIds = res.d;
        }
      } catch (e) {
        this.groupIds = [];
      }
    },
    async getMallList() {
      try {
        const res = await getMallListApi();
        if (res.d) {
          this.mallIds = res.d;
        }
      } catch (e) {
        this.mallIds = [];
      }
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
