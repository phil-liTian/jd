<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-result-box">
          <el-tabs>
            <el-tab-pane label="全局配置">
              <div>
                <el-row :gutter="10" class="rowtitle">
                  <el-col :span="4"><div class="title">全局背景</div></el-col>
                  <el-col :span="20" style="position: relative; width: 120px">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :http-request="handleAvatarSuccessBg"
                    >
                      <div v-if="baseconfig.background">
                        <el-image :src="baseconfig.img" fit="contain" class="avatar"></el-image>
                      </div>
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <div slot="tip" style="width: 300px" class="el-upload__tip">
                        只能上传jpg/png文件，宽750，高750
                      </div>
                    </el-upload>
                    <i
                      class="el-icon-delete"
                      v-if="baseconfig.background"
                      @click="removeLogoHandle"
                      style="position: absolute; right: 0px; top: 2px"
                    ></i>
                  </el-col>
                </el-row>
                <el-row :gutter="10" class="rowtitle">
                  <el-col :span="4"> <div class="title">轮播图</div> </el-col>
                  <el-col :span="20">
                    <div class="mg-b-20">
                      <el-button
                        plain
                        v-if="checkPermission('EditBaseConfig')"
                        size="small"
                        type="primary"
                        @click="addPic"
                        >添加图片</el-button
                      >
                    </div>
                    <el-table
                      ref="multipleTable"
                      :fit="true"
                      :data="this.baseconfig.scrollPhotos"
                      stripe
                    >
                      <el-table-column prop="id" label="ID" width="50">
                        <template slot-scope="scope">
                          {{ scope.row.id + 1 }}
                        </template>
                      </el-table-column>
                      <el-table-column prop="title" label="标题" width="200"></el-table-column>
                      <el-table-column label="缩略图" width="200">
                        <template slot-scope="scope">
                          <el-image
                            :preview-src-list="prevPic(scope.row.photo)"
                            :src="prevPic(scope.row.photo, 136, 32)"
                          ></el-image>
                        </template>
                      </el-table-column>
                      <el-table-column prop="opencontent" label="打开内容"> </el-table-column>
                      <el-table-column prop="rank" label="展示权重"></el-table-column>
                      <el-table-column label="操作" width="280">
                        <template slot-scope="scope">
                          <el-button @click="editPic(scope.row)" type="text" size="small"
                            >编辑</el-button
                          >
                          <el-button @click="DeleteBanner(scope.row.id)" type="text" size="small"
                            >删除</el-button
                          >
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-col>
                </el-row>
                <el-row :gutter="10" class="rowtitle">
                  <el-col :span="4"><div class="title">历史获得勋章数显示</div></el-col>
                  <el-col :span="20" style="position: relative; width: 120px">
                    <el-switch
                      v-model="baseconfig.showHistoryUserMedal"
                      :active-value="true"
                      :inactive-value="false"
                    ></el-switch>
                  </el-col>
                </el-row>
                <el-row :gutter="10" class="rowtitle">
                  <el-col :span="4"><div class="title">任务进度条：</div></el-col>
                  <el-col :span="20">
                    <el-radio-group v-model="baseconfig.missionDisplayForm">
                      <el-radio :label="1">显示数量</el-radio>
                      <el-radio :label="2">显示百分比</el-radio>
                    </el-radio-group></el-col
                  >
                </el-row>
                <el-row justify="end">
                  <el-col :offset="20"
                    ><el-button type="primary" @click="doSave(true)">保存</el-button></el-col
                  >
                </el-row>
              </div>
            </el-tab-pane>
            <el-tab-pane label="样式选择">
              <el-row :gutter="80">
                <el-col :span="7"
                  ><el-row style="height: 450px; overflow: hidden; border: 1px solid #ddd">
                    <el-image
                      :preview-src-list="[src.skin1]"
                      shape="square"
                      :size="100"
                      fit="cover"
                      :src="src.skin1"
                    ></el-image>
                  </el-row>
                  <el-row style="margin-top: 30px"
                    ><el-radio v-model="baseconfig.skinType" :label="1">模板1</el-radio></el-row
                  >
                </el-col>
                <el-col :span="7">
                  <div style="height: 450px; overflow: hidden; border: 1px solid #ddd">
                    <el-image
                      :preview-src-list="[src.skin2]"
                      shape="square"
                      fit="cover"
                      :size="100"
                      :src="src.skin2"
                    ></el-image>
                  </div>
                  <div style="margin-top: 30px">
                    <el-radio v-model="baseconfig.skinType" :label="2">模板2</el-radio>
                  </div></el-col
                >
                <el-col :span="7"
                  ><div style="height: 450px; overflow: hidden; border: 1px solid #ddd">
                    <el-image
                      :preview-src-list="[src.skin3]"
                      shape="square"
                      :size="100"
                      fit="cover"
                      :src="src.skin3"
                    ></el-image>
                  </div>
                  <div style="margin-top: 30px; padding-bottom: 30px">
                    <el-radio v-model="baseconfig.skinType" :label="3">模板3</el-radio>
                  </div></el-col
                >
              </el-row>
              <el-row justify="end">
                <el-col :offset="20"
                  ><el-button type="primary" @click="chooseskin">保存</el-button></el-col
                >
              </el-row>
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </div>
    <el-dialog :title="dialogTitle" :visible.sync="dialogVisible" width="70%">
      <template v-if="dialogVisible">
        <div class>
          <el-form :model="form" ref="baseconfigForm" label-width="70px" :rules="formRules">
            <el-form-item label="标题" prop="title" label-width="100px">
              <el-input v-model="form.title"></el-input>
            </el-form-item>
            <el-form-item label="权重" prop="rank" label-width="100px">
              <el-input-number v-model="form.rank" :min="0"></el-input-number>
            </el-form-item>
            <el-form-item label="打开内容" required label-width="100px">
              <system
                ref="editSys"
                :sysRes="resobj"
                :isEdit="isEdit"
                :mallID="mallId"
                :isSelect="false"
              ></system>
            </el-form-item>
            <el-form-item label="图片" prop="photo" label-width="100px">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <div v-if="form.photo">
                  <el-image :src="form.img" fit="contain" class="avatar"></el-image>
                </div>
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，686x180</div>
              </el-upload>
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveBaseConfig">确 定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getBaseConfig, saveBaseConfig } from "@/api/baseconfig";
import { formatImgUrl, uploadSuccess, parseFilePath } from "@/utils";
import skin1 from "@/assets/images/skin1.png";
import skin2 from "@/assets/images/skin2.png";
import skin3 from "@/assets/images/skin3.png";
//import System from "@/components/System";
import System from "mp.sys";
import { getRes, updateRes } from "@/api/system";
export default {
  components: { System },
  data() {
    return {
      baseconfig: {
        scrollPhotos: [],
        skinType: 0,
        background: null,
        img: "",
        missionDisplayForm: 1,
        showHistoryUserMedal: ""
      },
      form: {
        img: "",
        title: null,
        photo: null,
        sysfunctionResID: 0,
        rank: 0
      },
      src: {
        skin1: skin1,
        skin2: skin2,
        skin3: skin3
      },
      dialogTitle: "添加Banner图片",
      dialogVisible: false,
      formRules: {
        title: [{ required: true, message: "必填", trigger: "change" }],
        photo: [{ required: true, message: "必填", trigger: "blur" }],
        rank: [{ required: true, message: "必填", trigger: "change" }]
      },
      isEdit: false,
      resList: [],
      resobj: {}
    };
  },
  created() {
    this.getBaseConfig();
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  mounted() {
    this.baseconfig.mallID = this.mallId;
  },
  methods: {
    removeLogoHandle() {
      this.baseconfig.background = "";
      this.baseconfig.img = "";
    },
    async getRes(data) {
      await getRes(data).then(res => {
        this.resList = res?.d || [{}];

        if (res.d != null) {
          res.d.forEach(n => {
            var opencontent = "";
            if (n.CmsType == 1) {
              if (n.OptionType == 6) {
                //详情
                opencontent = n.OptionLevel1Name + "-" + n.OptionLevel2Name + "-" + n.RefName;
              } else {
                opencontent = n.OptionLevel1Name + "-" + n.OptionLevel2Name;
              }
            } else if (n.CmsType == 2) {
              opencontent = n.Url;
            } else if (n.CmsType == 3 && n.Miniprogram.AppID != "" && n.Miniprogram.AppID != null) {
              opencontent = "小程序";
            }
            this.baseconfig.scrollPhotos.forEach(m => {
              if (m.sysfunctionResID == n.ID) {
                m.opencontent = opencontent;
              }
            });
          });
          this.baseconfig = _.cloneDeep(this.baseconfig);
        }
      });
    },
    saveBaseConfig() {
      this.$refs.editSys.getRefForm().validate((valid, error) => {
        if (!valid) {
          return false;
        } else {
          this.$refs.baseconfigForm.validate((valid, error) => {
            if (!valid) {
              return false;
            } else {
              this.doSave();
            }
          });
        }
      });
    },
    async doSave(chooseskin) {
      if (!chooseskin) {
        var resdata = this.$refs.editSys.getData();
        resdata.mallID = this.mallId;
        var result = await updateRes({ updateList: [resdata] });
        if (result.m == 1) {
          this.form.sysfunctionResID = result.d[0];
        } else {
          this.$message.error(res.e);
          return;
        }
        if (this.isEdit) {
          this.baseconfig.scrollPhotos.forEach((n, index) => {
            if (index == this.form.id) {
              this.baseconfig.scrollPhotos[index] = _.cloneDeep(this.form);
            }
          });
        } else {
          this.baseconfig.scrollPhotos.push(this.form);
        }
      }
      let res = await saveBaseConfig(this.baseconfig);
      if (res.m == 1 && res.d) {
        this.$message.success("操作成功");
        this.dialogVisible = false;
        this.form = {};
        this.getBaseConfig();
      }
    },
    async getBaseConfig() {
      var res = await getBaseConfig({
        mallID: this.mallId
      });
      if (res.m == 1 && res.d != null) {
        this.baseconfig = res.d;
        this.baseconfig.scrollPhotos.forEach((n, index) => {
          n.id = index;
        });
        let file = parseFilePath(this.baseconfig.background);
        this.baseconfig.img = `${file.prev}`;
        this.getRes({
          resIDList: this.baseconfig.scrollPhotos.map(n => {
            return n.sysfunctionResID;
          })
        });
      }
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 686, height: 180 });
        this.form.photo = `${res.path}`;
        this.form.img = `${res.prev}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccessBg(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        this.baseconfig.background = `${res.path}`;
        this.baseconfig.img = `${res.prev}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    addPic() {
      this.dialogVisible = true;
      this.dialogTitle = "添加Banner图片";
      this.isEdit = false;
      this.form = { rank: 0, photo: null };
      this.resobj = {};
    },
    editPic(row) {
      this.dialogVisible = true;
      this.dialogTitle = "编辑Banner图片";
      this.isEdit = true;
      this.form = _.cloneDeep(row);
      let file = parseFilePath(row.photo);
      this.form.img = `${file.prev}`;
      this.resobj = _.cloneDeep(this.resList[row.id]);
    },
    prevPic(photo, width, height) {
      if (width) {
        let img = formatImgUrl(photo, width, height);
        return img;
      } else {
        let file = parseFilePath(photo);
        return [file.prev];
      }
    },
    chooseskin() {
      this.isEdit = true;
      this.doSave(true);
    },
    DeleteBanner(rowid) {
      this.isEdit = true;
      this.baseconfig.scrollPhotos.splice(rowid, 1);
      this.doSave(true);
    }
  }
};
</script>
<style>
.skinchoose {
  height: 40px;
  line-height: 40px;
  margin-bottom: 20px;
  background-color: #eee;
}
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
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
.title {
  font-size: 17px;
  font-weight: bold;
  padding-top: 5px;
}
.rowtitle {
  margin-top: 20px;
  margin-bottom: 40px;
}
</style>