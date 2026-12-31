<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            style="width: 1200px; margin: 0 auto"
            ref="form"
            :model="form"
            :rules="rules"
            label-width="230px"
            size="large"
          >
            <el-form-item label="APPID" prop="id" v-if="form.id != null">
              <el-input
                v-model="form.id"
                v-if="form.id"
                disabled
                clearable
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="应用名称" prop="name">
              <el-input
                v-model="form.name"
                clearable
                placeholder="请输入应用名称"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="应用logo" prop="logo">
              <el-upload
                style="float: left"
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
                :before-upload="beforeAvatarUpload"
              >
                <img v-if="form.logo" :src="form.oriLogo" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon" />

                <div slot="tip" class="el-upload__tip">
                  请上传100PX*100PX，大小在1M以内的图片。仅支持PNG/JPG/JPEG/GIF格式
                </div>
              </el-upload>
            </el-form-item>
            <el-form-item label="应用简介" prop="desc">
              <el-input
                v-model="form.desc"
                clearable
                placeholder="请输入应用简介"
                class="wd-400"
                type="textarea"
                :autosize="{ minRows: 2, maxRows: 10 }"
              ></el-input>
            </el-form-item>
            <el-form-item label="所属项目" prop="mallId" v-if="orgType == 2">
              <el-select
                v-model="form.mallId"
                class="wd-400"
                clearable
                filterable
                :disabled="form.id != null"
                placeholder="请选择"
                @change="selectMall($event)"
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="所属集团" prop="mallGroupId" v-if="orgType == 1">
              <el-select
                v-model="form.mallGroupId"
                class="wd-400"
                clearable
                filterable
                :disabled="form.id != null"
                placeholder="请选择"
                @change="selectGroup($event)"
              >
                <el-option
                  v-for="item in groupList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="项目权限" prop="mallIdList" v-if="orgType != 2">
              <el-select
                v-model="form.mallIdList"
                class="wd-400"
                clearable
                filterable
                multiple
                placeholder="请选择"
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="选择应用类型" prop="isBaseType">
              <el-radio-group v-model="form.isBaseType" @change="selectBaseAppType()">
                <el-radio :label="true">基础应用类型</el-radio>
                <el-radio :label="false">开发者应用类型</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="应用类型" prop="appTypeId">
              <el-select
                v-model="form.appTypeId"
                v-if="form.isBaseType"
                class="wd-400"
                clearable
                filterable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in baseAppTypeList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
              <el-select
                v-model="form.appTypeId"
                v-if="!form.isBaseType"
                class="wd-400"
                clearable
                filterable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in devAppTypeList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="是否永久有效" prop="isPerpetual">
              <el-switch v-model="form.isPerpetual" active-color="#13ce66" inactive-color="#909399">
              </el-switch>
              <p>开启永久有效，代表此应用永久有效不会过期。</p>
            </el-form-item>
            <el-form-item label="有效期" prop="effectiveDate" v-if="!form.isPerpetual">
              <el-date-picker
                v-model="form.effectiveDate"
                type="daterange"
                range-separator="至"
                class="wd-400"
                value-format="yyyy-MM-dd"
                align="right"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="密钥列表" v-if="form.id != null">
              <el-button
                type="primary"
                size="small"
                @click="updateAppKeys"
                v-if="checkPermission('ResetAppKey')"
                >重置</el-button
              >
            </el-form-item>
            <el-form-item label="">
              <el-table :data="form.appKeyDTOList">
                <el-table-column prop="publicKey" label="公钥" width="150">
                  <template slot-scope="scope">
                    <p>
                      {{ scope.row.showFlag ? scope.row.publicKey : "******" }}
                    </p>
                  </template>
                </el-table-column>
                <el-table-column prop="privateKey" label="私钥" width="150">
                  <template slot-scope="scope">
                    <p>
                      {{ scope.row.showFlag ? scope.row.privateKey : "******" }}
                    </p>
                  </template>
                </el-table-column>
                <el-table-column prop="bodyKey" label="消息体密钥" width="150">
                  <template slot-scope="scope">
                    <p>
                      {{ scope.row.showFlag ? scope.row.bodyKey : "******" }}
                    </p>
                  </template>
                </el-table-column>
                <el-table-column prop="isTemporary" label="是否临时有效" width="150">
                  <template slot-scope="scope">
                    <p>{{ scope.row.isTemporary ? "是" : "否" }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="endTime" label="失效时间" width="150">
                  <template slot-scope="scope">
                    <p>{{ scope.row.isTemporary ? scope.row.endTime : "-" }}</p>
                  </template>
                </el-table-column>
                <el-table-column label="废弃人/废弃时间" width="230">
                  <template slot-scope="scope">
                    <p>
                      {{
                        !scope.row.isTemporary
                          ? "-"
                          : scope.row.annulName + "，" + scope.row.annulTime
                      }}
                    </p>
                  </template>
                </el-table-column>
                <el-table-column label="操作" fixed="right" width="150"
                  ><template slot-scope="scope">
                    <el-button
                      type="text"
                      size="small"
                      @click="showKey(scope.row, true)"
                      v-if="!scope.row.showFlag && checkPermission('ShowAppKey')"
                      >显示</el-button
                    >
                    <el-button
                      type="text"
                      size="small"
                      @click="showKey(scope.row, false)"
                      v-if="scope.row.showFlag && checkPermission('ShowAppKey')"
                      >隐藏</el-button
                    >
                  </template></el-table-column
                >
              </el-table>
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit()">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import Over from "@/components/Over";
import { getApp, addApp, updateApp, resetAppKeys } from "@/api/app";
import { getAppTypeListByDevId } from "@/api/appType";
import { getEnableBaseAppTypeList } from "@/api/baseAppType";
import { getMallBriList, getGroupBriList, getMallBriListByGroupId } from "@/api/mall";
import { parseFilePath, formatImgUrl, uploadSuccess } from "@/utils/img";
export default {
  components: {
    Over
  },
  data() {
    return {
      devId: "",
      orgType: "",
      form: {
        name: "",
        desc: "",
        logo: "",
        isPerpetual: true,
        isBaseType: true,
        appTypeId: "",
        mallIdList: null,
        effectiveDate: []
      },
      rules: {
        name: [{ required: true, message: "请输入应用名称", trigger: "blur" }],
        desc: [{ required: true, message: "请输入应用简介", trigger: "blur" }],
        isBaseType: [{ required: true, message: "请选择应用类型", trigger: "blur" }],
        appTypeId: [{ required: true, message: "请选择应用类型", trigger: "blur" }],
        mallId: [{ required: true, message: "请选择所属商场", trigger: "blur" }],
        mallGroupId: [{ required: true, message: "请选择所属集团", trigger: "blur" }],
        isPerpetual: [{ required: true, message: "请选择是否永久有效", trigger: "blur" }],
        effectiveDate: [{ required: true, message: "请选择有效期", trigger: "blur" }]
      },
      baseAppTypeList: [],
      devAppTypeList: [],
      mallList: [],
      groupList: []
    };
  },
  created() {},
  mounted() {
    this.devId = this.$route.query.devId;
    this.orgType = this.$route.query.orgType;
    this.getDetail();
    this.getAppTypeListByDevId();
    this.getEnableBaseAppTypeList();
    if (this.orgType == 1) {
      this.getGroupBriList();
    } else {
      this.getMallBriList();
    }
  },
  methods: {
    async getDetail() {
      var id = this.$route.query.id;
      if (id) {
        let res = await getApp({ id: id });
        let data = res.d.data;
        this.form = { ...data };

        if (this.form.logo) {
          let file = parseFilePath(this.form.logo);
          this.form.oriLogo = `${file.prev}`;
        }

        if (this.form.orgType == 1 && this.form.mallGroupId > 0) {
          this.getMallBriListByGroupId(this.form.mallGroupId);
        }
      }
    },
    selectMall(mallId) {
      let mall = this.mallList.find(item => item.id == mallId);
      this.form.mallName = mall.name;
    },
    selectGroup(groupId) {
      this.getMallBriListByGroupId(groupId);
      let group = this.groupList.find(item => item.id == groupId);
      this.form.mallGroupName = group.name;
    },
    async getMallBriList() {
      let res = await getMallBriList({});
      this.mallList = res.d.data;
    },
    async getMallBriListByGroupId(groupId) {
      let groupIdList = [];
      groupIdList.push(groupId);
      let res = await getMallBriListByGroupId({ groupIdList: groupIdList });
      this.mallList = res.d.data;
    },
    async getGroupBriList() {
      let res = await getGroupBriList({});
      this.groupList = res.d.data;
    },
    async getAppTypeListByDevId() {
      let res = await getAppTypeListByDevId({ devId: this.devId });
      this.devAppTypeList = res.d.data;
    },
    async getEnableBaseAppTypeList() {
      let res = await getEnableBaseAppTypeList({});
      this.baseAppTypeList = res.d.data;
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        this.form.devId = this.devId;
        this.form.orgType = this.orgType;

        if (!this.form.isPerpetual) {
          if (this.form.effectiveDate[0].length < 11) {
            this.form.beginTime = this.form.effectiveDate[0] + " 00:00:00";
          }
          if (this.form.effectiveDate[1].length < 11) {
            this.form.endTime = this.form.effectiveDate[1] + " 23:59:59";
          }
        }

        if (this.form.id != null) {
          await updateApp(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("保存成功");
              this.$router.go(-1);
            } else {
              this.$message.error(msg);
            }
          });
        } else {
          await addApp(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("保存成功");
              this.$router.go(-1);
            } else {
              this.$message.error(msg);
            }
          });
        }
      });
    },
    // 上传图片
    async handleAvatarSuccess(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 100, height: 100 });
        let prev = formatImgUrl(res.path, 100, 100);
        // 图片原始路径，带http://域名，例如https://i1-t.mallcoo.cn/sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
        let oriLogo = `${prev}`;
        this.form = { ...this.form, oriLogo };
        // 处理后的图片路径，不带http://域名，例如sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
        let logo = res.path;
        this.form = { ...this.form, logo };
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    beforeAvatarUpload(file) {
      const isPNG = file.type === "image/png";
      const isJPG = file.type === "image/jpg";
      const isJPEG = file.type === "image/jpeg";
      const isGIF = file.type === "image/gif";
      const isLt1M = file.size / 1024 / 1024;
      const isPic = true;

      if (!isPNG && !isJPG && !isJPEG && !isGIF) {
        isPic = false;
        this.$message.error("上传图片仅支持PNG/JPG/JPEG/GIF格式!");
      }
      if (!isLt1M) {
        this.$message.error("上传图片大小不能超过1MB!");
      }
      return isLt1M && isPic;
    },
    selectBaseAppType() {
      this.form.appTypeId = "";
    },
    showKey(row, flag) {
      row.showFlag = flag;
    },
    async updateAppKeys() {
      await resetAppKeys({ appId: this.form.id }).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.form.appKeyDTOList = data;
          this.$message.success("密钥重置成功");
        } else {
          this.$message.error(msg);
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .avatar-uploader .el-upload {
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
  width: 200px;
  height: 200px;
  line-height: 200px;
  text-align: center;
}
.avatar {
  width: 200px;
  height: 200px;
  display: block;
}
</style>