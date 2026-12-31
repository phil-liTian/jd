<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form
          ref="ruleForm"
          :rules="rules"
          :model="formData"
          label-width="150px"
          v-if="!loading"
        >
          <!-- 吾悦商场服务 -->
          <el-form-item label="吾悦商场服务">
            <el-button
              type="primary"
              icon="el-icon-plus"
              @click="addBannerVisible = !addBannerVisible"
              plain
              >添加图片</el-button
            >
          </el-form-item>
          <el-form-item label="" prop="BannerModel" style="width: 1000px">
            <el-table :data="formData.BannerModel.PhotoList" style="width: 100%">
              <el-table-column prop="Photo" label="缩略图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.Photo, 80, 80)" />
                </template>
              </el-table-column>
              <el-table-column prop="Link" label="跳转地址"> </el-table-column>
              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.BannerModel.PhotoList)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.BannerModel.PhotoList.length - 1"
                    @click="moveDownFuncItem($index, formData.BannerModel.PhotoList)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button
                    type="text"
                    size="small"
                    @click="
                      row.update = true;
                      row.BtnType += '';
                      photoModel = row;
                      addBannerVisible = true;
                    "
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="formData.BannerModel.PhotoList.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="submitForm(9)">保存配置</el-button>
            <el-button @click="CancleForm()">取消</el-button>
          </el-form-item>


        </el-form>
      </div>
    </div>

    <!-- 弹框新增 Banner  -->
    <el-dialog
      :title="'新增配置'"
      :visible.sync="addBannerVisible"
      width="1200px"
      @close="photoModel.update = false"
    >
      <el-form
        label-position="right"
        :rules="rules"
        ref="photoModel"
        label-width="120px"
        :model="photoModel"
        v-if="addBannerVisible"
      >
        <el-form-item label="配置图片" prop="Photo">
          <custom-upload
            :height="210"
            :width="490"
            :ShowSty="{
              width: 345,
              height: 105
            }"
            fKey="Photo"
            v-model="photoModel"
          ></custom-upload>
        </el-form-item>
        <el-form-item label="跳转链接" prop="SysfunctionID">
          <custom-system
            ref="editSys"
            :sysId="photoModel.SysfunctionID"
            v-model="photoModel.SysfunctionID"
          ></custom-system>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAddPhotoModel(9)">提 交</el-button>
        <el-button type="primary" @click="CancleForm">取 消</el-button>
      </div>
    </el-dialog>
    <!-- 弹框新增 Banner  -->

  </div>
</template>





<script>
import { GetMallServiceByMallID, UpdateMallService } from "@/api/homeconfig-api";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";

