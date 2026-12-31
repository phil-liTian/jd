<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="150px" v-if="!loading">

          <div class="mg-tit-bar-h2">
            <h2>完善资料弹框组件</h2>
          </div>

          <el-form-item label="开启完善会员信息判断" label-width="200px" prop="IsChangeMemberInfo">
            <el-switch v-model="formData.IsChangeMemberInfo"></el-switch>
          </el-form-item>

          <el-form-item label="维护会员信息资料弹框图" label-width="200px" prop="AlertBgImg">
            <el-col :span="11" style="width: 100%">
              <custom-upload :check="false" :height="800" :width="750" :ShowSty="{
                width: 250,
                height: 265
              }" fKey="AlertBgImg" v-model="formData"></custom-upload>
            </el-col>
            <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传宽高尺寸为750PX*800PX的图片</span
          >
          </el-form-item>

          <el-form-item>
            <el-button type="primary" @click="submitForm(13)">保存弹框配置</el-button>
            <el-button @click="CancelForm()">取消</el-button>
          </el-form-item>


          <div :style="IsYueBei?'display:none;':''">

            <!-- 首页 瀑布流内容 组件 -->
            <div class="mg-tit-bar-h2">
              <h2>首页瀑布流组件</h2>
            </div>

            <el-row>
              <el-col :span="6">
                <el-form-item label="内容选择">
                  <el-select v-model="formData.AID" filterable placeholder="请选择" clearable style="width: 100%"
                    @change="selectCategory">
                    <el-option :key="0" label="请选择" :value="0"></el-option>
                    <el-option v-for="item in ArticleCategoryList" :key="item.ID" :label="item.Title" :value="item.ID">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <!-- <el-form-item> -->
                <el-select v-model="formData.SID" filterable placeholder="请选择" clearable
                  style="margin-left: 20px; width:80%;">
                  <el-option :key="0" label="请选择" :value="0"></el-option>
                  <el-option v-for="item in SubArticleCategoryList" :key="item.ID" :label="item.Title" :value="item.ID">
                  </el-option>
                </el-select>
                <!-- </el-form-item> -->
              </el-col>
            </el-row>

            <el-form-item>
              <el-button type="primary" @click="submitForm(14)">保存瀑布流配置</el-button>
              <el-button @click="CancelForm()">取消</el-button>
            </el-form-item>


            <!-- 首页 橱窗 组件 -->
            <div class="mg-tit-bar-h2">
              <h2>首页1+3橱窗组件</h2>
            </div>

            <el-form-item label="" prop="">
              <el-col class="line" :span="2">示例：</el-col>
              <el-col :span="6">
                <img src="https://i1.mallcoo.cn/sp_mall/75f5b276-b0aa-4634-9c6c-035d4b864c31.png" width="250"
                  height="134" />
              </el-col>
            </el-form-item>

            <el-form-item label="1+3橱窗组件">
              <el-button type="primary" icon="el-icon-plus" @click="addShowWindowVisible = !addShowWindowVisible"
                plain>添加图片</el-button>
            </el-form-item>
            <el-form-item label="" prop="ShowWindowModel" style="width: 1000px">
              <el-table :data="formData.ShowWindowModel.PhotoList" style="width: 100%">
                <el-table-column prop="Text" label="名称">
                  <template slot-scope="{ $index }">
                    {{ ceramicModelTypeName[$index] }}
                  </template>
                </el-table-column>
                <el-table-column prop="Photo" label="缩略图">
                  <template slot-scope="{ row }">
                    <img :src="formatImgUrl(row.Photo, 80, 80)" />
                  </template>
                </el-table-column>
                <el-table-column prop="Link" label="跳转地址"> </el-table-column>
                <el-table-column prop="IDNum" label="位置顺序">
                  <template slot-scope="{ $index }">
                    <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                      @click="moveUpFuncItem($index, formData.ShowWindowModel.PhotoList)"></el-button>
                    <el-button type="primary" icon="el-icon-bottom" circle
                      :disabled="$index == formData.ShowWindowModel.PhotoList.length - 1"
                      @click="moveDownFuncItem($index, formData.ShowWindowModel.PhotoList)"></el-button>
                  </template>
                </el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <el-button type="text" size="small"
                      @click="
                        row.update = true;
                      row.BtnType += '';
                      photoModel = row;
                      addShowWindowVisible = true;
                                                                                                                                                                      ">编辑</el-button>
                    <el-button type="text" size="small"
                      @click="formData.ShowWindowModel.PhotoList.splice($index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="submitForm(12)">保存橱窗组件配置</el-button>
              <el-button @click="CancelForm()">取消</el-button>
            </el-form-item>


          </div>

        </el-form>
      </div>
    </div>

    <!-- 弹框新增 Ceramic  -->
    <el-dialog :title="'新增橱窗组件图片'" :visible.sync="addShowWindowVisible" width="1000px" @close="photoModel.update = false">
      <el-form label-position="right" :rules="rules" ref="photoModel" label-width="120px" :model="photoModel"
        v-if="addShowWindowVisible">
        <el-form-item label="组件图片" prop="Photo">
          <custom-upload :height="100" :width="100" :check="false" :ShowSty="{
            width: 100,
            height: 100
          }" fKey="Photo" v-model="photoModel"></custom-upload>
        </el-form-item>
        <el-form-item label="跳转链接" prop="SysfunctionID">
          <custom-system ref="editSys" :sysId="photoModel.SysfunctionID"
            v-model="photoModel.SysfunctionID"></custom-system>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAddPhotoModel(12)">提 交</el-button>
        <el-button type="primary" @click="btnCancelPhotoModel">取 消</el-button>
      </div>
    </el-dialog>
    <!-- 弹框新增 Ceramic  -->

  </div>
