<template>
  <div class="app-container">
    <el-row :gutter="24">
      <el-col :span="5">
        <div
          class="mg-box"
          style="margin-right: 0px"
          :style="{ height: treeHeightValue + 'px' }"
        >
          <div class="mg-tit-bar">
            <el-button
              type="primary"
              @click="addClick"
              style="align-self: center"
            >
              添加权限
            </el-button>
          </div>
          <div class="mg-con-box pd-20">
            <el-select
              class="mg-b-10"
              v-model="appId"
              placeholder="请选择系统层级"
              @change="changeApp"
            >
              <el-option-group
                v-for="item in appGrouplist"
                :key="item.sysName"
                :label="item.sysName"
              >
                <el-option
                  v-for="app in item.apps"
                  :key="app.appId"
                  :label="app.appName"
                  :value="app.appId"
                >
                </el-option>
              </el-option-group>
            </el-select>
            <div
              class="el-treecon"
              :style="{ height: treeHeightValue - 129 + 'px' }"
            >
              <el-tree
                :data="nodeTree"
                :props="defaultProps"
                highlight-current
                accordion
                node-key="id"
                @node-click="handleNodeClick"
              >
                <span class="custom-tree-node" slot-scope="{ node, data }">
                  <template v-if="data.menuId">
                    <i class="el-icon-lock" style="color: #409eff"></i>
                  </template>
                  <span
                    v-if="data.menuId"
                    style="color: #409eff"
                    class="mg-l-5"
                    >{{ node.label }}</span
                  >
                  <span v-else>{{ node.label }}</span>
                </span>
              </el-tree>
            </div>
          </div>
        </div>
      </el-col>
      <el-col :span="19" style="padding-left: 0px">
        <div class="mg-box" ref="rightCon">
          <div class="mg-tit-bar">
            <h1>{{ this.$route.meta.title }}</h1>
          </div>

          <div
            v-if="!(this.form.id || this.add)"
            class="mg-edit-box mg-t-20"
            style="height: 35px; color: #606266"
          >
            请选中末级菜单后，点击添加权限，或者点击权限进行编辑
          </div>
          <div v-if="this.form.id || this.add" class="mg-edit-box wd-800">
            <el-form
              ref="form"
              :model="form"
              :rules="rules"
              label-width="150px"
              size="large"
              style="margin-top: 20px"
            >
              <el-form-item label="菜单类型">
                <span>{{ config.permissionType == 1 ? "标准" : "定制" }}</span>
              </el-form-item>
              <el-form-item
                v-if="config.permissionType != 1"
                label="项目类型"
                prop="configType"
              >
                <el-radio-group
                  v-model="config.configType"
                  :disabled="config.id > 0"
                >
                  <el-radio :label="1">集团</el-radio>
                  <el-radio :label="2">单项目</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item
                v-if="config.configType == 2"
                label="所属项目"
                prop="mallId"
              >
                <el-select
                  v-model="config.mallId"
                  style="width: 50%"
                  clearable
                  placeholder="请选择项目"
                  filterable
                  @change="selectMall"
                  :disabled="config.id > 0"
                >
                  <el-option
                    v-for="item in mallBriList"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
              <el-form-item
                v-if="config.configType == 1"
                label="所属集团"
                prop="mallGroupId"
              >
                <el-select
                  v-model="config.mallGroupId"
                  style="width: 50%"
                  clearable
                  placeholder="请选择集团"
                  filterable
                  @change="selectMallGroup"
                  :disabled="config.id > 0"
                >
                  <el-option
                    v-for="item in groupBriList"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="权限名称" prop="name">
                <el-input v-model="form.name" style="width: 555px"></el-input>
              </el-form-item>
              <el-form-item label="备注说明" prop="desc">
                <el-input v-model="form.desc" style="width: 255px"></el-input>
              </el-form-item>
              <el-form-item label="所属权限" prop="permissionIdList">
                <el-input
                  style="width: 555px"
                  @focus="showPermission(form.siteIdList, form.permissions)"
                  :value="form.permissionDesc"
                ></el-input>
              </el-form-item>
              <el-form-item>
                <el-button type="primary" @click="save">保存</el-button>
                <el-button @click="resetForm">重置</el-button>
                <el-button
                  v-if="checkPermission('SysPermissionDelete')"
                  @click="deleteSysPermission"
                  >删除</el-button
                >
              </el-form-item>
            </el-form>
          </div>
        </div>
      </el-col>
    </el-row>
    <SelectPermission
      ref="SelectPermission"
      :visible.sync="dialgVisable"
      :multiple="true"
    ></SelectPermission>
  </div>
