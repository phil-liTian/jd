<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-tabs v-model="tabId" @tab-click="handleClick">
            <el-tab-pane label="首页配置" name="GreenIntegral-HomePage-Config">
              <el-form ref="homeFormData" :model="homeFormData" label-width="100px" v-if="tabId=='GreenIntegral-HomePage-Config'">
                <el-form-item label="轮播图：" prop="banner">
                  <el-button type="primary" @click="addImage(1)">添加图片</el-button>
                </el-form-item>
                <el-form-item label="" prop="banner">
                  <el-table :data="homeFormData.banner">
                    <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                    <el-table-column prop="Photo" label="缩略图">
                      <template slot-scope="{ row }">
                        <img :src="formatImgUrl(row.picture, 0, 0)" style="width: 80px" />
                      </template>
                    </el-table-column>
                    <el-table-column prop="systemDesc" label="打开内容">
                      <template slot-scope="{ row }">
                        {{ row.url }}
                      </template>
                    </el-table-column>
                    <el-table-column label="位置顺序">
                      <template slot-scope="{ $index }">
                        <el-button
                          type="primary"
                          icon="el-icon-top"
                          circle
                          :disabled="$index == 0"
                          @click="moveUpFuncItem($index, homeFormData.banner)"
                        >
                        </el-button>
                        <el-button
                          type="primary"
                          icon="el-icon-bottom"
                          circle
                          :disabled="$index == homeFormData.banner.length - 1"
                          @click="moveDownFuncItem($index, homeFormData.banner)"
                        >
                        </el-button>
                      </template>
                    </el-table-column>
                    <el-table-column label="操作">
                      <template slot-scope="{ row, $index }">
                        <el-button type="text" size="small" @click="editImage(1, $index, row)">
                          编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="homeFormData.banner.splice($index, 1)"
                          >删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
                <el-form-item
                  label="四图模板："
                  prop="fourIcon"
                  :rules="[{ validator: validateFourIcon, trigger: 'change' }]"
                >
                  <el-button type="primary" @click="addImage(2)">添加图片</el-button>
                </el-form-item>
                <el-form-item label="" prop="fourIcon">
                  <el-table :data="homeFormData.fourIcon">
                    <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                    <el-table-column prop="Photo" label="缩略图">
                      <template slot-scope="{ row }">
                        <img :src="formatImgUrl(row.picture, 0, 0)" style="width: 80px" />
                      </template>
                    </el-table-column>
                    <el-table-column prop="systemDesc" label="打开内容">
                      <template slot-scope="{ row }">
                        {{ row.url }}
                      </template>
                    </el-table-column>
                    <el-table-column label="位置顺序">
                      <template slot-scope="{ $index }">
                        <el-button
                          type="primary"
                          icon="el-icon-top"
                          circle
                          :disabled="$index == 0"
                          @click="moveUpFuncItem($index, homeFormData.fourIcon)"
                        >
                        </el-button>
                        <el-button
                          type="primary"
                          icon="el-icon-bottom"
                          circle
                          :disabled="$index == homeFormData.fourIcon.length - 1"
                          @click="moveDownFuncItem($index, homeFormData.fourIcon)"
                        ></el-button>
                      </template>
                    </el-table-column>
                    <el-table-column label="操作">
                      <template slot-scope="{ row, $index }">
                        <el-button type="text" size="small" @click="editImage(2, $index, row)">
                          编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="homeFormData.fourIcon.splice($index, 1)"
                          >删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
                <el-form-item
                  label="二图模板："
                  prop="twoIcon"
                  :rules="[{ validator: validateTwoIcon, trigger: 'change' }]"
                >
                  <el-button type="primary" @click="addImage(3)">添加图片</el-button>
                </el-form-item>
                <el-form-item label="" prop="twoIcon">
                  <el-table :data="homeFormData.twoIcon">
                    <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                    <el-table-column prop="Photo" label="缩略图">
                      <template slot-scope="{ row }">
                        <img :src="formatImgUrl(row.picture, 0, 0)" style="width: 80px" />
                      </template>
                    </el-table-column>
                    <el-table-column prop="systemDesc" label="打开内容">
                      <template slot-scope="{ row }">
                        {{ row.url }}
                      </template>
                    </el-table-column>
                    <el-table-column label="位置顺序">
                      <template slot-scope="{ $index }">
                        <el-button
                          type="primary"
                          icon="el-icon-top"
                          circle
                          :disabled="$index == 0"
                          @click="moveUpFuncItem($index, homeFormData.twoIcon)"
                        >
                        </el-button>
                        <el-button
                          type="primary"
                          icon="el-icon-bottom"
                          circle
                          :disabled="$index == homeFormData.twoIcon.length - 1"
                          @click="moveDownFuncItem($index, homeFormData.twoIcon)"
                        >
                        </el-button>
                      </template>
                    </el-table-column>
                    <el-table-column label="操作">
                      <template slot-scope="{ row, $index }">
                        <el-button type="text" size="small" @click="editImage(3, $index, row)">
                          编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="homeFormData.twoIcon.splice($index, 1)"
                          >删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
                <el-form-item label="上浮标：" prop="upperBuoyPicture">
                  <custom-upload
                    :height="114"
                    :width="164"
                    :check="false"
                    :ShowSty="{
                      width: upperBuoyImageInfo.width,
                      height: upperBuoyImageInfo.height
                    }"
                    fKey="upperBuoyPicture"
                    v-model="homeFormData"
                    @change="upperBuoyPictureChange()"
                  ></custom-upload>
                  <span
                    class="el-upload__tip"
                    style="
                      color: #f56c6c;
                      background-color: #fef0f0;
                      padding: 10px;
                      border-radius: 4px;
                    "
                    >建议上传图片尺寸为164PX*114Px的图片</span
                  >
                </el-form-item>
                <el-form-item>
                  <custom-system
                    ref="upperBuoySys"
                    :sysId="homeFormData.upperBuoySystemId"
                    v-model="homeFormData.upperBuoySystemId"
                  >
                  </custom-system>
                </el-form-item>
                <el-form-item label="下浮标：" prop="lowerBuoyPicture">
                  <custom-upload
                    :height="114"
                    :width="164"
                    :check="false"
                    :ShowSty="{
                      width: lowerBuoyImageInfo.width,
                      height: lowerBuoyImageInfo.height
                    }"
                    fKey="lowerBuoyPicture"
                    v-model="homeFormData"
                    @change="lowerBuoyPictureChange"
                  ></custom-upload>
                  <span
                    class="el-upload__tip"
                    style="
                      color: #f56c6c;
                      background-color: #fef0f0;
                      padding: 10px;
                      border-radius: 4px;
                    "
                    >建议上传图片尺寸为164PX*114Px的图片</span
                  >
                </el-form-item>
                <el-form-item>
                  <custom-system
                    ref="lowerBuoySys"
                    :sysId="homeFormData.lowerBuoySystemId"
                    v-model="homeFormData.lowerBuoySystemId"
                  >
                  </custom-system>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                  <el-button
                    size="medium"
                    type="primary"
                    @click="submitFormData('GreenIntegral-HomePage-Config')"
                    >保存
                  </el-button>
                  <el-button
                    size="medium"
                    type="primary"
                    @click="cancelData('GreenIntegral-HomePage-Config')"
                    >取消
                  </el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="个人中心页配置" name="GreenIntegral-CenterPage-Config">
              <el-form ref="centerFormData" :model="centerFormData" label-width="100px"  v-if="tabId=='GreenIntegral-CenterPage-Config'">
                <el-form-item label="推荐位：" prop="picture">
                  <custom-upload
                    :height="568"
                    :width="648"
                    :check="false"
                    :ShowSty="{
                      width: 162,
                      height: 142
                    }"
                    fKey="picture"
                    v-model="centerFormData"
                  ></custom-upload>
                  <span
                    class="el-upload__tip"
                    style="
                      color: #f56c6c;
                      background-color: #fef0f0;
                      padding: 10px;
                      border-radius: 4px;
                    "
                    >建议上传图片尺寸为648PX*568Px的图片</span
                  >
                </el-form-item>
                <el-form-item>
                  <custom-system
                    ref="centerSystemId"
                    :sysId="centerFormData.systemId"
                    v-model="centerFormData.systemId"
                  >
                  </custom-system>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                  <el-button
                    size="medium"
                    type="primary"
                    @click="submitFormData('GreenIntegral-CenterPage-Config')"
                    >保存
                  </el-button>
                  <el-button
                    size="medium"
                    type="primary"
                    @click="cancelData('GreenIntegral-CenterPage-Config')"
                    >取消
                  </el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="攻略页配置" name="GreenIntegral-StrategyPage-Config">
              <el-form ref="centerFormData" :model="strategyFormData" label-width="200px"  v-if="tabId=='GreenIntegral-StrategyPage-Config'">
                <el-form-item label="ITIANDI积分兑换绿心：" prop="giftStrategy" class="wd-600">
                  <el-input
                    v-model="strategyFormData.giftStrategy"
                    placeholder="请填写ITIANDI积分兑换绿心攻略介绍"
                    type="textarea"
                    :rows="5"
                  ></el-input>
                </el-form-item>
                <el-form-item label="ITIANDI活动获得绿心：" prop="activityStrategy" class="wd-600">
                  <el-input
                    v-model="strategyFormData.activityStrategy"
                    placeholder="请填写ITIANDI活动获得绿心攻略介绍"
                    type="textarea"
                    :rows="5"
                  ></el-input>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                  <el-button
                    size="medium"
                    type="primary"
                    @click="submitFormData('GreenIntegral-StrategyPage-Config')"
                  >
                    保存</el-button
                  >
                  <el-button
                    size="medium"
                    type="primary"
                    @click="cancelData('GreenIntegral-StrategyPage-Config')"
                    >取消
                  </el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="公约商户页配置" name="GreenIntegral-ShopPage-Config">
              <el-form ref="shopFormData" :model="shopFormData" label-width="100px"  v-if="tabId=='GreenIntegral-ShopPage-Config'">
                <el-form-item label="推荐位：" prop="picture">
                  <custom-upload
                    :height="580"
                    :width="750"
                    :check="false"
                    :ShowSty="{
                      width: 150,
                      height: 116
                    }"
                    fKey="picture"
                    v-model="shopFormData"
                  ></custom-upload>
                  <span
                    class="el-upload__tip"
                    style="
                      color: #f56c6c;
                      background-color: #fef0f0;
                      padding: 10px;
                      border-radius: 4px;
                    "
                    >建议上传图片尺寸为750PX*580Px的图片</span
                  >
                </el-form-item>
                <el-form-item>
                  <custom-system
                    ref="shopSystemId"
                    :sysId="shopFormData.systemId"
                    v-model="shopFormData.systemId"
                  >
                  </custom-system>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                  <el-button
                    size="medium"
                    type="primary"
                    @click="submitFormData('GreenIntegral-ShopPage-Config')"
                    >保存
                  </el-button>
                  <el-button
                    size="medium"
                    type="primary"
                    @click="cancelData('GreenIntegral-ShopPage-Config')"
                    >取消
                  </el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="积分换礼配置" name="GreenIntegral-GiftPage-Config">
              <el-form ref="giftFormData" :model="giftFormData" label-width="120px" v-if="tabId=='GreenIntegral-GiftPage-Config'">
                <el-form-item
                  label="礼品分类ID："
                  prop="giftCategoryId"
                  class="wd-600"
                  :rules="[{ required: true, message: '请填写礼品分类ID', trigger: 'blur' }]"
                >
                  <el-input
                    v-model="giftFormData.giftCategoryId"
                    placeholder="请填写礼品分类ID"
                    type="number"
                  ></el-input>
                </el-form-item>
                <el-form-item label="推荐位：" prop="picture">
                  <custom-upload
                    :height="468"
                    :width="750"
                    :check="false"
                    :ShowSty="{
                      width: 375,
                      height: 234
                    }"
                    fKey="picture"
                    v-model="giftFormData"
                  ></custom-upload>
                  <span
                    class="el-upload__tip"
                    style="
                      color: #f56c6c;
                      background-color: #fef0f0;
                      padding: 10px;
                      border-radius: 4px;
                    "
                    >建议上传图片尺寸为750PX*468Px的图片</span
                  >
                </el-form-item>
                <el-form-item>
                  <custom-system
                    ref="giftSystemId"
                    :sysId="giftFormData.systemId"
                    v-model="giftFormData.systemId"
                  >
                  </custom-system>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                  <el-button
                    size="medium"
                    type="primary"
                    @click="submitFormData('GreenIntegral-GiftPage-Config')"
                    >保存
                  </el-button>
                  <el-button
                    size="medium"
                    type="primary"
                    @click="cancelData('GreenIntegral-GiftPage-Config')"
                    >取消
                  </el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="活动配置" name="GreenIntegral-ActivityPage-Config">
              <el-form ref="activityFormData" :model="activityFormData" label-width="120px"  v-if="tabId=='GreenIntegral-ActivityPage-Config'">
                 <el-form-item
                  label="活动分类ID："
                  prop="activityCategoryId"
                  class="wd-600"
                  :rules="[{ required: true, message: '请填写活动分类ID', trigger: 'blur' }]"
                >
                <el-select v-model="activityFormData.activityCategoryId"
                    placeholder="请选择活动分类ID">
                  <el-option v-for="item in activityCategoryData" :key="item.ID" :label="item.Name" :value="item.ID"></el-option>
                </el-select>
                </el-form-item>
                <el-form-item label="推荐位：" prop="picture">
                  <custom-upload
                    :height="285"
                    :width="750"
                    :check="false"
                    :ShowSty="{
                      width: 375,
                      height: 143
                    }"
                    fKey="picture"
                    v-model="activityFormData"
                  ></custom-upload>
                  <span
                    class="el-upload__tip"
                    style="
                      color: #f56c6c;
                      background-color: #fef0f0;
                      padding: 10px;
                      border-radius: 4px;
                    "
                    >建议上传图片尺寸为750PX*285Px的图片</span
                  >
                </el-form-item>
                <el-form-item>
                  <custom-system
                    ref="activitySystemId"
                    :sysId="activityFormData.systemId"
                    v-model="activityFormData.systemId"
                  >
                  </custom-system>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                  <el-button
                    size="medium"
                    type="primary"
                    @click="submitFormData('GreenIntegral-ActivityPage-Config')"
                    >保存
                  </el-button>
                  <el-button
                    size="medium"
                    type="primary"
                    @click="cancelData('GreenIntegral-ActivityPage-Config')"
                    >取消
                  </el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </div>
    <el-dialog :visible.sync="dialogVisible" :title="editItemData.dialogTile" v-if="dialogVisible">
      <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">
        <!-- <el-form-item label="标题：" prop="title" style="width: 85%"
                    :rules="[{ required: true, message: '请输入标题', trigger: 'blur' }]" v-if="editItemData.type == 2">
                    <el-input v-model="editItemData.title"></el-input>
                </el-form-item> -->

        <el-form-item
          :label="editItemData.name + '：'"
          prop="picture"
          :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
        >
          <custom-upload
            :height="editItemData.pictureHeight"
            :width="editItemData.pictureWidth"
            :check="false"
            :ShowSty="{
              width: editItemData.showPictureWidth,
              height: editItemData.showPictureHeight
            }"
            fKey="picture"
            v-model="editItemData"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片尺寸为{{ editItemData.pictureWidth }}PX*{{
              editItemData.pictureHeight
            }}Px的图片</span
          >
        </el-form-item>

        <el-form-item label="打开内容：" prop="systemId">
          <custom-system
            ref="editSys"
            :sysId="editItemData.systemId"
            v-model="editItemData.systemId"
          >
          </custom-system>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
          <el-button size="small" @click="dialogVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { getGreenComponentConfig, updateGreenComponentConfig } from "@/api/xtd-api";
