<template>
  <div class="app-container">
    <div class="mg-box">
      <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large">
        <el-form-item label="首页banner" prop="homeList">
          <el-button type="primary" @click="addList(1)" v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')" size="mini">+新增</el-button>
        </el-form-item>
        <el-form-item label="" v-if="formData.homeList.length">
          <el-table :data="formData.homeList" style="width: 60%;">
            <el-table-column type="index" label="编号" width="100" />
            <el-table-column width="150" label="缩略图">
              <template v-slot="scope">
                <el-image style="width: 120px; height: 80px" :src="formatImgUrl(scope.row.image, 0, 0)" fit="contain"></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="title" label="标题" width="150" />
            <el-table-column prop="sysDesc" label="打开内容" width="200" />
            <el-table-column width="150" label="位置顺序">
              <template v-slot="scope">
                <el-button circle icon="el-icon-arrow-up" :disabled="scope.$index==0" size="mini" style="border-radius: 25%;" @click="swapArrayEle(formData.homeList, scope.$index, scope.$index-1)"></el-button>
                <el-button circle icon="el-icon-arrow-down" :disabled="scope.$index==formData.homeList.length-1" size="mini" style="border-radius: 25%;" @click="swapArrayEle(formData.homeList, scope.$index, scope.$index+1)"></el-button>
              </template>
            </el-table-column>
            <el-table-column fixed="right" label="操作" width="100">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="dele(scope.$index, formData.homeList)">删除</el-button>
                <el-button type="text" size="small" @click="edit(scope.row, scope.$index, 1)">编辑</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item label="个人中心banner" prop="userList">
          <el-button type="primary" @click="addList(2)" v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')" size="mini">+新增</el-button>
        </el-form-item>
        <el-form-item label="" v-if="formData.userList.length">
          <el-table :data="formData.userList" style="width: 60%;">
            <el-table-column type="index" label="编号" width="100" />
            <el-table-column width="150" label="缩略图">
              <template v-slot="scope">
                <el-image style="width: 120px; height: 80px" :src="formatImgUrl(scope.row.image, 0, 0)" fit="contain"></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="title" label="标题" width="150" />
            <el-table-column prop="sysDesc" label="打开内容" width="200" />
            <el-table-column width="150" label="位置顺序">
              <template v-slot="scope">
                <el-button circle icon="el-icon-arrow-up" :disabled="scope.$index==0" size="mini" style="border-radius: 25%;" @click="swapArrayEle(formData.userList, scope.$index, scope.$index-1)"></el-button>
                <el-button circle icon="el-icon-arrow-down" :disabled="scope.$index==formData.userList.length-1" size="mini" style="border-radius: 25%;" @click="swapArrayEle(formData.userList, scope.$index, scope.$index+1)"></el-button>
              </template>
            </el-table-column>
            <el-table-column fixed="right" label="操作" width="100">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="dele(scope.$index, formData.userList)">删除</el-button>
                <el-button type="text" size="small" @click="edit(scope.row, scope.$index, 2)">编辑</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item label="首页遮罩广告" prop="adList">
          <el-button type="primary" @click="addList(3)" v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')" size="mini">+新增</el-button>
        </el-form-item>
        <el-form-item label="" v-if="formData.adList.length">
          <el-table :data="formData.adList" style="width: 60%;">
            <el-table-column type="index" label="编号" width="100" />
            <el-table-column width="150" label="缩略图">
              <template v-slot="scope">
                <el-image style="width: 120px; height: 80px" :src="formatImgUrl(scope.row.image, 0, 0)" fit="contain"></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="title" label="标题" width="150" />
            <el-table-column prop="sysDesc" label="打开内容" width="200" />
            <el-table-column width="150" label="位置顺序">
              <template v-slot="scope">
                <el-button circle icon="el-icon-arrow-up" :disabled="scope.$index==0" size="mini" style="border-radius: 25%;" @click="swapArrayEle(formData.adList, scope.$index, scope.$index-1)"></el-button>
                <el-button circle icon="el-icon-arrow-down" :disabled="scope.$index==formData.adList.length-1" size="mini" style="border-radius: 25%;" @click="swapArrayEle(formData.adList, scope.$index, scope.$index+1)"></el-button>
              </template>
            </el-table-column>
            <el-table-column fixed="right" label="操作" width="100">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="dele(scope.$index, formData.adList)">删除</el-button>
                <el-button type="text" size="small" @click="edit(scope.row, scope.$index, 3)">编辑</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item label="">
          <el-button type="primary" @click="submitForm" :loading="loadingSubmit" v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')" size="small">保存</el-button>
        </el-form-item>
      </el-form>
    </div>
    <el-dialog :title="type==3?'编辑遮罩':'编辑banner'" :visible.sync="editVisible" v-if="editVisible" width="40%" @close="editClose">
      <el-form ref="editData" :model="editData" :rules="rules">
        <el-form-item :label="type==3?'遮罩标题：':'banner标题：'" prop="title" label-width="120px">
          <el-input v-model="editData.title" style="width: 80%" placeholder="请输入标题" clearable></el-input>
        </el-form-item>
        <el-form-item label="图片：" prop="image" label-width="120px">
          <div style="display: flex;">
            <custom-upload :height="200" :width="670" :check="false" :showCheckTip="false" :ShowSty="{
              width: 134,
              height: 80
            }" fKey="image" v-model="editData" tipwidth="375px"></custom-upload>
            <div style="height: 80px;width: 1px; background: #eee;margin: 0 20px;"></div>
            <span class="el-upload__tip" style="width: 300px;">建议上传{{type==3?'':'670PX * 200PX，'}}大小在1M以内的图片。<br>仅支持上传png/jpeg/jpg格式</span>
          </div>
        </el-form-item>
        <el-form-item label="打开内容" prop="sysID" label-width="120px">
          <custom-system ref="editSys" :sysId="editData.sysID" v-model="editData.sysID"></custom-system>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="editClose">取消</el-button>
          <el-button type="primary" @click="editSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import customSystem from "@/components/custom-systemV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import { UpdateExtendConfig } from "@/api/hj-energy-api";
