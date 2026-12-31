<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item label="拍照积分：" prop="IsPhotoPoint" class="wd-600">
              <el-switch v-model="formData.IsPhotoPoint" @change="formData.PhotoPointShops=[];formData.PhotoPointContentId=''"> </el-switch>
            </el-form-item>
            <template v-if="formData.IsPhotoPoint">
              <el-form-item label="规则Id：" prop="PhotoPointContentId" class="wd-600">
                <el-input
                  v-model="formData.PhotoPointContentId"
                  placeholder="请输入文章ID"
                ></el-input>
              </el-form-item>
              <el-form-item label="支持商户：" prop="PhotoPointShops" class="wd-600">
                <el-button type="primary" @click="addShop('PhotoPointShops')">添加商户</el-button>
              </el-form-item>
              <el-form-item
                label=""
                prop="PhotoPointShops"
                class="wd-1000"
                v-if="formData.PhotoPointShops && formData.PhotoPointShops.length > 0"
              >
                <el-tooltip
                  v-for="(subitem,index) in data.filter(x => {
                    return formData.PhotoPointShops.some(y => y == x.id);
                  })"
                  :key="subitem.id"
                  effect="dark"
                  :content="subitem.name"
                  placement="top-start"
                >
                <div class="button-container">
                    <el-button
                      class="main-button"
                      @mouseenter="showX = true"
                      @mouseleave="showX = false"
                    >
                      {{ subitem.name }}
                    </el-button>
                    <div class="x-icon-container">
                      <el-button class="x-icon" @click="formData.PhotoPointShops.splice(formData.PhotoPointShops.indexOf(subitem.id), 1)">X</el-button>
                    </div>
                  </div>
                </el-tooltip>
              </el-form-item>
              <hr style="    border: 0;
    height: 1px;
    background-color: #c0baba;"/>
            </template>
            <el-form-item label="扫码积分：" prop="IsScanPoint" class="wd-600">
              <el-switch v-model="formData.IsScanPoint" @change="formData.ScanShops=[];formData.ScanContentId=''"> </el-switch>
            </el-form-item>
            <template v-if="formData.IsScanPoint">
              <el-form-item label="规则Id：" prop="ScanContentId" class="wd-600">
                <el-input v-model="formData.ScanContentId" placeholder="请输入文章ID"></el-input>
              </el-form-item>
              <el-form-item label="支持商户：" prop="ScanShops" class="wd-1000">
                <el-button type="primary" @click="addShop('ScanShops')">添加商户</el-button>
              </el-form-item>
              <el-form-item
                label=""
                prop="ScanShops"
                class="wd-1000"
                v-if="formData.ScanShops && formData.ScanShops.length > 0"
              >
                <el-tooltip
                  v-for="(subitem,index) in data.filter(x => {
                    return formData.ScanShops.some(y => y == x.id);
                  })"
                  :key="subitem.id"
                  effect="dark"
                  :content="subitem.name"
                  placement="top-start"
                >
                <div class="button-container">
                    <el-button
                      class="main-button"
                      @mouseenter="showX = true"
                      @mouseleave="showX = false"
                    >
                      {{ subitem.name }}
                    </el-button>
                    <div class="x-icon-container">
                      <el-button class="x-icon" @click="formData.ScanShops.splice(formData.ScanShops.indexOf(subitem.id), 1)">X</el-button>
                    </div>
                  </div>
                </el-tooltip>
              </el-form-item>
              <hr style="    border: 0;
    height: 1px;
    background-color: #c0baba;"/>
            </template>
            <el-form-item label="AI票据：" prop="IsAIPoint" class="wd-600">
              <el-switch v-model="formData.IsAIPoint" @change="formData.AIShops=[];formData.AIContentId=''"> </el-switch>
            </el-form-item>
            <template v-if="formData.IsAIPoint">
              <el-form-item label="规则Id：" prop="AIContentId" class="wd-600">
                <el-input v-model="formData.AIContentId" placeholder="请输入文章ID"></el-input>
              </el-form-item>
              <el-form-item label="支持商户：" prop="AIShops" class="wd-1000">
                <el-button type="primary" @click="addShop('AIShops')">添加商户</el-button>
              </el-form-item>
              <el-form-item
                label=""
                prop="ScanShops"
                class="wd-1000"
                v-if="formData.AIShops && formData.AIShops.length > 0"
              >
                <el-tooltip
                  v-for="(subitem,index) in data.filter(x => {
                    return formData.AIShops.some(y => y == x.id);
                  })"
                  :key="subitem.id"
                  effect="dark"
                  :content="subitem.name"
                  placement="top-start"
                >
                  <div class="button-container">
                    <el-button
                      class="main-button"
                      @mouseenter="showX = true"
                      @mouseleave="showX = false"
                    >
                      {{ subitem.name }}
                    </el-button>
                    <div class="x-icon-container">
                      <el-button class="x-icon" @click="formData.AIShops.splice(formData.AIShops.indexOf(subitem.id), 1)">X</el-button>
                    </div>
                  </div>
                </el-tooltip>
              </el-form-item>
              <hr style="    border: 0;
    height: 1px;
    background-color: #c0baba;"/>
            </template>
            <el-form-item label="商圈积分：" prop="IsWxMiniAppPoint" class="wd-600">
              <el-switch v-model="formData.IsWxMiniAppPoint" @change="formData.WxMiniAppShops=[];formData.WxMiniAppContentId=''"> </el-switch>
            </el-form-item>
            <template v-if="formData.IsWxMiniAppPoint">
              <el-form-item label="规则Id：" prop="WxMiniAppContentId" class="wd-600">
                <el-input
                  v-model="formData.WxMiniAppContentId"
                  placeholder="请输入文章ID"
                ></el-input>
              </el-form-item>
              <el-form-item label="支持商户：" prop="WxMiniAppShops" class="wd-1000">
                <el-button type="primary" @click="addShop('WxMiniAppShops')">添加商户</el-button>
              </el-form-item>
              <el-form-item
                label=""
                prop="ScanShops"
                class="wd-1000"
                v-if="formData.WxMiniAppShops && formData.WxMiniAppShops.length > 0"
              >
                <el-tooltip
                  v-for="(subitem,index) in data.filter(x => {
                    return formData.WxMiniAppShops.some(y => y == x.id);
                  })"
                  :key="subitem.id"
                  effect="dark"
                  :content="subitem.name"
                  placement="top-start"
                >
                <div class="button-container">
                    <el-button
                      class="main-button"
                      @mouseenter="showX = true"
                      @mouseleave="showX = false"
                    >
                      {{ subitem.name }}
                    </el-button>
                    <div class="x-icon-container">
                      <el-button class="x-icon" @click="formData.WxMiniAppShops.splice(formData.WxMiniAppShops.indexOf(subitem.id), 1)">X</el-button>
                    </div>
                  </div>
                </el-tooltip>
              </el-form-item>
              <hr style="    border: 0;
    height: 1px;
    background-color: #c0baba;"/>
            </template>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
              <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog width="80%" title="选择商户" :visible.sync="dialogVisible">
      <div class="content">
        <div class="header">
          <el-checkbox v-model="checkedAll" class="checkedAll" @change="CheckAll"
            >全部商户</el-checkbox
          >
          <el-select
            clearable
            v-model="Searchkey"
            @change="Searchkeychange"
            class="Searchkey"
            filterable
            placeholder="搜索选择商户"
          >
            <el-option
              v-for="(item, index) in data.filter(x => {
                return !x.disabled;
              })"
              :key="index"
              :label="item.name"
              :value="item"
            ></el-option>
          </el-select>
        </div>
        <div class="shopContent" :if="item.id" v-for="(item, index) in data2" :key="index">
          <el-checkbox @change="typeChange(item.checkedAll, item.id)" v-model="item.checkedAll">{{
            item.name
          }}</el-checkbox>
          <br />

          <el-tooltip
            class="item"
            v-for="subitem in data.filter(x => {
              return x.typeID == item.id;
            })"
            :key="subitem.id"
            effect="dark"
            :content="subitem.name"
            placement="top-start"
          >
            <el-checkbox-button
              @change="subitemChecked(subitem)"
              v-model="subitem.checked"
              class="el-checkbox-button"
              :disabled="subitem.disabled"
              >{{ subitem.name }}
            </el-checkbox-button>
          </el-tooltip>
        </div>
      </div>
      <span slot="footer" class="dialog-title">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="btnOk">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import coupon from "@/components/Coupon";