import {
  GetSysfuncCategoryList
} from "@/api/sysfunction.js";

export default {
  components: {
    customUpload,
    customSystem
  },
  data() {
    return {
      tabId: "GreenIntegral-HomePage-Config",
      homeFormData: {
        banner: [],
        fourIcon: [],
        twoIcon: [],
        upperBuoyPicture: "",
        lowerBuoyPicture: "",
        upperBuoySystemId: "",
        lowerBuoySystemId: ""
      },
      centerFormData: {
        url: "",
        systemId: "",
        picture: ""
      },
      strategyFormData: {
        giftStrategy: "",
        activityStrategy: ""
      },
      shopFormData: {
        url: "",
        systemId: "",
        picture: ""
      },
      giftFormData: {
        giftCategoryId:"",
        url: "",
        systemId: "",
        picture: ""
      },
      activityFormData: {
        activityCategoryId:"",
        url: "",
        systemId: "",
        picture: ""
      },
      editItemData: {},
      dialogVisible: false,
      loading: true,
      upperBuoyImageInfo: {
        width: 164,
        height: 114
      },
      lowerBuoyImageInfo: {
        width: 164,
        height: 114
      }
    };
  },
  mounted() {
    this.getFormData("GreenIntegral-HomePage-Config");
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    moveUpFuncItem(index, data) {
      data[index] = data.splice(index - 1, 1, data[index])[0];
    },
    moveDownFuncItem(index, data) {
      data[index] = data.splice(index + 1, 1, data[index])[0];
    },
    lowerBuoyPictureChange(url) {
      debugger;
      if (!url) {
        this.lowerBuoyImageInfo = {
          width: 164,
          height: 114
        };
      }
      this.getImgSize(this.formatImgUrl(url)).then(res => {
        if (res) {
          this.lowerBuoyImageInfo = res;
        }
      });
    },
    upperBuoyPictureChange(url) {
      if (!url) {
        this.upperBuoyImageInfo = {
          width: 164,
          height: 114
        };
        return;
      }
      this.getImgSize(this.formatImgUrl(url)).then(res => {
        if (res) {
          this.upperBuoyImageInfo = res;
        }
      });
    },
    handleClick(tab, event) {
      var name = tab._props.name;
      this.getFormData(name);
      if(name=="GreenIntegral-ActivityPage-Config"){
        this.getSysfuncCategoryList(42)
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    validateFourIcon(rule, value, callback) {
      if (value && value.length != 0 && value.length != 3) {
        callback(new Error("只能添加四个图标"));
      } else {
        callback();
      }
    },
    validateTwoIcon(rule, value, callback) {
      if (value && value.length != 0 && value.length != 3) {
        callback(new Error("只能添加四个图标"));
      } else {
        callback();
      }
    },
    addImage(type) {
      if (type == 1) {
        var showPictureHeight = 120;
        var showPictureWidth = 160;
        var pictureHeight = 480;
        var pictureWidth = 640;
      } else if (type == 2) {
        var showPictureHeight = 168;
        var showPictureWidth = 168;
        var pictureHeight = 168;
        var pictureWidth = 168;
      } else if (type == 3) {
        var showPictureHeight = 120;
        var showPictureWidth = 276;
        var pictureHeight = 60;
        var pictureWidth = 138;
      }
      this.editItemData = _.cloneDeep({
        title: "",
        name: "图片",
        picture: "",
        systemId: "",
        type: type,
        showPictureHeight: showPictureHeight,
        showPictureWidth: showPictureWidth,
        pictureHeight: pictureHeight,
        pictureWidth: pictureWidth,
        dialogTile: "添加图片",
        index: null
      });
      this.dialogVisible = true;
    },
    editImage(type, index, row) {
      if (type == 1) {
        var showPictureHeight = 120;
        var showPictureWidth = 160;
        var pictureHeight = 480;
        var pictureWidth = 640;
      } else if (type == 2) {
        var showPictureHeight = 168;
        var showPictureWidth = 168;
        var pictureHeight = 168;
        var pictureWidth = 168;
      } else if (type == 3) {
        var showPictureHeight = 120;
        var showPictureWidth = 276;
        var pictureHeight = 60;
        var pictureWidth = 138;
      }
      this.editItemData = _.cloneDeep({
        ...row,
        name: "图片",
        type: type,
        showPictureHeight: showPictureHeight,
        showPictureWidth: showPictureWidth,
        pictureHeight: pictureHeight,
        pictureWidth: pictureWidth,
        dialogTile: "添加图片",
        index: index
      });
      this.dialogVisible = true;
    },
    saveEdit() {
      this.$refs.editItemData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editSys.getSysfunctionData();
          this.editItemData.url = sysData.Url || "";
          this.editItemData.systemId = sysData.SysId;
          this.editItemData.systemDesc = sysData.ResDesc;
          var icon = {
            url: this.editItemData.url,
            title: this.editItemData.title,
            systemId: this.editItemData.systemId,
            picture: this.editItemData.picture,
            systemDesc: this.editItemData.systemDesc
          };
          if (this.editItemData.type == 1) {
            var banner = this.homeFormData.banner;
            if (this.editItemData.index != null) {
              banner[this.editItemData.index] = icon;
            } else {
              banner.push(icon);
            }
            this.homeFormData.banner = _.cloneDeep(banner);
          } else if (this.editItemData.type == 2) {
            var fourIcon = this.homeFormData.fourIcon;
            if (this.editItemData.index != null) {
              fourIcon[this.editItemData.index] = icon;
            } else {
              fourIcon.push(icon);
            }
            this.homeFormData.fourIcon = _.cloneDeep(fourIcon);
          } else if (this.editItemData.type == 3) {
            var twoIcon = this.homeFormData.twoIcon;
            if (this.editItemData.index != null) {
              twoIcon[this.editItemData.index] = icon;
            } else {
              twoIcon.push(icon);
            }
            this.homeFormData.twoIcon = _.cloneDeep(twoIcon);
          }
          this.dialogVisible = false;
        }
      });
    },
    async submitFormData(code) {
      var formData = {};
      if (code == "GreenIntegral-HomePage-Config") {
        formData = {
          banner: this.homeFormData.banner,
          fourIcon: this.homeFormData.fourIcon,
          twoIcon: this.homeFormData.twoIcon
        };
        if (this.homeFormData.upperBuoyPicture) {
          var upperBuoySysData = await this.$refs.upperBuoySys.getSysfunctionData();
          var upperBuoy = this.homeFormData.upperBuoy || {};
          upperBuoy.url = upperBuoySysData.Url;
          upperBuoy.systemId = upperBuoySysData.SysId;
          upperBuoy.picture = this.homeFormData.upperBuoyPicture;
          this.homeFormData.upperBuoy = upperBuoy;
          formData.upperBuoy = upperBuoy;
        }
        if (this.homeFormData.lowerBuoyPicture) {
          var lowerBuoySysData = await this.$refs.lowerBuoySys.getSysfunctionData();
          var lowerBuoy = this.homeFormData.lowerBuoy || {};
          lowerBuoy.url = lowerBuoySysData.Url;
          lowerBuoy.systemId = lowerBuoySysData.SysId;
          lowerBuoy.picture = this.homeFormData.lowerBuoyPicture;
          this.homeFormData.lowerBuoy = lowerBuoy;
          formData.lowerBuoy = lowerBuoy;
        }
      } else if (code == "GreenIntegral-CenterPage-Config") {
        var sysData = await this.$refs.centerSystemId.getSysfunctionData();
        this.centerFormData.url = sysData.Url;
        this.centerFormData.systemId = sysData.SysId;
        formData = {
          recommended: this.centerFormData
        };
      } else if (code == "GreenIntegral-StrategyPage-Config") {
        formData = this.strategyFormData;
      } else if (code == "GreenIntegral-ShopPage-Config") {
        var sysData = await this.$refs.shopSystemId.getSysfunctionData();
        this.shopFormData.url = sysData.Url;
        this.shopFormData.systemId = sysData.SysId;
        formData = {
          Recommend: this.shopFormData
        };
      }else if (code == "GreenIntegral-GiftPage-Config") {
        var sysData = await this.$refs.giftSystemId.getSysfunctionData();
        this.giftFormData.url = sysData.Url;
        this.giftFormData.systemId = sysData.SysId;
        formData = {
          Recommend: {
            systemId: this.giftFormData.systemId,
            picture:this.giftFormData.picture,
            url:this.giftFormData.url
          },
          GiftCategoryId:this.giftFormData.giftCategoryId
        };
      }else if (code == "GreenIntegral-ActivityPage-Config") {
        var sysData = await this.$refs.activitySystemId.getSysfunctionData();
        this.activityFormData.url = sysData.Url;
        this.activityFormData.systemId = sysData.SysId;
        formData = {
          Recommend: {
            systemId: this.activityFormData.systemId,
            picture:this.activityFormData.picture,
            url:this.activityFormData.url
          },
          ActivityCategoryId:this.activityFormData.activityCategoryId
        };
      }
      this.submitForm(code, JSON.stringify(formData));
    },
    getFormData(code) {
      var formData = {
        Code: code,
        MallID: this.mallId
      };
      this.loading = true;
      getGreenComponentConfig(formData).then(res => {
        if (res.m == 1) {
          this.loading = false;
          if (res.d.bizCode == 1) {
            if (res.d.data && res.d.data.Content) {
              var content = JSON.parse(res.d.data.Content);
              if (code == "GreenIntegral-HomePage-Config") {
                var upperBuoy = content.upperBuoy;
                if (upperBuoy) {
                  content.upperBuoyPicture = upperBuoy.picture;
                  content.upperBuoySystemId = upperBuoy.systemId;
                } else {
                  content.upperBuoyPicture = "";
                  content.upperBuoySystemId = "";
                }
                var lowerBuoy = content.lowerBuoy;
                if (lowerBuoy) {
                  content.lowerBuoyPicture = lowerBuoy.picture;
                  content.lowerBuoySystemId = lowerBuoy.systemId;
                } else {
                  content.lowerBuoyPicture = "";
                  content.lowerBuoySystemId = "";
                }
                Promise.all([
                  this.getImgSize(this.formatImgUrl(content.upperBuoyPicture)),
                  this.getImgSize(this.formatImgUrl(content.lowerBuoyPicture))
                ])
                  .then(result => {
                    if (result[0]) {
                      this.upperBuoyImageInfo = result[0];
                    }
                    if (result[1]) {
                      this.lowerBuoyImageInfo = result[1];
                    }
                  })
                  .catch(e => console.log(e));
                this.homeFormData = _.cloneDeep(content);
              } else if (code == "GreenIntegral-CenterPage-Config") {
                this.centerFormData = _.cloneDeep(content.recommended);
              } else if (code == "GreenIntegral-StrategyPage-Config") {
                this.strategyFormData = _.cloneDeep(content);
              } else if (code == "GreenIntegral-ShopPage-Config") {
                this.shopFormData = _.cloneDeep(content.Recommend);
              }else if (code == "GreenIntegral-GiftPage-Config") {
                this.giftFormData=_.cloneDeep({
                  ...content.Recommend,giftCategoryId:content.GiftCategoryId
                })
              }else if (code == "GreenIntegral-ActivityPage-Config") {
                this.activityFormData=_.cloneDeep({
                  ...content.Recommend,activityCategoryId:content.ActivityCategoryId
                })
              }
            }
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    submitForm(code, content) {
      var formData = {
        Code: code,
        Content: content,
        MallID: this.mallId
      };
      updateGreenComponentConfig(formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
                this.getFormData(code);
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    getImgSize(url) {
      return new Promise((resolve, reject) => {
        if (url) {
          let imgObj = new Image();
          imgObj.src = url;
          imgObj.onload = () => {
            resolve({
              width: imgObj.width,
              height: imgObj.height
            });
          };
        } else {
          resolve(null);
        }
      });
    },
    getSysfuncCategoryList(mSysfunction){
      debugger
      GetSysfuncCategoryList({mSysfunction:mSysfunction}).then(res=>{
           if(res.success==1&&res.data){
            debugger
              if(mSysfunction==173){
                  this.giftCategoryData=res.data
              }
              else if(mSysfunction==42){
               
                this.activityCategoryData=res.data.filter(item => item.Level==1);
              }
           }else{
            this.giftCategoryData=[]
            this.activityCategoryData=[]
           }
      }).catch(err=>{
        console.log(err,"err")
        this.giftCategoryData=[]
        this.activityCategoryData=[]
      })
    }
  }
};
</script>
