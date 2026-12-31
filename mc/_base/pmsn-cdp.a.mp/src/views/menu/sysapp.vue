<template>
  <div class="app-container" style="display: flex">
    <div class="mg-box mg-box-l" style="width: 280px">
      <div class="mg-tit-bar">
        <h1>系统层级列表</h1>
        <el-button
          class="mg-l-20"
          type="primary"
          @click="addClick"
          style="align-self: center"
        >
          新增
        </el-button>
      </div>
      <div class="mg-con-box pd-20">
        <div
          class="el-treecon"
          :style="{ height: treeHeightValue - 129 + 'px' }"
        >
          <el-tree
            ref="treeRef"
            class="mg-l-20"
            :data="nodeTree"
            :props="defaultProps"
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

    <div class="mg-box mg-box-r" ref="rightCon" style="flex-grow: 1">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div v-if="form.id || add" class="pd-t-20">
        <!-- <el-header v-if="!add" class="mg-t-20" style="height: 35px">
              系统层级编辑
            </el-header>
            <el-header v-if="add" class="mg-t-20" style="height: 35px">
              系统层级新增
            </el-header> -->
        <div class="mg-edit-box wd-500">
          <el-form
            ref="form"
            :model="form"
            :rules="rules"
            label-width="130px"
            size="large"
          >
            <el-form-item label="所属系统：" prop="sysId">
              <el-input v-model="form.sysName" disabled></el-input>
            </el-form-item>
            <el-form-item label="系统层级：" prop="appName">
              <el-input v-model="form.appName"></el-input>
            </el-form-item>

            <el-form-item label="系统APPID：" prop="appId">
              <el-input v-model="form.appId"></el-input>
            </el-form-item>
            <el-form-item label="备注说明：" prop="desc">
              <el-input v-model="form.desc"></el-input>
            </el-form-item>
            <el-form-item label="菜单结构：" prop="menuType">
              <el-radio-group v-model="form.menuType">
                <el-radio :label="1">单纵结构</el-radio>
                <el-radio :label="2">双纵结构</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="系统路径：" prop="url">
              <el-input v-model="form.url"></el-input>
            </el-form-item>
            <el-form-item label="系统命名：" prop="disName">
              <el-input v-model="form.disName"></el-input>
            </el-form-item>
            <el-form-item label="系统名称：" prop="nameIcon">
              <el-upload
                action="#"
                :show-file-list="false"
                class="nameImg-uploader"
                :http-request="uploadNameIcon"
              >
                <img
                  v-if="form.nameIcon"
                  :src="form.nameImg"
                  class="nameImg"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus nameImg-uploader-icon" />
                <div slot="tip" class="el-upload__tip">
                  注:请上传220px*50px的PNG格式图片
                </div>
              </el-upload>
              <span v-if="form.nameImg" @click="handleRemoveNameIcon">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="图标：" prop="icon">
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
                  注:请上传40px*40px的PNG格式图片
                </div>
              </el-upload>
              <span v-if="form.img" @click="handleRemoveIcon">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="save">保存</el-button>
              <el-button @click="resetForm">重置</el-button>
              <el-button
                v-if="checkPermission('SysAppDelete')"
                @click="deleteApp"
                >删除</el-button
              >
            </el-form-item>
          </el-form>
        </div>
      </div>
      <div v-if="!form.id && !add">
        <el-header class="mg-t-20" style="height: 35px; color: #606266">
          从左侧树状列表选择一项后，进行编辑，或点击新增
        </el-header>
      </div>
    </div>
  </div>
</template>

