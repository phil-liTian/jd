<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryQrCodeInfoPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="添加时间">
                  <custom-date-time
                      ref="custombeginEnd"
                      v-model="searchData"
                      beginKey="timeStart"
                      endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="名称">
                  <el-input v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button size="small" @click="openForm" type="primary">新增二维码</el-button>
        </template>

        <template #TableContent>
          <el-table-column type="index" label="序号"></el-table-column>
          <el-table-column prop="createTime" label="添加时间"></el-table-column>
          <el-table-column prop="name" label="名称" show-overflow-tooltip></el-table-column>
          <el-table-column prop="picture" label="图片">
            <template slot-scope="scope1">
              <img :style="{width:'100px',height:'100px'}" :src="formatImgUrl(scope1.row.picture,100,100)" />
            </template>
          </el-table-column>
          <el-table-column prop="qrCodePicture" label="二维码图">
            <template slot-scope="scope1">
              <img :style="{width:'100px',height:'100px'}" :src="formatImgUrl(scope1.row.qrCodePicture,100,100)" />
            </template>
          </el-table-column>
          <el-table-column prop="explain" label="说明" show-overflow-tooltip></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="delInfo(row)" >删除
              </el-button>
              <el-button type="text" size="small" @click="qryDetail(row.id)">编辑
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog
          title="二维码管理"
          :visible.sync="dialogFormVisible"
          width="40%"
          :before-close="handleCloseReject"
      >
        <el-form label-width="90px" :model="saveForm" ref="saveForm" label-position="right">
          <el-form-item label="名称" :rules="[{ required: true, message: '名称不能为空'}]" prop="name">
            <el-input
                v-model="saveForm.name"
                placeholder="请输入名称"
                style="width: 80%"
            ></el-input>
          </el-form-item>
          <el-form-item label="主图" prop="picture">
            <mcCropper
                :options="{
                uploadUrl: this.uploadInfo.uploadUrl,
                initImgUrl: this.uploadInfo.pictureUrl,
                maxSize: 4,
                uploadType: 'topBottom',
                fixedNumber: [1, 1]
                }"
                @submit="submitPicture"
                :key=this.uploadInfo.keyvalue
            />
          </el-form-item>
          <el-form-item label="二维码图" :rules="[{ required: true, message: '二维码图不能为空'}]" prop="qrCodePicture">
            <mcCropper
                :options="{
                uploadUrl: this.uploadInfo.uploadUrl,
                initImgUrl: this.uploadInfo.qrCodePictureUrl,
                maxSize: 4,
                uploadType: 'topBottom',
                fixedNumber: [1, 1]
                }"
                @submit="submitQrCodePicture"
                :key=this.uploadInfo.keyvalue
            />
          </el-form-item>
          <el-form-item label="说明" prop="explain">
            <el-input
                type="textarea"
                rows="4"
                v-model="saveForm.explain"
                placeholder="请输入说明"
                style="width:80%"></el-input>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="colseDetail">取 消</el-button>
          <el-button type="primary" @click="saveQrCodeInfo">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {formatImgUrlV3} from "@/utils";
import { mcCropper } from "mc_cropper_v2";
import {
  qryQrCodeInfoPage,
  saveQrCodeInfo,
  updateQrCodeInfo,
  qryQrCodeInfoDetail,
  delQrCodeInfo
} from "@/api/heyue-api";

import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customDateTime,
    mcCropper
  },
  data() {
    return {
      dialogFormVisible: false,
      searchData: {
        name: '',
        timeStart: '',
        timeEnd: ''
      },
      saveForm: {
        id: null,
        name: '',
        picture: '',
        qrCodePicture: '',
        explain: ''
      },
      uploadInfo: {
        uploadUrl: '',
        pictureUrl: '',
        qrCodePictureUrl: '',
        keyvalue: ''
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.uploadInfo.uploadUrl = process.env.VUE_APP_UPLOAD_API + 'UpLoad/UpLoadBase64'
  },
  methods: {
    formatImgUrl: formatImgUrlV3,
    saveQrCodeInfo() {
      this.$refs["saveForm"].validate(valid => {
        if (valid) {
          this.uploadInfo.keyvalue = 'up'
          if (this.saveForm.id === null) {
            saveQrCodeInfo(this.saveForm).then(res => {
              if (res.m === 1) {
                if (res.d.bizCode === 1) {
                  this.$message.success("提交成功");
                  this.dialogFormVisible = false;
                  this.$refs.customTab.getList();
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          } else {
            updateQrCodeInfo(this.saveForm).then(res => {
              if (res.m === 1) {
                if (res.d.bizCode === 1) {
                  this.$message.success("提交成功");
                  this.dialogFormVisible = false;
                  this.$refs.customTab.getList();
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          }
        } else {
          return false;
        }
      });
    },
    qryDetail(row) {
      this.saveForm.id = row
      qryQrCodeInfoDetail(this.saveForm).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.dialogFormVisible = true;
            this.saveForm = res.d.data
            this.uploadInfo.keyvalue = 'qryDetail'
            if (this.saveForm.picture !== '' || this.saveForm.picture !== null) {
              this.uploadInfo.pictureUrl = process.env.VUE_APP_PIC_ROOT + '/' + this.saveForm.picture
            }
            this.uploadInfo.qrCodePictureUrl = process.env.VUE_APP_PIC_ROOT + '/' + this.saveForm.qrCodePicture
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      })
    },
    delInfo(row) {
      this.$confirm("此操作将会删除此二维码, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        delQrCodeInfo({id: row.id}).then(res => {
          this.uploadInfo.keyvalue = 'del'
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("删除成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    handleCloseReject(done) {
      this.$confirm('确认关闭？')
          .then(_ => {
            done();
            this.uploadInfo.keyvalue = 'close'
          }).catch(_ => {
      });
    },
    openForm(){
      this.dialogFormVisible = true;
      this.saveForm = {
        id: null,
        name: '',
        picture: '',
        qrCodePicture: '',
        explain: ''
      };
      this.uploadInfo.pictureUrl = '';
      this.uploadInfo.qrCodePictureUrl = '';
      this.uploadInfo.keyvalue = '';
    },
    submitPicture(e){
      if (e.code !== 1) {
        this.$message.error(e.message);
      }
      this.saveForm.picture = e.fullPath.replace(process.env.VUE_APP_PIC_ROOT + '/', "");
      this.uploadInfo.pictureUrl = e.fullPath;
      this.uploadInfo.keyvalue = 'addPic1';
    },
    submitQrCodePicture(e){
      if (e.code !== 1) {
        this.$message.error(e.message);
      }
      this.saveForm.qrCodePicture = e.fullPath.replace(process.env.VUE_APP_PIC_ROOT + '/', "");
      this.uploadInfo.qrCodePictureUrl = e.fullPath;
      this.uploadInfo.keyvalue = 'addPic2';
    },
    colseDetail(){
      this.dialogFormVisible = false;
      this.uploadInfo.keyvalue = 'close1'
    },
    qryQrCodeInfoPage: qryQrCodeInfoPage
  }
};
</script>
<style scoped>
</style>
