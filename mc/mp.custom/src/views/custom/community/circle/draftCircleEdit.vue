<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px">
            <span>塘主信息</span>
            <el-row>
              <el-col :span="8">
                <el-row>
                  <el-form-item label="用户Id：" class="wd-600">{{ formData.UserId }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="用户昵称：" class="wd-600">
                    {{ formData.NickName }}</el-form-item>
                </el-row>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：" class="wd-600"> {{ formData.CardNo }}</el-form-item>
                <el-form-item label="卡等级：" class="wd-600"> {{ formData.CardTitle }}</el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="头像：" class="wd-600">
                  <img :src="formatImgUrl(formData.Avatar, 0, 0)" style="width: 80px" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-divider></el-divider>
            <span>塘信息</span>
            <el-row>
              <el-col :span="8">
                <el-row>
                  <el-form-item label="塘名称：" class="wd-600">
                    {{ formData.Name }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="塘类型：" class="wd-600">
                    {{ typeData[formData.Type] }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="塘简介：" class="wd-600">
                    {{ formData.BriefIntro }}
                  </el-form-item>
                </el-row>
              </el-col>
              <el-col :span="8">
                <el-row>
                  <el-form-item label="背景图片：" class="wd-600">
                    <el-image style="width: 80px" :src="formatImgUrl(formData.Background, 0, 0)"
                      :preview-src-list="[formatImgUrl(formData.Background, 0, 0)]"></el-image>
                  </el-form-item>
                </el-row>
              </el-col>
            </el-row>
            <el-divider></el-divider>
            <span>审核信息</span>
            <el-form-item label="商户资料：" prop="CommercialTypeName" class="wd-600">
              <el-image style="width: 80px" :src="formatImgUrl(formData.ShopData, 0, 0)"
                :preview-src-list="[formatImgUrl(formData.ShopData, 0, 0)]"></el-image>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="audit" v-if="formData.AuditStatus == 0">审核</el-button>
              <el-button size="medium" type="primary" @click="$router.back()">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="审核管理" :visible.sync="isShowEditDialog" width="60%" v-if="isShowEditDialog">
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="审核结果：">
          <el-radio-group v-model="dialogFormData.status">
            <el-radio :label="1">通过</el-radio>
            <el-radio :label="-1">不通过</el-radio>
            <el-radio :label="-3">驳回</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="商户名称：" v-if="dialogFormData.status == 1">
          <el-select v-model="dialogFormData.shopId" clearable filterable @change="changeShop">
            <el-option v-for="item in shopData" :value="item.id" :label="`${item.name}【${item.id}】`" :key="item.id">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="商户Id：" v-if="dialogFormData.shopId">
          {{ dialogFormData.shopId }}
        </el-form-item>
        <el-form-item label="审核不通过原因：" v-if="dialogFormData.status == -1"
          :rules="[{ required: true, message: '请填写审核不通过原因', trigger: 'blur' }]">
          <el-input type="textarea" :rows="5" placeholder="请填写审核不通过原因" v-model="dialogFormData.remarks">
          </el-input>
        </el-form-item>
        <el-form-item label="驳回原因：" v-if="dialogFormData.status == -3"
          :rules="[{ required: true, message: '请填写驳回原因', trigger: 'blur' }]">
          <el-input type="textarea" :rows="5" placeholder="请填写驳回原因" v-model="dialogFormData.remarks">
          </el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="submitForm">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import { GetShops } from "@/api/shjl-api";

import { getDraftCircle, auditDraftCircle } from "@/api/community-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor
  },
  data() {
    return {
      formData: {},
      typeData: {
        1: "玩家塘",
        2: "店铺塘",
        3: "店铺分塘"
      },
      isShowEditDialog: false,
      dialogFormData: {},
      shopData: []
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getDraftCircle();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    changeShop(id) {
      if (id) {
        var shop = this.shopData.find(x => x.id == id);
        if (shop) {
          this.dialogFormData.shopId = shop.id;
          this.dialogFormData.shopName = shop.name;
        }
      } else {
        this.dialogFormData.shopId = "";
        this.dialogFormData.shopName = "";
      }
    },
    audit() {
      this.getShopData();
      this.dialogFormData = _.cloneDeep({
        id: this.formData.ID,
        status: 1,
        shopId: "",
        shopName: "",
        remarks: ""
      });
      this.isShowEditDialog = true;
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
    },
    getDraftCircle() {
      var self = this;
      if (self.formData.id > 0) {
        getDraftCircle({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.formData = _.cloneDeep(response.d.data);
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => { });
      } else {
        self.$message.error("操作异常");
      }
    },
    submitForm() {
      this.$refs.dialogFormData.validate(valid => {
        if (valid) {
          this.dialogFormData.mallId = this.mallId;
          var formData = {
            ...this.dialogFormData
          }
          if (formData.status == 1) {
            formData.ShopInfo = {
              Id: formData.shopId,
              Name: formData.shopName
            }
            if (formData.shopId) {
              this.auditCircle(formData);
            }else{
              this.$confirm("当前塘尚未选择店铺，是否确认通过?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
              })
                .then(() => {
                  this.auditCircle(formData);
                }).catch(() => { });
            }
          } else if (formData.status == -1||formData.status == -3) {
            formData.ShopInfo = {}
            this.auditCircle(formData);
          } else {
            this.$message.error("参数异常");
          }

        } else {
          return false;
        }
      });
    },
    auditCircle(formData) {
      auditDraftCircle(formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
                location.reload()
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    }
  }
};
</script>
