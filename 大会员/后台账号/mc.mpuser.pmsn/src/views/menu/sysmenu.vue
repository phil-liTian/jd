<template>
  <div class="app-container" style="display: flex">
    <div class="mg-box mg-r-10" style="width: 280px">
      <div class="mg-tit-bar">
        <el-button type="primary" @click="addClick" style="align-self: center">
          添加菜单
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
            v-for="item in appGroupList"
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
            ref="treeRef"
            :data="nodeTree"
            :props="defaultProps"
            :render-content="renderContentMedia"
            highlight-current
            accordion
            node-key="id"
            :default-expanded-keys="defaultExpandNodes"
            :current-node-key="currentNodeKey"
            @node-click="handleNodeClick"
          ></el-tree>
        </div>
      </div>
    </div>

    <div class="mg-box" ref="rightCon" style="flex-grow: 1">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div
        v-if="!(this.form.id || this.add)"
        class="mg-edit-box mg-t-20"
        style="height: 35px; color: #606266"
      >
        请选中系统层级后，点击树标签进行编辑，或点击添加菜单
      </div>
      <div
        v-if="this.form.appId && (this.form.id || this.add)"
        class="mg-edit-box wd-800"
      >
        <el-form
          ref="form"
          :model="form"
          :rules="rules"
          label-width="180px"
          size="large"
        >
          <div class="mg-tit-bar" style="height: 55px; margin-bottom: 20px">
            <h1>基础信息</h1>
          </div>
          <el-form-item label="菜单标题" prop="name">
            <el-input v-model="form.name" style="width: 255px"></el-input>
          </el-form-item>
          <el-form-item label="备注说明" prop="desc">
            <el-input v-model="form.desc" style="width: 255px"></el-input>
          </el-form-item>
          <el-form-item label="菜单交互" prop="menuType">
            <el-radio-group
              v-model="form.menuType"
              @change="
                form.target = 1;
                form.url = '';
              "
            >
              <el-radio :label="1">点击打开页面</el-radio>
              <el-radio :label="2">抽屉展示下级菜单</el-radio>
              <!-- <el-radio v-if="!this.form.parentId" :label="3">悬浮展示下级菜单</el-radio> -->
            </el-radio-group>
          </el-form-item>
          <el-form-item
            label="打开方式"
            v-if="this.form.menuType == 1"
            prop="target"
          >
            <el-radio-group v-model="form.target">
              <el-radio :label="1">当前页</el-radio>
              <el-radio :label="2">新窗口</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item
            v-if="this.form.menuType == 1"
            label="页面路径"
            prop="url"
          >
            <el-input v-model="form.url" style="width: 555px"></el-input>
          </el-form-item>
          <el-form-item label="菜单图标" prop="icon">
            <el-upload
              action="#"
              :show-file-list="false"
              class="avatar-uploader"
              :http-request="uploadIcon"
            >
              <img
                v-if="form.icon"
                :src="form.img"
                class="avatar"
                alt
                width="100%"
              />
              <i v-else class="el-icon-plus avatar-uploader-icon" />
              <div slot="tip" class="el-upload__tip">
                注:请上传70px*30px的PNG格式图片
              </div>
            </el-upload>
            <span v-if="form.img" @click="handleRemove">
              <i class="el-icon-delete"></i>
            </span>
          </el-form-item>
          <el-form-item label="菜单权限" prop="permissionIdList">
            <el-input
              style="width: 485px; float: left; position: relative"
              @focus="showPermission(form.siteIdList, permissionList)"
              :value="permissionDescList"
            ></el-input>
            <el-link
              style="float: right; position: relative"
              type="primary"
              :underline="false"
              @click="openPermission"
              >新增权限</el-link
            >
          </el-form-item>
          <el-form-item label="菜单排序" prop="rank">
            <el-input v-model="form.rank" style="width: 255px"></el-input>
            <div style="color: #c0c4cc; line-height: 22px; width: 777px">
              注:权重系统越小，排序越往上
            </div>
          </el-form-item>
          <el-form-item label="菜单关联权限" prop="relatedPermissionIdList">
            <el-input
              style="width: 485px; float: left; position: relative"
              @focus="showMenuPermission(form.menuSiteIdList, menuPermissionList)"
              :value="menuPermissionDescList"
            ></el-input>
            <el-link
              style="float: right; position: relative"
              type="primary"
              :underline="false"
              @click="openMenuPermissionDialog"
              >新增权限</el-link
            >
          </el-form-item>
          <div class="mg-tit-bar" style="height: 55px; margin-bottom: 20px">
            <h1>业务信息</h1>
          </div>
          <el-form-item label="所属系统">
            <span>{{ this.form.appName }}</span>
          </el-form-item>
          <el-form-item label="项目展示范围" prop="rangeType">
            <el-radio-group
              v-model="form.rangeType"
              @change="form.mallIdList = []"
            >
              <el-radio :label="0">全部项目展示</el-radio>
              <el-radio :label="1">不在选择项目内展示</el-radio>
              <el-radio :label="2">仅在选择项目内展示</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="form.rangeType != 0" label="" prop="mallIdList">
            <el-select
              v-model="form.mallIdList"
              style="width: 100%"
              clearable
              placeholder="请选择项目"
              filterable
              multiple
            >
              <el-option
                v-for="item in mallBriList"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="项目CRM类型" prop="crmType">
            <el-select
              v-model="form.crmType"
              style="width: 100%"
              clearable
              placeholder="请选择"
              filterable
              multiple
            >
              <el-option :value="1" label="云CRM1.0"></el-option>
              <el-option :value="3" label="云CRM2.0"></el-option>
              <el-option :value="6" label="云CRM3.0"></el-option>
              <el-option :value="4" label="私有化CRM2.0"></el-option>
              <el-option :value="5" label="私有化CRM3.0"></el-option>
              <el-option :value="2" label="第三方CRM"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="是否对接维保系统" prop="maintControl">
            <el-radio-group v-model="form.maintControl">
              <el-radio :label="1">是</el-radio>
              <el-radio :label="0">否</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="form.maintControl == 1" label="" prop="prodCode">
            <el-select
              v-model="form.prodCode"
              style="width: 100%"
              placeholder="请选择产品"
              filterable
              clearable
            >
              <el-option
                v-for="item in prodBriList"
                :key="item.prodCode"
                :label="'[' + item.prodCode + ']' + item.prodName"
                :value="item.prodCode"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="是否隐藏菜单" prop="hide">
            <el-radio-group v-model="form.hide">
              <el-radio :label="1">是</el-radio>
              <el-radio :label="0">否</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="菜单高亮关联页面配置" prop="childUrl">
            <el-input
              type="textarea"
              :autosize="{ minRows: 1 }"
              v-model="form.childUrl"
              style="width: 555px"
            ></el-input>
            <div style="color: #c0c4cc; line-height: 22px; width: 777px">
              注:此项配置为.net项目隐藏菜单关联高亮菜单配置，如vue项目可不填写<br />
              1.链接地址为域名到参数之间的值<br />
              （例如：https://coupon.mp-t.mallcoo.cn/Export/List?mallID=123
              链接地址取 coupon.mp-t.mallcoo.cn/Export/List）<br />
              2.业务对应多个页面链接时，以英文逗号分隔
            </div>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="save">保存</el-button>
            <el-button @click="resetForm">重置</el-button>
            <el-button
              v-if="checkPermission('SysMenuDelete')"
              @click="deleteApp"
              >删除</el-button
            >
          </el-form-item>
        </el-form>
      </div>
    </div>

    <SelectPermission
      ref="SelectPermission"
      :visible.sync="dialgVisable"
      :multiple="false"
    ></SelectPermission>

    <SelectMenuPermission
      ref="SelectMenuPermission"
      :visible.sync="menuPermissionDialogVisible"
    ></SelectMenuPermission>
  </div>