import moment from "moment";
import { mapGetters } from "vuex";

import { getShopPointConfig, updateShopPointConfig } from "@/api/shopPointConfig-api";
import { GetShops } from "@/api/shjl-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      formData: {
        IsPhotoPoint:false,
        PhotoPointShops: [],
        PhotoPointContentId: "",
        IsScanPoint:false,
        ScanShops: [],
        ScanContentId: "",
        IsAIPoint:false,
        AIShops: [],
        AIContentId: "",
        IsWxMiniAppPoint:false,
        WxMiniAppShops: [],
        WxMiniAppContentId: "",
      },
      dialogVisible: false,
      data2: [],
      data: [],
      checkedAll: false,
      Searchkey: "",
      field: "",
      loading: false
    };
  },
  mounted() {
    GetShops({}).then(response => {
      this.data2 = response.data.data2;
      response.data.data.forEach(item => {
        item.checked = false;
        item.disabled = false;
      });
      this.data = response.data.data;
    });
    getShopPointConfig({ MallID: this.mallId }).then(response => {
      if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
        this.formData = response.d.data;
      }
    });
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    CheckAll(v1) {
      this.data2.forEach(x => (x.checkedAll = v1));
      this.data.filter(x => {
          return !x.disabled;
        }).forEach(x => (x.checked = v1));
    },
    btnOk() {
      var list=this.formData[this.field]||[]
      this.formData[this.field]=[...list,...this.data.filter(x => x.checked).map(x => x.id)];
      this.dialogVisible = false;
    },
    Searchkeychange(v1) {
      v1.checked = true;
      this.Searchkey = v1.name;
    },
    typeChange(checkedAll, typeId) {
      this.data
        .filter(x => {
          return x.typeID == typeId&&!x.disabled;
        })
        .forEach(element => {
          element.checked = checkedAll;
        });
    },
    addShop(field) {
      this.field = field;
      this.dialogVisible = true;
      this.data.forEach(item => {
        item.checked = false;
        item.disabled =
          this.formData.PhotoPointShops?.some(x => item.id == x) ||
          this.formData.AIShops?.some(x => item.id == x) ||
          this.formData.ScanShops?.some(x => item.id == x) ||
          this.formData.WxMiniAppShops?.some(x => item.id == x);
      });
      this.data2.forEach(item => {
        item.checkedAll = false
      });
      this.checkedAll=false
      console.log(this.data, "this.data");
    },
    submitForm() {},
    subitemChecked(v1) {
      if (
        this.data.filter(x => x.TypeID == v1.TypeID).length ==
        this.data.filter(x => x.TypeID == v1.TypeID && x.checked).length
      ) {
        this.data2
          .filter(x => x.id == v1.TypeID)
          .forEach(x => {
            x.checkedAll = v1.checked;
          });
      } else {
        this.data2
          .filter(x => x.id == v1.TypeID)
          .forEach(x => {
            x.checkedAll = false;
          });
      }
    },
    submitForm() {
      updateShopPointConfig({ ...this.formData , MallID: this.mallId}).then(response => {
        if (response.m == 1 && response.d.bizCode == 1) {
          this.$message.success({
            message: "保存成功！",
            onClose: () => {
              getShopPointConfig({ MallID: this.mallId }).then(response => {
                if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
                  this.formData = response.d.data;
                }
              });
            }
          });
        } else {
          this.$message.error(response.d.msg || response.e);
        }
      });
    }
  }
};
</script>
<style scoped>
.content {
  height: 600px;
  overflow-y: scroll;
}

.el-checkbox-button {
  margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  width: 100px;
  display: inline-block;
  border: 1px solid #dcdfe6;
}

.Searchkey {
  margin-left: 30%;
  width: 300px;
}

.shopContent {
  margin: 2.5%;
}

.checkedAll {
  margin-left: 2%;
}

.header {
  margin-top: 30px;
}

.el-dialog__header {
  width: 100%;
}
.button-container {
  position: relative;
  display: inline-block;
  margin: 20px 20px 20px 0;
}

.main-button {
  /* 主按钮样式 */
}

.x-icon-container {
    
  position: absolute;
  top: 0;
  right:10px;
  transform: translate(100%, -50%);
  z-index: 10;
}

.x-icon {
    background-color: #ffffff;
    color: #DCDFE6;
  border: none;
  padding: 2px 4px;
  border-radius: 50%;
  font-size: 12px;
  cursor: pointer;
}
</style>
