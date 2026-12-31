<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form :model="formData" label-width="150px" ref="formData">
          <!-- <el-form-item label="第一屏配置：" prop="TagBanners">
            <el-button type="primary" @click="addBanner(1)">添加图片</el-button>
          </el-form-item> -->
          <!-- <el-form-item label="" :prop="TagBanners">
            <el-table :data="formData.TagBanners">
              <el-table-column label="编号" type="index">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column prop="Picture" label="缩略图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.Picture, 0, 0)" style="width: 80px" />
                </template>
              </el-table-column>
              <el-table-column label="标签名称" prop="TagName"></el-table-column>
              <el-table-column label="标签ID" prop="TagNo"></el-table-column>
              <el-table-column prop="Url" label="打开内容">
                <template slot-scope="{ row }">
                  {{ row.Url }}
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small" @click="editBanner(row, $index,1)"
                    >编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.TagBanners.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item> -->
          <el-form-item label="" prop="Banners">
            <el-button type="primary" @click="addBanner(2)">添加图片</el-button>
          </el-form-item>
          <el-form-item label="" prop="Banners" style="width: 1200px">
            <el-table :data="formData.Banners" style="width: 100%">
              <el-table-column prop="Title" label="标题"> </el-table-column>
              <el-table-column prop="Picture" label="缩略图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.Picture, 0, 0)" style="width: 80px" />
                </template>
              </el-table-column>
              <el-table-column prop="SystemDesc" label="打开内容">
                <template slot-scope="{ row }">
                  {{ row.Url }}
                </template>
              </el-table-column>
              <el-table-column label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index,formData.Banners)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.Banners.length - 1"
                    @click="moveDownFuncItem($index,formData.Banners)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small" @click="editBanner(row, $index,2)"
                    >编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.Banners.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button @click="getConfig()">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
      <el-dialog
        :visible.sync="dialogVisible"
        :title="editItemData.dialogTile"
        v-if="dialogVisible"
      >
        <el-form
          :model="editItemData"
          label-position="right"
          label-width="180px"
          ref="editItemData"
        >
          <el-form-item
            label="标签名称："
            prop="TagId"
            style="width: 85%"
            :rules="[{ required: true, message: '请输入标签', trigger: 'blur' }]"
            v-if="editItemData.type == 1"
          >
            <el-select v-model="editItemData.TagId" placeholder="请选择"    @change="changeTag">
              <el-option v-for="item in tagData" :key="item.Id" :label="item.Name" :value="item.Id">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item
            label="标签Id："
            prop="TagId"
            style="width: 85%"
            v-if="editItemData.type == 1 && editItemData.TagNo"
          >
            {{ editItemData.TagNo }}
          </el-form-item>
          <el-form-item
            label="标题："
            prop="Title"
            style="width: 85%"
            v-if="editItemData.type == 2"
          >
            <el-input v-model="editItemData.Title"></el-input>
          </el-form-item>

          <el-form-item
            label="图片："
            prop="Picture"
            :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
          >
            <custom-upload
              :height="formData.BannerHeight"
              :width="750"
              :check="true"
              :ShowSty="{
                width: 375,
                height: formData.BannerHeight/2
              }"
              fKey="Picture"
              v-model="editItemData"
              tipwidth="375px"
            ></custom-upload>
          </el-form-item>

          <el-form-item label="打开内容：" prop="systemId">
            <custom-system
              ref="editSys"
              :sysId="editItemData.SystemId"
              v-model="editItemData.SystemId"
            ></custom-system>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
            <el-button size="small" @click="dialogVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { getConfig, getSelectTag,updateBanner } from "@/api/community-api";

export default {
  components: {
    customSystem,
    customUpload
  },
  data() {
    return {
      formData: {
        ID: 0,
        TagBanners: [],
        Banners: [],
        BannerHeight: 750
      },
      editItemData: {},
      loading: false,
      dialogVisible: false,
      tagData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    changeTag(e) {
      debugger
      if (e) {
        var tag = this.tagData.find(x => x.Id == e);
        this.editItemData.TagId = tag.Id;
        this.editItemData.TagName = tag.Name;
        this.editItemData.TagNo = tag.TagNo;
      } else {
        this.editItemData.TagId = "";
        this.editItemData.TagName = "";
        this.editItemData.TagNo = "";
      }
    },
    moveUpFuncItem(index, data) {
      data[index] = data.splice(index - 1, 1, data[index])[0];
    },
    moveDownFuncItem(index, data) {
      data[index] = data.splice(index + 1, 1, data[index])[0];
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    addBanner(type) {
      this.getSelectTag();
      this.editItemData = _.cloneDeep({
        Title: "",
        Picture: "",
        SystemId: "",
        type: type,
        dialogTile: type == 1 ? "第一屏图片配置" : "其他屏配置",
        index: null,
         TagId : "",
        TagName : "",
    TagNo : ""
      });
      this.dialogVisible = true;
    },
    saveEdit() {
      this.$refs.editItemData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editSys.getSysfunctionData();
          debugger
          this.editItemData.Url = sysData.Url;
          this.editItemData.SystemId = sysData.SysId;
          this.editItemData.SystemDesc = sysData.ResDesc;
          var banner = {...this.editItemData};
          if (this.editItemData.type == 1) {
            var tagBanners = this.formData.TagBanners;
             if (this.editItemData.index != null) {
              if(tagBanners.some(function(item,index){return banner.index!=index&&banner.TagId==item.TagId})){
                   this.$message.error("该标签已选择");
                   return
              }
              tagBanners[this.editItemData.index] = banner;
            } else {
              if(tagBanners.some(function(item,index){return banner.TagId==item.TagId})){
                   this.$message.error("该标签已选择");
                   return
              }
              tagBanners.push(banner);
            }
            this.formData.TagBanners = _.cloneDeep(tagBanners);
          } else if (this.editItemData.type == 2) {
            var banners = this.formData.Banners;
            if (this.editItemData.index != null) {
              banners[this.editItemData.index] = banner;
            } else {
              banners.push(banner);
            }
            this.formData.Banners = _.cloneDeep(banners);
          }
          this.dialogVisible = false;
        }
      });
    },
    editBanner(row, index, type) {
      this.getSelectTag();
      this.editItemData = _.cloneDeep({
        ...row,
        type: type,
        index: index,
      });
      this.dialogVisible = true;
    },
    getConfig() {
      this.loading = true;
      getConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.formData = _.cloneDeep(res.d.data);
              debugger;
              if (!this.formData.BannerHeight) {
                this.formData.BannerHeight = 750;
              }
            }
            this.loading = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    async submitForm() {
      this.$refs.formData.validate(async valid => {
        if (valid) {
          updateBanner(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    getSelectTag() {
      getSelectTag({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.tagData = _.cloneDeep(res.d.data);
            }
          } else {
            this.tagData = [];
          }
        } else {
          this.tagData = [];
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>