</template>





<script>
import { GetHomeConfigByMallID, UpdateHomeConfig, GetArticleCategoryList } from "@/api/homeconfig-api";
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
      IsYueBei: false,
      formData: {
        ID: 0,
        AlertBgImg: "",
        IsChangeMemberInfo: false,
        ShowWindowModel: {}, //1+3橱窗组件
        AID: 0,
        SID: 0
      },
      ArticleCategoryList: [],
      SubArticleCategoryList: [],
      addShowWindowVisible: false,
      ComponentModel: {
        ID: 0,
        update: false,
        Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀、12:1+3橱窗组件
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
        Title: [{ required: true, message: "请输入广告标题", trigger: "blur" }],
        MoreSysID: [{ required: true, message: "请选择跳转地址", trigger: "change" }],
        Type: [{ required: true, message: "请选择组件类型", trigger: "change" }],
        ColumnNum: [
          {
            required: true,
            type: "integer",
            min: 1,
            max: 10,
            message: "输入值必须介于1至10",
            trigger: "blur"
          }
        ],
        RowNum: [
          {
            required: true,
            type: "integer",
            min: 1,
            max: 5,
            message: "输入值必须介于1至5",
            trigger: "blur"
          }
        ]
      },
      loading: false,
      componentType: {
        5: "尊享权益组件 (建议背景尺寸690*506)",
        6: "积分换礼组件 (建议背景尺寸690*640)",
        7: "最新活动组件 (建议背景尺寸690*580)",
        8: "限时优惠组件 (建议背景尺寸690*356)",
        11: "活动秒杀组件 (建议背景尺寸690*640)",
        12: "1+3橱窗组件"
      },
      ceramicModelTypeName: {
        0: "图一",
        1: "图二",
        2: "图三",
        3: "图四"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.mallId == 11742 || this.mallId == 12527 || this.mallId == 12318) {
      this.IsYueBei = true;
    }
    this.getHomeConfigByMallID();
    this.getArticleCategoryList(0);
  },
  methods: {
    selectCategory(id) {
      if (id > 0) {
        this.getArticleCategoryList(id);
      }
    },
    formatImgUrl(path, width, height) {
      if (path == null || String.prototype.trim.call(path) === "") {
        return "";
      }
      return formatImgUrl(path, width, height);
    },
    getArticleCategoryList(pid) {
      var postData = {
        parentId: pid
      }
      this.SubArticleCategoryList = [];
      GetArticleCategoryList(postData).then(res => {
        if (res != null && res.length > 0) {
          if (pid == 0) {
            this.ArticleCategoryList = res;
          } else {
            this.SubArticleCategoryList = res;
          }
        }
      });
    },
    getHomeConfigByMallID() {
      GetHomeConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d) {
            var components = res.d;
            components.forEach(component => {
              const tmp = { ...component };
              switch (tmp.Type) {
                case 12:
                  this.formData.ShowWindowModel = tmp;
                  break;
                case 13:
                  this.formData.AlertBgImg = tmp.BgImg;
                  this.formData.IsChangeMemberInfo = tmp.IsLargeMember;
                  break;
                case 14:
                  this.formData.AID = tmp.ColumnNum;
                  this.formData.SID = tmp.RowNum;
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
            console.log("this.formData == " + JSON.stringify(this.formData));
            if (type == 12) {
              var componentModel = this.ComponentModel;
              if (JSON.stringify(this.formData.ShowWindowModel) != "{}") {
                componentModel = this.formData.ShowWindowModel;
              }
              if (componentModel.PhotoList == null) {
                componentModel.PhotoList = [];
              }
              componentModel.PhotoList.push(this.photoModel);
              componentModel.Type = 12;
              this.formData.ShowWindowModel = componentModel;
            }
          }

          this.addShowWindowVisible = false;
          this.photoModel = {
            update: false,
            Name: null,
            Photo: null,
            Link: null,
            SysfunctionID: ""
          };
          this.ComponentModel = {
            Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀、12:1+3橱窗组件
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
      this.addShowWindowVisible = false;

      this.photoModel = {
        update: false,
        Name: null,
        Photo: null,
        Link: null,
        SysfunctionID: ""
      };
      this.ComponentModel = {
        Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀、12:1+3橱窗组件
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
        case 13:
          data.Type = 13;
          data.BgImg = this.formData.AlertBgImg;
          data.IsLargeMember = this.formData.IsChangeMemberInfo;
          break;
        case 12:
          data = this.formData.ShowWindowModel;
          data.Type = 12;
          break;
        case 14:
          if (this.formData.AID <= 0 || this.formData.SID <= 0) {

            this.$message({
              message: "请选择内容分类",
              type: "error",
              onClose: () => { },
              duration: 2000
            });
            return;
          }
          data.Type = 14;
          data.ColumnNum = this.formData.AID;
          data.RowNum = this.formData.SID;
          break;
        default:
          break;
      }
      debugger;

      UpdateHomeConfig(data).then(response => {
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
    CancelForm() {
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