import { UpdateSysfunctionRes } from "@/api/sysfunction.js";
export default {
  components: { customSystem, customUpload },
  computed: {
    ...mapGetters(["mallId"])
  },
  props: ["config"],
  data() {
    return {
      formData: {
        homeList: [],
        userList: [],
        adList: []
      },
      editData: {
        title: "",
        image: "",
        sysID: "",
        url: "",
        sysDesc: ""
      },
      type: 1,
      loadingSubmit: false,
      editVisible: false,
      isEdit: false,
      editIndex: -1,
      editList: [],
      rules: {
        title: [{ required: true, trigger: "blur", message: "请填写标题" }],
        image: [{ required: true, trigger: "blur", message: "请选择图片" }]
        // sysID: [{ required: true, trigger: "blur", message: "请选择打开内容" }]
      }
    };
  },
  watch: {
    config(value) {
      this.formData.homeList = value.homeBanners ? value.homeBanners : [];
      this.formData.userList = value.centerBanners ? value.centerBanners : [];
      this.formData.adList = value.adBanners ? value.adBanners : [];
    }
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    submitForm() {
      if (this.editList.length) {
        UpdateSysfunctionRes({ updateList: this.editList })
          .then(res => {
            if (!res.success) {
              this.$message.error(res.err);
              return;
            }
            this.updateExtendConfig();
          })
          .catch(res => {
            console.log(res);
            this.$message.error("操作失败");
          });
        return;
      }
      this.updateExtendConfig();
    },
    updateExtendConfig() {
      let postData = {
        adBanners: this.formData.adList,
        centerBanners: this.formData.userList,
        homeBanners: this.formData.homeList
      };
      UpdateExtendConfig(postData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success("保存成功");
            this.editList = [];
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    addList(type) {
      this.type = type;
      this.isEdit = false;
      this.editVisible = true;
    },
    editClose() {
      this.editData.image = "";
      this.editData.sysDesc = "";
      this.editData.sysID = "";
      this.editData.title = "";
      this.editData.url = "";
      this.editVisible = false;
      this.isEdit = false;
      this.editIndex = -1;
    },
    edit(row, index, type) {
      this.type = type;
      this.isEdit = true;
      this.editIndex = index;
      this.editData = JSON.parse(JSON.stringify(row));
      this.editVisible = true;
    },
    dele(index, list) {
      list.splice(index, 1);
    },
    swapArrayEle(list, index1, index2) {
      const temp = list[index1];
      list.splice(index1, 1, list[index2]);
      list.splice(index2, 1, temp);
    },
    editSubmit() {
      this.$refs.editData.validate(async valid => {
        if (valid) {
          var sysData = this.isEdit
            ? await this.$refs.editSys.getSysfunctionDataUrl()
            : await this.$refs.editSys.getSysfunctionData();
          if (sysData) {
            if (sysData.CmsType != 0) {
              switch (sysData.CmsType) {
                case 1:
                  break;
                case 2:
                  if (!sysData.Url) {
                    this.$message({
                      type: "error",
                      message: `请输入自定义链接`
                    });
                    return;
                  }
                  break;
                case 3:
                  let params = this.getUrlParams(sysData.Url);
                  if (!params.appId) {
                    this.$message({
                      type: "error",
                      message: `请输入第三方小程序appid`
                    });
                  }
                  break;
              }
              this.editData.url = sysData.Url;
              this.editData.sysDesc = sysData.ResDesc;
            }
            if (!this.isEdit) {
              this.editData.sysID = sysData.SysId;
            }
            let data = JSON.parse(JSON.stringify(this.editData));
            switch (this.type) {
              case 1:
                this.isEdit
                  ? this.$set(this.formData.homeList, this.editIndex, data)
                  : this.formData.homeList.push(data);
                break;
              case 2:
                this.isEdit
                  ? this.$set(this.formData.userList, this.editIndex, data)
                  : this.formData.userList.push(data);
                break;
              case 3:
                this.isEdit
                  ? this.$set(this.formData.adList, this.editIndex, data)
                  : this.formData.adList.push(data);
                break;
            }
            if (this.isEdit) {
              let editSysData = this.$refs.editSys.getData();
              let idx = this.editList.findIndex(f => f.ID == editSysData.ID);
              idx < 0 ? this.editList.push(editSysData) : (this.editList[idx] = editSysData);
            }
            this.editClose();
          }
        }
      });
    },
    getUrlParams(url) {
      let urlStr = url.split("?")[1];
      const urlSearchParams = new URLSearchParams(urlStr);
      const result = Object.fromEntries(urlSearchParams.entries());
      return result;
    }
  },
  mounted() {}
};
</script>
<style>
</style>