<script>
import { getBasicListByCode } from "@/api/mp/basic";
import {
  saveSysApp,
  getSysAppById,
  deleteSysAppById,
  getSysAppList,
} from "@/api/menu2";
import { formatImgUrl, uploadSuccess } from "@/utils/img";
export default {
  mounted() {
    this.getBasicList();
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
        sysId: null,
        sysName: null,
        appName: null,
        appId: null,
        desc: null,
        menuType: 1,
        url: null,
        disName: null,
        icon: null,
      },
      expendId: 346,
      add: false,
      rules: {
        sysId: [{ required: true, message: "请选择所属系统", trigger: "blur" }],
        appName: [{ required: true, message: "请输入名称", trigger: "blur" }],
        appId: [
          { required: true, message: "请输入APPID", trigger: "blur" },
          {
            pattern: /[0-9]$/,
            trigger: "change",
            message: "请输入数字",
          },
        ],
        menuType: [{ required: true, message: "请菜单结构", trigger: "blur" }],
        url: [{ required: true, message: "请输入系统路径", trigger: "blur" }],
        disName: [
          { required: true, message: "请输入系统命名", trigger: "blur" },
        ],
        nameIcon: [
          { required: true, message: "请上传系统名称图片", trigger: "blur" },
        ],
      },
      nodeTree: [{ id: "" }],
      defaultProps: {
        children: "children",
        label: "name",
        id: "id",
      },
      treeHeightValue: "",
      defaultExpandNodes:[],
      currentNodeKey:null,
    };
  },
  methods: {
    async getBasicList() {
      let res = await getBasicListByCode({ code: 25 });
      let treeData = res.d.data || {};
      var res2 = await getSysAppList();
      var appList = res2.d || [];
      treeData.forEach((element) => {
        element.isSys = true;
        element.children = appList.filter((obj) => {
          if (obj.sysId == element.code) {
            obj.name = obj.appName;
            obj.children = [];
            return obj;
          }
        });
      });
      this.nodeTree = treeData;
      //重新赋值当前选中节点
      if (this.currentNodeKey) {
        this.$nextTick(() => {
          this.$refs.treeRef.setCurrentKey(this.currentNodeKey);
        });
      }
    },
    async handleNodeClick(data, attr) {
      var isSys = data.isSys;
      this.currentNodeKey = data.id
      if (isSys) {
        this.form = { sysId: parseInt(data.code), sysName: data.name };
        this.add = false;
      } else {
        var res = await getSysAppById(data.id);
        if (res && res.d) {
          this.form = res.d;
          this.add = false;
          if (res.d.icon) {
            this.form.img = formatImgUrl(res.d.icon, 40, 40);
          }
          if (res.d.nameIcon) {
            this.form.nameImg = formatImgUrl(res.d.nameIcon, 220, 50);
          }
        }
      }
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

    addClick() {
      if (this.form.sysId) {
        this.form = { sysId: this.form.sysId, sysName: this.form.sysName };
        this.add = true;
      } else {
        this.add = false;
        this.$message({
          message: "请先选中系统，再点击新增",
        });
      }
    },
    save() {
      this.$refs.form.validate(async (val) => {
        if (val != true) return;
        this.$confirm("确认提交当前页面信息？", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          center: true,
        })
          .then(async () => {
            var req = this.form;
            var res = await saveSysApp(req);
            var success = res.m == 1 && res.d;
            var message = res.d.msg;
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
              await this.getBasicList();
              this.treeHeight = this.$refs.rightCon.offsetHeight;
            } else {
              that.$message({
                type: "error",
                message: message,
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
        var res = await getSysAppById(data.id);
        if (res && res.d) {
          this.form = res.d;
          if (res.d.icon) {
            this.form.img = formatImgUrl(res.d.icon, 40, 40);
          }
          if (res.d.nameIcon) {
            this.form.nameImg = formatImgUrl(res.d.nameIcon, 220, 50);
          }
          this.add = false;
        }
      } else {
        this.form = {
          sysId: this.form.sysId,
          sysName: this.form.sysName,
        };
      }
    },
    async deleteApp() {
      this.$confirm("确认删除吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        center: true,
      })
        .then(async () => {
          var res = await deleteSysAppById(this.form.id);
          if (res && res.d) {
            this.form = { sysId: this.form.sysId, sysName: this.form.sysName };
            await this.getBasicList();
            this.treeHeight = this.$refs.rightCon.offsetHeight;
          }
        })
        .catch((e) => {
          console.log(e);
        });
    },
    async uploadIcon(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 40, height: 40 });
        const prev = formatImgUrl(res.path, 40, 40);
        this.form.icon = `${res.path}`;
        this.form.img = `${prev}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    async handleRemoveIcon() {
      this.form.icon = "";
      this.form.img = "";
      return false;
    },
    async uploadNameIcon(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 220, height: 50 });
        const prev = formatImgUrl(res.path, 220, 50);
        this.form.nameIcon = `${res.path}`;
        this.form.nameImg = `${prev}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    async handleRemoveNameIcon() {
      this.form.nameIcon = "";
      this.form.nameImg = "";
      return false;
    },
  },
};
</script>
<style lang="scss" scoped>
.mg-box-l{
  border-radius:10px 0 0 10px;
  margin-right:0;
  border-right:1px solid #ecf0f9;
}
.mg-box-r{
  border-radius:0 10px 10px 0;
}
.grid-content {
  min-height: 100vh;
  background: #fff;
  overflow-x: auto;
  .el-select,
  .el-input {
    width: 100%;
    padding: 10px;
  }
}
.container-style {
  border: 1px solid #ebeef5;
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
    width: 40px;
    height: 40px;
    line-height: 40px;
    text-align: center;
  }
  .avatar {
    width: 40px;
    height: 40px;
    display: block;
  }
}
::v-deep .nameImg-uploader {
  .el-upload {
    border: 1px dashed #d9d9d9;
    &:hover {
      border-color: #409eff;
    }
  }
  .nameImg-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 220px;
    height: 50px;
    line-height: 50px;
    text-align: center;
  }
  .nameImg {
    width: 220px;
    height: 50px;
    display: block;
  }
}
</style>