</template>

<script>
import SelectPermission from "@/components/Permission/SelectPermission";
import SelectMenuPermission from "@/components/Permission/SelectMenuPermission";
import {
  getSysAppList,
  saveSysMenu,
  getSysMenuById,
  deleteSysMenuById,
  getListByAppId,
} from "@/api/menu2";
import { formatImgUrl, uploadSuccess } from "@/utils/img";
import { getMallBriList } from "@/api/mp/mall";
import { getProductBriList } from "@/api/pms/product";
import { getPermissions } from "@/api/permission/permission";
export default {
  components: {
    SelectPermission,
    SelectMenuPermission,
  },
  mounted() {
    this.loadData();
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
    let checkMallIdList = (rule, value, callback) => {
      if (this.form.rangeType != 1 && (value == null || value.length == 0)) {
        callback(new Error("请选择项目"));
      }
      callback();
    };
    let checkProdCode = (rule, value, callback) => {
      if (this.form.maintControl == 1 && (value == null || value.length == 0)) {
        callback(new Error("请选择产品"));
      }
      callback();
    };
    return {
      form: {},
      rules: {
        name: [{ required: true, message: "请输入菜单标题", trigger: "blur" }],
        menuType: [
          { required: true, message: "请选择菜单交互", trigger: "blur" },
        ],
        target: [
          { required: true, message: "请选择打开方式", trigger: "blur" },
        ],
        url: [{ required: true, message: "请输入页面路径", trigger: "blur" }],
        rangeType: [
          { required: true, message: "请选择项目展示范围", trigger: "blur" },
        ],
        mallIdList: [{ validator: checkMallIdList, trigger: "blur" }],
        maintControl: [{ validator: checkProdCode, trigger: "blur" }],
        hide: [
          { required: true, message: "请选择是否隐藏菜单", trigger: "blur" },
        ],
      },
      applist: null,
      appGroupList: null,
      selectApp: null,
      appId: null,
      selectMenu: null,
      permissionList: [],
      permissionDescList: null,
      nodeTree: [],
      defaultProps: {
        children: "childMenuList",
        label: "name",
        id: "id",
      },
      expendId: null,
      defaultExpandNodes:[],
      currentNodeKey:null,

      add: false,
      mallBriList: null,
      prodBriList: null,

      dialgVisable: false,
      menuPermissionDialogVisible: false,
      menuPermissionList: [],
      menuPermissionDescList: "",
      treeHeightValue: "",
    };
  },
  methods: {
    async loadData() {
      //加载产品下拉数据
      getProductBriList({}).then((res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.prodBriList = res.d.data;
        }
      });
      //加载项目下拉数据
      getMallBriList().then((res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.mallBriList = res.d.data;
        }
      });
      //加载系统层级下拉列表
      getSysAppList().then((res) => {
        if (res && res.d) {
          var sysOptions = [];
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
          this.appGroupList = sysOptions;
        }
      });
    },

    async changeApp(appId) {
      var res = await getListByAppId({ appId: appId });
      if (res.m == 1 && res.d) {
        this.nodeTree = res.d;
        //重新赋值当前选中节点
        if (this.currentNodeKey) {
          this.$nextTick(() => {
            this.$refs.treeRef.setCurrentKey(this.currentNodeKey);
          });
        }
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
      this.currentNodeKey = data.id
      var res = await getSysMenuById(data.id);
      if (res && res.d) {
        this.selectMenu = res.d;
        this.form = res.d;
        if (res.d.icon) {
          this.form.img = formatImgUrl(res.d.icon, 35, 15);
        }
        this.permissionList = [];
        this.permissionDescList = "";
        this.menuPermissionList = [];
        this.menuPermissionDescList = "";
        if (
          res &&
          res.d &&
          res.d.permissionIdList &&
          res.d.permissionIdList.length
        ) {
          await this.loadPermission(res.d.permissionIdList);
        }
        if (res?.d?.relatedPermissionIdList?.length) {
          await this.loadMenuPermission(res.d.relatedPermissionIdList);
        }
      }
      this.add = false;
      this.treeHeight = this.$refs.rightCon.offsetHeight;
    },

    //刷新完tree的值后左侧菜单会折叠，这时展示之前展开的节点
    setDefaultExpandedKeys() {
      let treeCompInstance = this.$refs["treeRef"];
      let allNodes = treeCompInstance.store._getAllNodes();
      let defaultExpandNodes = [];
      allNodes.forEach((node) => {
        node.expanded && defaultExpandNodes.push(node.data.id);
      });
      this.defaultExpandNodes = defaultExpandNodes;
    },
    async loadPermission(pIds) {
      await getPermissions({ permissionIds: pIds }).then((res2) => {
        if (res2 && res2.d) {
          this.permissionList = res2.d;
          this.permissionDescList = res2.d
            .map((obj) => {
              return obj.desc;
            })
            .join();
        }
      });
    },
    async loadMenuPermission(pIds) {
      await getPermissions({ permissionIds: pIds }).then((res2) => {
        if (res2 && res2.d) {
          this.menuPermissionList = res2.d;
          this.menuPermissionDescList = res2.d.map((obj) => obj.desc).join();
        }
      });
    },
    addClick() {
      if (this.form.appId) {
        this.add = true;
        this.initializeFrom();
      } else {
        this.add = false;
        this.$message({
          message: "请先选中系统层级，再点击添加菜单",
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
            var res = await saveSysMenu(req);
            var success = res.m == 1 && res.d;
            var message = res.e;
            var that = this;
            if (success) {
              that.$message({
                type: "success",
                message: "保存成功!",
              });
              if (!this.form.id) {
                this.form = {
                  sysId: this.form.sysId,
                  sysName: this.form.sysName,
                };
              }
              this.setDefaultExpandedKeys();
              await this.changeApp(this.selectApp.appId);
              this.form.id = req.id;
              await this.resetForm();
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
        var res = await getSysMenuById(this.form.id);
        if (res.m == 1 && res.d) {
          this.selectMenu = res.d;
          this.form = res.d;
          if (res.d.permissionIdList && res.d.permissionIdList.length) {
            await this.loadPermission(res.d.permissionIdList);
          }
          if (res.d.relatedPermissionIdList && res.d.relatedPermissionIdList.length) {
            await this.loadMenuPermission(res.d.relatedPermissionIdList);
          } else {
            this.menuPermissionList = [];
            this.menuPermissionDescList = "";
          }
          if (res.d.icon) {
            this.form.img = formatImgUrl(res.d.icon, 70, 30);
          }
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
        menuType: 1,
        target: 1,
        url: null,
        icon: null,
        permissionCode: null,
        rank: null,
        rangeType: 0,
        mallIdList: null,
        crmType: null,
        maintControl: 0,
        prodCode: null,
        permissionIdList: [],
        siteIdList: [],
        relatedPermissionIdList: [],
        menuSiteIdList: [],
        hide: 0,
        childUrl: null,
      };
      if (this.selectMenu) {
        this.form.parentId = this.selectMenu.id;
      }
      if (this.selectApp) {
        this.form.appId = this.selectApp.appId;
        this.form.appName = this.selectApp.appName;
        this.form.sysId = this.selectApp.sysId;
        this.form.sysName = this.selectApp.name;
      }
      this.permissionList = [];
      this.permissionDescList = "";
      this.menuPermissionList = [];
      this.menuPermissionDescList = "";
    },
    async handleRemove() {
      this.form.icon = "";
      this.form.img = "";
      return false;
    },
    async deleteApp() {
      this.$confirm("确认删除吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
        center: true,
      })
        .then(async () => {
          var res = await deleteSysMenuById(this.form.id);
          if (res && res.d) {
            this.$message({
              type: "success",
              message: "删除成功!",
            });
            await this.changeApp(this.selectApp.appId);
            await this.initializeFrom();
          }
        })
        .catch((e) => {
          console.log(e);
        });
    },
    async uploadIcon(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 70, height: 30 });
        const prev = formatImgUrl(res.path, 70, 30, 0, 100, "png");
        this.form.icon = `${res.path}`;
        this.form.img = `${prev}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    showPermission(siteIds, permissionList) {
      this.dialgVisable = true;
      this.$refs.SelectPermission.onOpen(siteIds, permissionList);
    },
    showMenuPermission(siteIds, permissionList) {
      this.menuPermissionDialogVisible = true;
      this.$refs.SelectMenuPermission.onOpen(siteIds, permissionList);
    },
    openMenuPermissionDialog() {
      this.menuPermissionDialogVisible = true;
      this.$refs.SelectMenuPermission.onOpen(
        this.form.menuSiteIdList || [],
        this.menuPermissionList
      );
    },
    savePermission(siteId, permissions) {
      this.form.siteIdList = siteId;
      if (permissions && permissions.length > 0) {
        this.permissionList = permissions;
        this.form.permissionIdList = permissions.map((obj) => {
          return obj.id;
        });
        this.permissionDescList = permissions
          .map((obj) => {
            return obj.desc;
          })
          .join();
        console.log(this.form.permissionIdList);
      } else {
        this.permissionList = [];
        this.form.permissionIdList = [];
        this.permissionDescList = "";
      }
    },
    saveMenuPermission(siteIds, permissions) {
      this.form.menuSiteIdList = siteIds;
      if (permissions && permissions.length > 0) {
        this.menuPermissionList = permissions;
        this.form.relatedPermissionIdList = permissions.map((obj) => obj.id);
        this.menuPermissionDescList = permissions.map((obj) => obj.desc).join();
      } else {
        this.menuPermissionList = [];
        this.form.relatedPermissionIdList = [];
        this.menuPermissionDescList = "";
      }
    },
    openPermission() {
      let routeUrl = this.$router.resolve({
        name: "permissionList",
      });
      window.open(routeUrl.href, "_blank");
    },
    renderContentMedia(h, { node, data, store }) {
      if (data.hide == 0) {
        if (data.desc) {
          return (
            <span>
              <span class="el-tree-node__label">{node.label}</span>
              <span class="el-tree-node__label" style="color:#c0c4cc;font-size: 13px;">
                ({data.desc})
              </span>
            </span>
          );
        } else {
          return <span class="el-tree-node__label">{node.label}</span>;
        }
      } else {
        if (data.desc) {
          return (
            <span>
              <span class="el-tree-node__label" style="color:#c0c4cc">
                {node.label}
              </span>
              <span class="el-tree-node__label" style="color:#c0c4cc;font-size: 13px;">
                ({data.desc})
              </span>
            </span>
          );
        } else {
          return (
            <span class="el-tree-node__label" style="color:#c0c4cc">
              {node.label}
            </span>
          );
        }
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
    width: 70px;
    height: 30px;
    line-height: 30px;
    text-align: center;
  }
  .avatar {
    width: 70px;
    height: 30px;
    display: block;
  }
}
</style>
