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
          <div class="mg-tit-bar-h2">
            <h2>首页头部导航组件</h2>
          </div>

           <el-form-item label="是否开启大会员" label-width="170px" prop="IsLargeMember">
              <el-switch v-model="formData.IsLargeMember"></el-switch>
          </el-form-item>

          <el-form-item label="导航背景图" prop="NavBgImg">
            <el-col :span="11">
              <custom-upload
                :height="190"
                :width="750"
                :ShowSty="{
                  width: 375,
                  height: 95
                }"
                fKey="NavBgImg"
                v-model="formData"
                tipwidth="375px"
              ></custom-upload>
            </el-col>
          </el-form-item>

          <el-form-item>
            <el-button type="primary" @click="submitForm(1)">保存导航配置</el-button>
          </el-form-item>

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
          </el-form-item>

          <!-- 首页Banner组件 -->
          <div class="mg-tit-bar-h2">
            <h2>首页Banner组件</h2>
          </div>

          <el-form-item label="首页Banner组件">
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
            <el-button type="primary" @click="submitForm(2)">保存滚屏配置</el-button>
          </el-form-item>

          <!-- 八个按钮组件 -->
          <div class="mg-tit-bar-h2">
            <h2>八个按钮组件</h2>
          </div>
          <el-form-item label="组件背景图" prop="BgImg">
            <el-col :span="11">
              <custom-upload
                :height="326"
                :width="750"
                :ShowSty="{
                  width: 375,
                  height: 163
                }"
                fKey="ButtonBgImg"
                v-model="formData"
                tipwidth="375px"
              ></custom-upload>
            </el-col>
          </el-form-item>
          <el-form-item label="八个按钮组件">
            <el-button
              type="primary"
              icon="el-icon-plus"
              @click="addButtonVisible = !addButtonVisible"
              plain
              >添加按钮</el-button
            >
          </el-form-item>
          <el-form-item label="" prop="ButtonModel" style="width: 1000px">
            <el-table :data="formData.ButtonModel.PhotoList" style="width: 100%">
              <el-table-column prop="Name" label="按钮标题"> </el-table-column>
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
                    @click="moveUpFuncItem($index, formData.ButtonModel.PhotoList)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.ButtonModel.PhotoList.length - 1"
                    @click="moveDownFuncItem($index, formData.ButtonModel.PhotoList)"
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
                      photoModel = row;
                      addButtonVisible = true;
                    "
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="formData.ButtonModel.PhotoList.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="submitForm(3)">保存按钮组件配置</el-button>
          </el-form-item>

          <!-- 首页 磁片 组件 -->
          <div class="mg-tit-bar-h2">
            <h2>首页磁片组件</h2>
          </div>

          <el-form-item label="" prop="">
            <el-col class="line" :span="2">示例：</el-col>
            <el-col :span="6">
              <img
                src="https://i1.mallcoo.cn/sp_mall/71050247-f42f-4544-9a3b-1d9ef30042e8.png"
                width="250"
                height="134"
              />
            </el-col>
            <el-col class="line" :span="2">示例：</el-col>
            <el-col :span="6">
              <img
                src="https://i1.mallcoo.cn/sp_mall/7c060152-54fa-4867-a2eb-631692643a53.png"
                width="250"
                height="114"
              />
            </el-col>
          </el-form-item>

          <el-form-item label="首页磁片组件">
            <el-button
              type="primary"
              icon="el-icon-plus"
              @click="addCeramicVisible = !addCeramicVisible"
              plain
              >添加磁片图片</el-button
            >
          </el-form-item>
          <el-form-item label="" prop="CeramicModel" style="width: 1000px">
            <el-table :data="formData.CeramicModel.PhotoList" style="width: 100%">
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
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.CeramicModel.PhotoList)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.CeramicModel.PhotoList.length - 1"
                    @click="moveDownFuncItem($index, formData.CeramicModel.PhotoList)"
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
                      addCeramicVisible = true;
                    "
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="formData.CeramicModel.PhotoList.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="submitForm(4)">保存磁片组件配置</el-button>
          </el-form-item>

          <!-- 首页 配置 组件 -->
          <div class="mg-tit-bar-h2">
            <h2>组件配置</h2>
          </div>
          <el-form-item label="组件配置">
            <el-button
              type="primary"
              icon="el-icon-plus"
              @click="addComponentVisible = !addComponentVisible"
              plain
              >添加组件配置</el-button
            >
          </el-form-item>
          <el-form-item label="" prop="ComponentList" style="width: 1000px">
            <el-table :data="formData.ComponentList" style="width: 100%">
              <el-table-column prop="Type" label="组件用途">
                <template slot-scope="{ row }">
                  {{ componentType[row.Type] }}
                </template>
              </el-table-column>
              <el-table-column prop="BgImg" label="组件背景图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.BgImg, 80, 80)" />
                </template>
              </el-table-column>
              <el-table-column prop="Title" label="组件标题"> </el-table-column>
              <el-table-column prop="MoreTitle" label="更多标题"> </el-table-column>
              <el-table-column prop="MoreUrl" label="更多跳转地址"> </el-table-column>
              <el-table-column prop="ColumnNum" label="每行数量"> </el-table-column>
              <el-table-column prop="RowNum" label="行数"> </el-table-column>

              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button
                    type="text"
                    size="small"
                    @click="
                      row.update = true;
                      row.Type += '';
                      ComponentModel = row;
                      addComponentVisible = true;
                    "
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="formData.ComponentList.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item>
            <el-button type="primary" @click="submitBatchForm()">保存该组件配置</el-button>
            <!-- <el-button @click="CancleForm()">取消</el-button> -->
          </el-form-item>
        </el-form>
      </div>
    </div>

    <!-- 弹框新增 Banner  -->
    <el-dialog
      :title="'新增Banner'"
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
        <el-form-item label="Banner图片" prop="Photo">
          <custom-upload
            :height="480"
            :width="750"
            :ShowSty="{
              width: 188,
              height: 120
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
        <el-button type="primary" @click="btnAddPhotoModel(2)">提 交</el-button>
        <el-button type="primary" @click="btnCancelPhotoModel">取 消</el-button>
      </div>
    </el-dialog>
    <!-- 弹框新增 Banner  -->

    <!-- 弹框新增 Button  -->
    <el-dialog
      :title="'新增按钮'"
      :visible.sync="addButtonVisible"
      width="1000px"
      @close="photoModel.update = false"
    >
      <el-form
        label-position="right"
        :rules="rules"
        ref="photoModel"
        label-width="120px"
        :model="photoModel"
        v-if="addButtonVisible"
      >
        <el-form-item label="按钮图片" prop="Photo">
          <custom-upload
            :height="80"
            :width="80"
            :ShowSty="{
              width: 80,
              height: 80
            }"
            fKey="Photo"
            v-model="photoModel"
          ></custom-upload>
        </el-form-item>
        <el-form-item label="按钮标题" prop="Name">
          <el-input
            v-model="photoModel.Name"
            type="text"
            placeholder="请输入按钮标题"
            maxlength="10"
            show-word-limit
            style="width: 80%"
          ></el-input>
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
        <el-button type="primary" @click="btnAddPhotoModel(3)">提 交</el-button>
        <el-button type="primary" @click="btnCancelPhotoModel">取 消</el-button>
      </div>
    </el-dialog>
    <!-- 弹框新增 Button  -->

    <!-- 弹框新增 Ceramic  -->
    <el-dialog
      :title="'新增磁片图片'"
      :visible.sync="addCeramicVisible"
      width="1000px"
      @close="photoModel.update = false"
    >
      <el-form
        label-position="right"
        :rules="rules"
        ref="photoModel"
        label-width="120px"
        :model="photoModel"
        v-if="addCeramicVisible"
      >
        <el-form-item label="磁片图片" prop="Photo">
          <custom-upload
            :height="100"
            :width="100"
            :check="false"
            :ShowSty="{
              width: 100,
              height: 100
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
        <el-button type="primary" @click="btnAddPhotoModel(4)">提 交</el-button>
        <el-button type="primary" @click="btnCancelPhotoModel">取 消</el-button>
      </div>
    </el-dialog>
    <!-- 弹框新增 Ceramic  -->

    <!-- 弹框新增 Component  -->
    <el-dialog
      :title="'新增组件配置'"
      :visible.sync="addComponentVisible"
      width="1000px"
      @close="ComponentModel.update = false"
    >
      <el-form
        label-position="right"
        :rules="rules"
        ref="ComponentModel"
        label-width="120px"
        :model="ComponentModel"
        v-if="addComponentVisible"
      >
        <el-form-item label="组件类型" prop="Type">
          <el-select v-model="ComponentModel.Type" placeholder="组件类型" style="width: 80%">
            <el-option
              v-for="(item, index) in componentType"
              :value="index + ''"
              :key="index"
              :label="item"
              :disabled="disabledBtn(item, index)"
            ></el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="组件背景图片" prop="BgImg">
          <custom-upload
            :height="100"
            :width="100"
            :check="false"
            :ShowSty="{
              width: 100,
              height: 100
            }"
            fKey="BgImg"
            v-model="ComponentModel"
          ></custom-upload>
        </el-form-item>

        <el-form-item label="组件标题" prop="Title">
          <el-input
            v-model="ComponentModel.Title"
            style="width: 80%"
            type="text"
            placeholder="请输入组件标题"
            maxlength="10"
            show-word-limit
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="查看更多标题" prop="MoreTitle">
          <el-input
            v-model="ComponentModel.MoreTitle"
            style="width: 80%"
            type="text"
            placeholder="请输入查看更多"
            maxlength="10"
            show-word-limit
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="每行数量" prop="ColumnNum">
          <el-input
            v-model.number="ComponentModel.ColumnNum"
            style="width: 80%"
            type="number"
            placeholder="请输入每行展示数量"
            maxlength="2"
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="行数" prop="RowNum">
          <el-input
            v-model.number="ComponentModel.RowNum"
            style="width: 80%"
            type="number"
            placeholder="请输入组件展示行数"
            maxlength="2"
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="更多跳转地址" prop="MoreSysID">
          <custom-system
            ref="editSys"
            :sysId="ComponentModel.MoreSysID"
            v-model="ComponentModel.MoreSysID"
          ></custom-system>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAddComponentModel(3)">提 交</el-button>
        <el-button type="primary" @click="btnCancelPhotoModel">取 消</el-button>
      </div>
    </el-dialog>
    <!-- 弹框新增 Component  -->
  </div>