export default {
  components: {
    customUpload,
    customSystem
  },
  data() {
    return {
      formData: {
        ID: 0,
        BannerModel: {}, // banner 组件
      },
      addBannerVisible: false,
      ComponentModel: {
        ID: 0,
        update: false,
        Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、9:商场服务
        Title: null, //组件标题
        MoreTitle: null, //查看更多
        MoreUrl: null, //查看更多地址
        MoreSysID: null, //
        BgImg: null, //组件模块背景
        PhotoList: [], //组件内 配置内容
        ColumnNum: 0, //列数
        RowNum: 0 //行数
      },
      photoModel: {
        update: false,
        Name: null, //标题
        Photo: null, //模块背景
        Link: null,
        SysfunctionID: ""
      },
      rules: {
        Name: [{ required: true, message: "请输入标题", trigger: "blur" }],
        Photo: [{ required: true, message: "请选择图片", trigger: "change" }],
        SysfunctionID: [{ required: true, message: "请选择跳转地址", trigger: "change" }],
        MoreSysID: [{ required: true, message: "请选择跳转地址", trigger: "change" }]
      },
      loading: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getMallServiceByMallID();
  },
  methods: {
    formatImgUrl(path, width, height) {
      if (path == null || String.prototype.trim.call(path) === "") {
        return "";
      }
      return formatImgUrl(path, width, height);
    },
    disabledBtn(item, index) {
      return this.formData.ComponentList.filter(x => x.Type == index + "").length > 0;
    },
    getMallServiceByMallID() {
      GetMallServiceByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d) {
            var components = res.d;
            components.forEach(component => {
              const tmp = { ...component };
              switch (tmp.Type) {
                case 9://商场服务
                  this.formData.BannerModel = tmp;
                  break;
                default:
                  break;
              }
            });
          }
          this.loading = false;
        } else {
          this.$message({
            message: "获取数据失败",
            type: "error"
          });
        }
      });
    },
    async btnAddPhotoModel(type) {
      var sysData = await this.$refs.editSys.getSysfunctionData();
      if (sysData != null) {
        this.photoModel.Link = sysData.Url;
        this.photoModel.SysfunctionID = sysData.SysId;
      }
      this.$refs.photoModel.validate(valid => {
        if (valid) {
          if (!this.photoModel.update) {
            this.photoModel.update = false;
            if (type == 9) {
              var componentModel = this.ComponentModel;
              if (JSON.stringify(this.formData.BannerModel) != "{}") {
                componentModel = this.formData.BannerModel;
              }
              componentModel.PhotoList.push(this.photoModel);
              componentModel.Type = 9; //商场服务
              this.formData.BannerModel = componentModel;
            } 
          }
          this.addBannerVisible = false;
          this.photoModel = {
            update: false,
            Name: null,
            Photo: null,
            Link: null,
            SysfunctionID: ""
          };
          this.ComponentModel = {
            Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠
            Title: null, //组件标题
            More: null, //查看更多
            MoreUrl: null, //查看更多地址
            BgImg: null, //组件模块背景
            PhotoList: [], //组件内 配置内容
            ColumnNum: 0, //列数
            RowNum: 0 //行数
          };
          
        }
      });
    },

    btnCancelPhotoModel() {
      this.addBannerVisible = false;
      this.photoModel = {
        update: false,
        Name: null,
        Photo: null,
        Link: null,
        SysfunctionID: ""
      };
      this.ComponentModel = {
        Type: null, //
        Title: null, //组件标题
        More: null, //查看更多
        MoreUrl: null, //查看更多地址
        BgImg: null, //组件模块背景
        PhotoList: [], //组件内 配置内容
        ColumnNum: 0, //列数
        RowNum: 0 //行数
      };
    },

    //排序-上
    moveUpFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index - 1, 1, modelList[index])[0];
    },
    //排序-下
    moveDownFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index + 1, 1, modelList[index])[0];
    },
    submitForm(type) {
      var data = this.ComponentModel;
      switch (type) {
        case 9:
          data = this.formData.BannerModel;
          break;
        default:
          break;
      }
      UpdateMallService(data).then(response => {
        if (response.m == 1) {
          this.$message({
            message: "操作成功",
            type: "success",
            onClose: () => {
              // this.getHomeConfigByMallID()
            },
            duration: 2000
          });
        } else {
          this.$message.error(response.e);
        }
      });
    },


    CancleForm() {
      this.$router.go(-1);
    }
  }
};
</script>


<style lang="scss" scoped>
// 公共标题
.mg-tit-bar-h2 {
  display: flex;
  justify-content: space-between;
  height: 35px;
  line-height: 35px;
  padding: 0px 20px;
  //   border-bottom: 1px solid #e4e7ed;
  background-color: #eeeeee;
  margin-bottom: 10px;
  h2 {
    margin: 0px;
    font-size: 15px;
    color: #303133;
  }
  .text-btn {
    font-size: 16px;
    color: #409eff;
    cursor: pointer;
    i {
      font-size: 18px;
      margin-right: 3px;
    }
  }
  .act {
    margin: 9px 15px 0 0;
  }
}
</style>