</template>

<script>
import SelectPermission from "@/components/Permission/SelectPermission";
import { getSysAppList, getListByAppId2 } from "@/api/menu2";
import {
  saveSysPermission,
  getSysPermissionById,
  deleteSysPermissionById,
  saveSysPermissionConfig,
  getSysPermissionConfigById,
} from "@/api/syspermission";
import { getMallBriList } from "@/api/mp/mall";
import { getGroupBriList } from "@/api/mp/group";
export default {
  components: {
    SelectPermission,
  },
  mounted() {
    this.loadData();
    var configId = this.$route.query.configId;
    if (configId) {
      this.loadConfig(configId);
    }
    this.treeHeight = this.$refs.rightCon.offsetHeight;
  },
  computed: {
    treeHeight: {
      get() {
        return this.$refs.rightCon.offsetHeight;
      },
      set(val) {
        this.treeHeightValue = val;
      },
    },
  },
  data() {
    return {
      form: {
        id: null,
        name: null,
        desc: null,
        permissionIdList: null,
        permissionDesc: null,
        siteIdList: null,
      },
      rules: {
        name: [{ required: true, message: "请输入菜单标题", trigger: "blur" }],
        desc: [{ required: true, message: "请输入菜单备注", trigger: "blur" }],
        permissionIdList: [
          { required: true, message: "请选择权限", trigger: "blur" },
        ],
      },
      applist: null,
      appGrouplist:null,
      selectApp: null,
      appId: null,
      selectMenu: null,
      nodeTree: [],
      defaultProps: {
        children: "children",
        label: "name",
        id: "id",
      },
      expendId: [],

      add: false,
      mallBriList: null,
      groupBriList: null,
      prodBriList: null,

      dialgVisable: false,
      treeHeightValue: "",

      config: {
        id: null,
        mallId: null,
        mallName: null,
        mallGroupId: null,
        mllGroupName: null,
        configType: 1,
        permissionType: 2,
      },
    };
  },
  methods: {
    async loadData() {
      //加载项目下拉数据
      getMallBriList().then((res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.mallBriList = res.d.data;
        }
      });
      //加载集团下拉数据
      getGroupBriList().then((res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.groupBriList = res.d.data;
        }
      });
      //加载系统层级下拉列表
      getSysAppList().then((res) => {
        var sysOptions = [];
        if (res && res.d) {
          res.d.forEach((app) => {
            var sysName = app.sysName;
            var sysOption = sysOptions.filter((x) => x.sysName == sysName)[0];
            if (!sysOption) {
              sysOption = { sysName: sysName, apps: [] };
              sysOptions.push(sysOption);
            }
            sysOption.apps.push(app);
          });
          this.applist = res.d;
          this.appGrouplist = sysOptions;
        }
      });
    },
    async loadConfig(id) {
      await getSysPermissionConfigById(id).then((res) => {
        if (res && res.d) {
          this.config = res.d;
        }
      });
    },
    selectMall(id) {
      var mall = this.mallBriList.filter((obj) => {
        return obj.id == id;
      });
      if (mall && mall.length) {
        this.config.mallId = mall[0].id;
        this.config.mallName = mall[0].name;
      }
    },
    selectMallGroup(id) {
      var mallGroup = this.groupBriList.filter((obj) => {
        return obj.id == id;
      });
      if (mallGroup && mallGroup.length) {
        this.config.mallGroupId = mallGroup[0].id;
        this.config.mallGroupName = mallGroup[0].name;
      }
    },
    async changeApp(appId) {
      var res = await getListByAppId2({
        appId: appId,
        permissionConfigId: this.config.id,
      });
      if (res.m == 1 && res.d) {
        this.nodeTree = res.d;
      }
      var selectItem = this.applist.filter((obj) => {
        return obj.appId == appId;
      });
      this.selectApp = selectItem[0];
      this.selectMenu = null;
      this.initializeFrom();
      this.add = false;
    },
    async handleNodeClick(data, attr) {
      if (data.menuId > 0) {
        var res = await getSysPermissionById(data.id);
        if (res && res.d) {
          this.form = {
            id: res.d.id,
            name: res.d.name,
            desc: res.d.desc,
            permissionIdList: res.d.permissionIdList,
            permissionDesc: res.d.permissionNames,
            permissions: res.d.permissions,
            siteIdList: res.d.siteIdList,
          };
        }
        this.add = false;
      } else {
        this.selectMenu = data;
        this.initializeFrom();
        this.add = false;
      }
      this.treeHeight = this.$refs.rightCon.offsetHeight;
    },
    addClick() {
      debugger;
      if (
        this.selectMenu &&
        this.selectMenu.children.filter((x) => {
          return x.menuId == null || x.menuId == 0;
        }).length == 0
      ) {
        this.add = true;
        this.initializeFrom();
      } else {
        this.add = false;
        this.$message({
          message: "请先选中末级菜单，再点击添加权限",
          type: "warning",
        });
      }
    },
    save() {
      this.$refs.form.validate(async (val) => {
        if (val != true) return;
        this.$confirm("确认提交吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true,
        })
          .then(async () => {
            var req = this.form;
            if (!this.config.id) {
              //保存权限配置
              await saveSysPermissionConfig(this.config).then((r) => {
                if (r && r.m == 1) {
                  this.config.id = r.d;
                  req.permissionConfigId = r.d;
                }
              });
            }
            req.appId = this.selectApp.appId;
            req.menuId = this.selectMenu.id;
            req.permissionConfigId = this.config.id;
            req.permissionType = this.config.permissionType;
            var res = await saveSysPermission(req);
            var success = res.m == 1 && res.d;
            var message = res.e;
            var that = this;
            if (success) {
              that.$message({
                type: "success",
                message: "保存成功!",
              });
              await this.changeApp(this.selectApp.appId);
            } else {
              that.$message({
                type: "error",
                message: "保存失败!",
              });
              console.log(message);
            }
          })
          .catch((e) => {
            console.log(e);
          });
      });
    },
    async resetForm() {
      if (this.form.id) {
        var res = await getSysPermissionById(this.form.id);
        if (res.m == 1 && res.d) {
          this.form = {
            id: res.d.id,
            name: res.d.name,
            desc: res.d.desc,
            permissionIdList: res.d.permissionIdList,
            permissionDesc: res.d.permissionNames,
            permissions: res.d.permissions,
            siteIdList: res.d.siteIdList,
          };
        }
      } else {
        this.initializeFrom();
      }
    },
    //初始化form，根据选中的系统和菜单层级赋值
    initializeFrom() {
      this.form = {
        id: null,
        name: null,
        desc: null,
        permissionIdList: null,
        permissionDesc: null,
        permissions: null,
        sitrIdList: null,
      };
    },
    async deleteSysPermission() {
      this.$confirm("确认删除吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
        center: true,
      })
        .then(async () => {
          var res = await deleteSysPermissionById(this.form.id);
          if (res && res.d) {
            this.$message({
              type: "success",
              message: "删除成功!",
            });
          }
          await this.changeApp(this.selectApp.appId);
        })
        .catch((e) => {
          console.log(e);
        });
    },
    showPermission(siteIds, permissionList) {
      debugger;
      this.dialgVisable = true;
      this.$refs.SelectPermission.onOpen(siteIds, permissionList);
    },
    savePermission(siteId, permissions) {
      if (siteId.length) {
        this.form.siteIdList = siteId;
      } else {
        this.form.siteIdList = [siteId];
      }
      if (permissions && permissions.length > 0) {
        this.form.permissionList = permissions;
        this.form.permissionIdList = permissions.map((obj) => {
          return obj.id;
        });
        this.form.permissionDesc = permissions
          .map((obj) => {
            return obj.desc;
          })
          .join();
      }
    },
  },
};
</script>
<style lang="scss" scoped>
.el-treecon {
  overflow: auto;
}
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
::v-deep .avatar-uploader {
  .el-upload {
    border: 1px dashed #d9d9d9;
    &:hover {
      border-color: #409eff;
    }
  }
  .avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 120px;
    height: 120px;
    line-height: 120px;
    text-align: center;
  }
  .avatar {
    width: 120px;
    height: 120px;
    display: block;
  }
}
</style>