</template>





<script>
import { GetHomeConfigByMallID, UpdateHomeConfig, UpdateBathComponent } from "@/api/homeconfig-api";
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
        NavBgImg: "",
        IsLargeMember: false,
        AlertBgImg: "",
        IsChangeMemberInfo: false,
        ButtonBgImg:"",
        BannerModel: {}, // banner 组件
        ButtonModel: {}, // 八个按钮组件
        CeramicModel: {}, //磁片组件
        ComponentList: [] //组件列表：配置图片+跳转链接 列表
      },
      addBannerVisible: false,
      addButtonVisible: false,
      addCeramicVisible: false,
      addComponentVisible: false,
      ComponentModel: {
        ID: 0,
        update: false,
        Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀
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
        11: "活动秒杀组件 (建议背景尺寸690*640)"
      },
      ceramicModelTypeName: {
        0: "模块一",
        1: "模块二",
        2: "模块三",
        3: "模块四"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getHomeConfigByMallID();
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
    getHomeConfigByMallID() {
      GetHomeConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d) {
            var components = res.d;
            var cList = [];
            components.forEach(component => {
              const tmp = { ...component };
              switch (tmp.Type) {
                case 1:
                  this.formData.NavBgImg = tmp.BgImg;
                  this.formData.IsLargeMember = tmp.IsLargeMember;
                  break;
                case 2:
                  this.formData.BannerModel = tmp;
                  break;
                case 3:
                  this.formData.ButtonModel = tmp;
                  this.formData.ButtonBgImg = tmp.BgImg;
                  break;
                case 4:
                  this.formData.CeramicModel = tmp;
                  break;
                case 5:
                case 6:
                case 7:
                case 8:
                case 11:
                  cList.push(tmp);
                  break;
                case 13:
                  this.formData.AlertBgImg = tmp.BgImg;
                  this.formData.IsChangeMemberInfo = tmp.IsLargeMember;
                  break;
                default:
                  break;
              }
            });
            this.formData.ComponentList = cList;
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
            if (type == 2) {
              var componentModel = this.ComponentModel;
              if (JSON.stringify(this.formData.BannerModel) != "{}") {
                componentModel = this.formData.BannerModel;
              }
              if (componentModel.PhotoList == null) {
                componentModel.PhotoList = [];
              }
              componentModel.PhotoList.push(this.photoModel);
              componentModel.Type = 2; //滚屏
              this.formData.BannerModel = componentModel;
            } else if (type == 3) {
              var componentModel = this.ComponentModel;
              if (JSON.stringify(this.formData.ButtonModel) != "{}") {
                componentModel = this.formData.ButtonModel;
              }
              if (componentModel.PhotoList == null) {
                componentModel.PhotoList = [];
              }
              componentModel.PhotoList.push(this.photoModel);
              componentModel.Type = 3; //滚屏
              this.formData.ButtonModel = componentModel;
            } else if (type == 4) {
              var componentModel = this.ComponentModel;
              if (JSON.stringify(this.formData.CeramicModel) != "{}") {
                componentModel = this.formData.CeramicModel;
              }
              if (componentModel.PhotoList == null) {
                componentModel.PhotoList = [];
              }
              componentModel.PhotoList.push(this.photoModel);
              componentModel.Type = 4; //磁片链接
              this.formData.CeramicModel = componentModel;
            }
          }

          this.addBannerVisible = false;
          this.addButtonVisible = false;
          this.addCeramicVisible = false;
          this.photoModel = {
            update: false,
            Name: null,
            Photo: null,
            Link: null,
            SysfunctionID: ""
          };
          this.ComponentModel = {
            Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀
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
    async btnAddComponentModel() {
      var sysData = await this.$refs.editSys.getSysfunctionData();
      if (sysData != null) {
        this.ComponentModel.MoreUrl = sysData.Url;
        this.ComponentModel.MoreSysID = sysData.SysId;
      }
      this.$refs.ComponentModel.validate(valid => {
        if (valid) {
          if (!this.ComponentModel.update) {
            this.formData.ComponentList.push(this.ComponentModel);
          }
          this.addBannerVisible = false;
          this.addButtonVisible = false;
          this.addCeramicVisible = false;
          this.addComponentVisible = false;
          this.photoModel = {
            update: false,
            Name: null,
            Photo: null,
            Link: null,
            SysfunctionID: ""
          };
          this.ComponentModel = {
            Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀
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
      this.addButtonVisible = false;
      this.addCeramicVisible = false;
      this.addComponentVisible = false;

      this.photoModel = {
        update: false,
        Name: null,
        Photo: null,
        Link: null,
        SysfunctionID: ""
      };
      this.ComponentModel = {
        Type: null, //组件模块类型 0:空 1:导航  2:滚屏、3:按钮、4:磁片(图文)、5:权益、6:换礼、7:活动、8:优惠、11:活动秒杀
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
        case 1:
          data.Type = 1;
          data.BgImg = this.formData.NavBgImg;
          data.IsLargeMember = this.formData.IsLargeMember;
          break;
        case 2:
          data = this.formData.BannerModel;
          data.Type = 2;
          break;
        case 3:
          data = this.formData.ButtonModel;
          data.BgImg = this.formData.ButtonBgImg;
          data.Type = 3;
          break;
        case 4:
          data = this.formData.CeramicModel;
          data.Type = 4;
          break;
        case 13:
          data.Type = 13;
          data.BgImg = this.formData.AlertBgImg;
          data.IsLargeMember = this.formData.IsChangeMemberInfo;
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
    submitBatchForm() {
      var postData = {
        ComponentList: this.formData.ComponentList
      };
      UpdateBathComponent(postData).then(response => {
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