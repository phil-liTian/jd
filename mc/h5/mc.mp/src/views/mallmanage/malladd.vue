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
            <el-form-item label="使用环境" prop="mallEntType" v-if="!isDycPAAS">
              <el-radio-group v-model="form.mallEntType">
                <el-radio :label="1">正式</el-radio>
                <el-radio :label="2">测试</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="创建人姓名 " prop="applicantName" v-if="!isDycPAAS">
              <el-input
                v-model="form.applicantName"
                clearable
                placeholder="请输入创建人姓名"
                class="wd-500"
                maxlength="30"
                show-word-limit
              ></el-input>
            </el-form-item>
            <el-form-item label="项目名称 " prop="mallName">
              <el-input
                v-model="form.mallName"
                clearable
                placeholder="请输入项目名称"
                class="wd-500"
                maxlength="30"
                :disabled="isDycPAAS"
              ></el-input>
              <el-popover placement="top-start" width="400" trigger="hover" content="">
                <div>
                  <p>命名规则：</p>
                  <p>1）正式项目名称应为项目对外展示的名称，如项目公众号、小程序等平台的名称命名</p>
                  <p>2）正式项目名称中不可有带有标注性质的文字内容，如“正式”、“线上项目”等</p>
                  <p class="mg-b-20">3）测试项目可通过“项目名称（测试）”的方法标注</p>
                  <p>示例：</p>
                  <p>正式项目：XX购物中心</p>
                  <p>测试项目：XX购物中心（测试）</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item label="英文名 " prop="mallEnName" v-if="!isDycPAAS">
              <el-input
                v-model="form.mallEnName"
                clearable
                placeholder="请输入英文名"
                class="wd-500"
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="项目编码 " prop="mainID" v-if="isDycPAAS">
              <el-input v-model="form.mainID" class="wd-500" :disabled="isDycPAAS"></el-input>
            </el-form-item>
            <el-form-item label="SNID " prop="mallCode" v-if="isDycPAAS">
              <el-input v-model="form.mallCode" class="wd-500" :disabled="isDycPAAS"></el-input>
            </el-form-item>
            <el-form-item label="项目地址 " prop="mallProvinceId">
              <div style="display: flex;">
                <el-form-item label="" prop="mallProvinceId">
                  <el-select
                    v-model="form.mallProvinceId"
                    placeholder="请选择省市"
                    @change="selectProvinceHandle($event)"
                  >
                    <el-option
                      v-for="item in provinceList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <el-form-item label="" prop="mallCityId">
                  <el-select
                    v-model="form.mallCityId"
                    placeholder="请选择城市"
                    class="mg-l-10"
                    @change="selectCityHandle($event)"
                    :disabled="!form.mallProvinceId"
                  >
                    <el-option
                      v-for="item in cityList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <el-form-item label="" prop="mallDistrictId">
                  <el-select
                    v-model="form.mallDistrictId"
                    placeholder="请选择区县"
                    class="mg-l-10"
                    @change="selectDistrictHadle($event)"
                    @visible-change="$forceUpdate()"
                    :disabled="!form.mallCityId || !districtList.length"
                  >
                    <el-option
                      v-for="item in districtList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </div>
            </el-form-item>
            <el-form-item label="" prop="mallAddress">
              <el-input
                v-model="form.mallAddress"
                clearable
                placeholder="请输入项目详细地址"
                class="wd-500"
                maxlength="200"
              ></el-input>
            </el-form-item>
            <el-form-item label="地图坐标" prop="mallLongitude">
              <div style="display: flex;">
                <el-form-item label="" prop="mallLongitude">
                  <el-input
                    v-model="form.mallLongitude"
                    clearable
                    placeholder="请输入经度 "
                    class="wd-200"
                    maxlength="15"
                  ></el-input>
                </el-form-item>
                <el-form-item label="" prop="mallLatitude">
                  <el-input
                    v-model="form.mallLatitude"
                    clearable
                    placeholder="请输入纬度 "
                    class="wd-200 mg-l-20"
                    maxlength="15"
                  ></el-input>
                </el-form-item>
                <el-button
                  type="primary"
                  icon="el-icon-location"
                  class="mg-l-20"
                  @click="setMapHandle"
                  >设置地图坐标</el-button
                >
              </div>
            </el-form-item>
            <el-form-item label="项目层级" prop="projectGroupType" v-if="!isDycPAAS">
              <el-radio-group v-model="form.projectGroupType">
                <el-radio :label="1">单项目</el-radio>
                <el-radio :label="2">集团项目</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item
              label="CRM类型"
              prop="crmType"
              v-if="form.projectGroupType == 1 && !isDycPAAS"
            >
              <el-radio-group v-model="form.crmType">
                <el-radio :label="6">云CRM3.0</el-radio>
                <el-radio :label="5">私有化CRM3.0</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item
              label="所属集团"
              prop="groupId"
              v-if="form.projectGroupType == 2 && !isDycPAAS"
            >
              <el-select
                v-model="form.groupId"
                placeholder="请选择集团"
                filterable
                @change="onSelectChange"
              >
                <el-option
                  v-for="item in groupList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="项目logo " prop="comLogo">
              <el-upload
                style="float: left"
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
                :before-upload="beforeAvatarUpload"
              >
                <img v-if="form.comLogo" :src="form.oriComLogo" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon" />

                <div slot="tip" class="el-upload__tip">
                  请上传500PX*500PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG/GIF格式
                </div>
              </el-upload>
              <div>
                <p>示例：请上传无圆角的logo图片</p>
                <img
                  src="@/assets/sample-logo3.png"
                  style="border: 1px solid #eee; padding: 5px"
                  width="35%"
                />
              </div>
              <img alt width="40%" />
            </el-form-item>
            <el-form-item label="客服电话 " prop="comPhone">
              <el-input
                v-model="form.comPhone"
                clearable
                placeholder="请输入客服电话"
                class="wd-500"
                maxlength="20"
              ></el-input>
            </el-form-item>

            <el-form-item>
              <el-button @click="goBack">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit" :loading="submitLoading"
                >提交</el-button
              >
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog :title="'地图'" :visible="isShowMapDialog" width="60%" @close="closeHandle">
      <div class="mg-b-20">
        <el-autocomplete
          v-model="inputmapaddress"
          :fetch-suggestions="querySearch"
          placeholder="请输入搜索地址"
          style="width: 50%"
          clearable
          @select="selectAddressHandle"
        >
        </el-autocomplete>
        <el-button
          type="primary"
          size="small"
          class="mg-l-10"
          style="width: 70px"
          @click="mapSearchHandle"
          >搜索</el-button
        >
      </div>
      <BaiduMap
        v-if="isShowMapDialog"
        class="mp-map-view"
        ak="zRQ5xe768ge1QaKAwXDpz5HHWInxubKA"
        @ready="mapReadHandle"
        :center="mapaddress"
        :zoom="zoom"
        @zoomend="zoomEndHandle"
        @moveend="zoomEndHandle"
        :scroll-wheel-zoom="true"
      >
        <!-- <bm-search :keyword="keyword" :auto-viewport="true" :location="mapaddress"></bm-search> -->
        <bm-navigation anchor="BMAP_ANCHOR_TOP_LEFT"></bm-navigation>
        <bm-marker :position="pointaddress" :dragging="true" @dragend="dragPointHandle">
          <bm-label
            content="鼠标放在红色气球上按住可拖拽移动"
            :labelStyle="{ color: 'red', fontSize: '14px', borderRadius: '10px', padding: '2px' }"
            :offset="{ width: -35, height: 30 }"
          />
        </bm-marker>

        <bm-geolocation
          anchor="BMAP_ANCHOR_BOTTOM_RIGHT"
          :showAddressBar="true"
          :autoLocation="true"
        ></bm-geolocation>
        <bm-control anchor="BMAP_ANCHOR_TOP_RIGHT" :offset="{ width: 10, height: 10 }">
          <el-button size="mini" round @click="addZoom(19)">缩放至最大</el-button>
          <el-button size="mini" round @click="addZoom(12)">还原</el-button>
          <el-button size="mini" round @click="addZoom(3)">缩放至最小</el-button>
        </bm-control>
      </BaiduMap>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowMapDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmMapHandle">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getRegionListByParent, getGroupBriList } from "@/api/service";
import { mallCommit } from "@/api/mallmanage";
import BaiduMap from "vue-baidu-map/components/map/Map.vue";
import BmNavigation from "vue-baidu-map/components/controls/Navigation.vue";
import BmControl from "vue-baidu-map/components/controls/Control.vue";
import BmMarker from "vue-baidu-map/components/overlays/Marker.vue";
import BmLabel from "vue-baidu-map/components/overlays/Label.vue";
import BmGeolocation from "vue-baidu-map/components/controls/Geolocation.vue";
import BmSearch from "vue-baidu-map/components/search/LocalSearch.vue";
import { mapGetters } from "vuex";
import { formatImgUrl, uploadSuccess } from "@/utils/img";
const defaultMapAddress = "上海市";
const defaultPointaddress = { lng: 121.48053886, lat: 31.23592904 };
export default {
  name: "malladd",
  components: {
    BaiduMap,
    BmNavigation,
    BmControl,
    BmMarker,
    BmLabel,
    BmGeolocation,
    BmSearch
  },
  data() {
    return {
      isDycPAAS: false, //是否是大悦城PAAS
      BMap: null,
      map: null,
      zoom: 15,
      keyword: "上海",
      inputmapaddress: "",
      searchmapaddress: "",
      mapaddress: defaultMapAddress,
      pointaddress: { lng: 121.48053886, lat: 31.23592904 },
      resPoint: { mallLatitude: "", mallLongitude: "" },
      isShowMapDialog: false,
      form: {
        mallProvince: "",
        mallCity: "",
        mallEntType: "",
        applicantName: this.$store.getters.userInfo.NickName,
        mallName: "",
        mallEnName: "",
        mallProvinceId: "",
        mallCityId: "",
        mallDistrictId: "",
        mallAddress: "",
        mallLongitude: "",
        mallLatitude: "",
        comLogo: "",
        comPhone: "",
        projectGroupType: "",
        groupId: "",
        groupName: "",
        crmType: "",
        mainID: "",
        mallCode: "",
        actId: ""
      },
      districtList: [],
      cityList: [],
      provinceList: [],
      groupList: [],
      submitLoading: false,
      rules: {
        mallEntType: [{ required: true, message: "请选择使用环境", trigger: "change" }],
        applicantName: [{ required: true, message: "创建人姓名", trigger: "change" }],
        mallName: [{ required: true, message: "请输入项目名称", trigger: "change" }],
        mallLongitude: [{ required: true, message: "请输入经度", trigger: "change" }],
        mallLatitude: [{ required: true, message: "请输入纬度", trigger: "change" }],
        mallEnName: [
          {
            pattern: /^[A-Za-z]*(\s[A-Za-z]*)*$/,
            message: "请输入正确的项目英文名称"
          }
        ],
        mallProvinceId: [{ required: true, message: "请选择项目所在省市", trigger: "change" }],
        mallCityId: [{ required: true, message: "请选择项目所在城市", trigger: "change" }],
        mallDistrictId: [{ required: true, message: "请选择项目所在区县", trigger: "change" }],
        mallAddress: [{ required: true, message: "请输入项目详细地址", trigger: "change" }],
        projectGroupType: [{ required: true, message: "请选择项目层级", trigger: "change" }],
        crmType: [{ required: true, message: "请选择CRM类型", trigger: "change" }],
        groupId: [{ required: true, message: "请选择所属集团", trigger: "change" }]
      }
    };
  },
  mounted() {
    this.selectProvinceList();
    this.getGroupBriList();
    this.isDycPAAS =
      process.env.VUE_APP_COOKIE_DOMAIN == "mp-crm.grandjoy.com" ||
      process.env.VUE_APP_COOKIE_DOMAIN == "mp-crm-t.grandjoy.com";
    this.form.mallName = this.$route.query.name ? decodeURIComponent(this.$route.query.name) : "";
    this.form.mainID = this.$route.query.code ? this.$route.query.code : "";
    this.form.mallCode = this.$route.query.sn ? this.$route.query.sn : "";
    this.form.actId = this.$route.query.actId ? this.$route.query.actId : "";
  },
  computed: {
    ...mapGetters(["userInfo"])
  },
  methods: {
    //加载集团下拉数据
    async getGroupBriList() {
      let res = await getGroupBriList();
      this.groupList = res.d.data || [];
    },
    onSelectChange(id) {
      let data = this.groupList.find(f => f.id == id);
      this.form.groupName = data.name;
      console.log(this.form);
    },
    // 查询省
    async selectProvinceList() {
      var req = { parentId: 0 };
      let res = await getRegionListByParent(req);
      this.provinceList = res.d.d.data || {};
      if (this.form.mallProvinceId != null) {
        var req1 = { parentId: this.form.mallProvinceId };
        let res1 = await getRegionListByParent(req1);
        this.cityList = res1.d.d.data || {};
        var req2 = { parentId: this.form.mallCityId };
        let res2 = await getRegionListByParent(req2);
        this.districtList = res2.d.d.data || {};
      }
    },
    // 查询下级市
    async selectProvinceHandle(provinceId) {
      let province = this.provinceList.find(item => item.id == provinceId);
      this.form.mallProvince = province.name;
      var req = { parentId: provinceId };
      let res = await getRegionListByParent(req);
      this.cityList = res.d.d.data || {};
      this.form.mallCityId = null;
      this.form.mallCityId = null;
      this.form.mallDistrictId = null;
      this.form.mallDistrict = null;
    },
    // 查询下级县
    async selectCityHandle(cityId) {
      let city = this.cityList.find(item => item.id == cityId);
      this.form.mallCity = city.name;
      var req = { parentId: cityId };
      let res = await getRegionListByParent(req);
      this.districtList = res.d.d.data || {};
      this.form.mallDistrictId = null;
      this.form.mallDistrict = null;
    },
    //选择区
    selectDistrictHadle(districtId) {
      let district = this.districtList.find(item => item.id == districtId);
      this.form.mallDistrict = district.name;
    },
    querySearch(queryString, callback) {
      let BMap = this.BMap;
      let options = {
        onSearchComplete: function(results) {
          if (local.getStatus() === 0) {
            let arr = [];
            for (let i = 0; i < results.getCurrentNumPois(); i++) {
              let x = results.getPoi(i);
              let value = x.address == x.title ? x.address : x.address + x.title;
              let item = { value, point: x.point };
              arr.push(item);
              callback(arr);
            }
          } else {
            callback([]);
          }
        }
      };
      let local = new BMap.LocalSearch(this.map, options);
      local.search(queryString);
    },
    selectAddressHandle(item) {
      let { point } = item;
      this.searchmapaddress = point;
    },
    closeHandle() {
      this.isShowMapDialog = false;
      this.inputmapaddress = "";
      this.searchmapaddress = "";
    },
    mapSearchHandle() {
      this.mapaddress = this.searchmapaddress;
      this.zoom = 15;
    },
    //地图ready事件监听
    mapReadHandle({ BMap, map }) {
      this.BMap = BMap;
      this.map = map;
    },
    //打开地图弹框
    setMapHandle() {
      let { mallLongitude: lng, mallLatitude: lat, mallProvince, mallCity } = this.form;
      let data = { lng, lat };
      let mapaddress = `${mallProvince}${mallCity}`;
      mapaddress = mapaddress ? mapaddress : defaultMapAddress;

      this.mapaddress = lng && lat ? { ...data } : mapaddress;
      this.pointaddress = lng && lat ? { ...data } : defaultPointaddress;
      this.isShowMapDialog = true;
      console.log(this.mapaddress);
      console.log(this.pointaddress);
    },
    //拖拽地点图标
    dragPointHandle({ type, target, pixel, point }) {
      let { lng: mallLongitude, lat: mallLatitude } = point;
      this.resPoint = { mallLongitude, mallLatitude };
      this.mapaddress = { lng: mallLongitude, lat: mallLatitude };
    },
    //确定地点，赋值经纬度
    confirmMapHandle() {
      this.form = { ...this.form, ...this.resPoint };
      this.isShowMapDialog = false;
    },
    //地图缩放结束事件
    zoomEndHandle(o) {
      let { target } = o;
      let { re } = target;
      this.pointaddress = { ...re };
      let { lng: mallLongitude, lat: mallLatitude } = re;
      this.resPoint = { mallLongitude, mallLatitude };
      this.zoom = target.getZoom();
    },
    //缩放按钮
    addZoom(level) {
      this.zoom = level;
    },
    // 上传图片
    async handleAvatarSuccess(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 500, height: 500 });
        let prev = formatImgUrl(res.path, 500, 500);
        // 图片原始路径，带http://域名，例如https://i1-bms.cmsk1979.com/sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
        let oriComLogo = `${prev}`;
        this.form = { ...this.form, oriComLogo };
        // 处理后的图片路径，不带http://域名，例如sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
        let comLogo = res.path;
        this.form = { ...this.form, comLogo };
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    beforeAvatarUpload(file) {
      const isPNG = file.type === "image/png";
      const isJPG = file.type === "image/jpg";
      const isJPEG = file.type === "image/jpeg";
      const isGIF = file.type === "image/gif";
      const isLt4M = file.size / 1024 / 1024 < 4;
      const isPic = true;

      if (!isPNG && !isJPG && !isJPEG && !isGIF) {
        isPic = false;
        this.$message.error("上传图片仅支持PNG/JPG/JPEG/GIF格式!");
      }
      if (!isLt4M) {
        this.$message.error("上传图片大小不能超过 4MB!");
      }
      return isLt4M && isPic;
    },
    goBack() {
      this.$router.push({
        name: "malllist"
      });
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        this.submitLoading = true;
        let res = await mallCommit(this.form);
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("提交成功");
          this.goBack();
        } else {
          this.$message.error(msg);
        }
        this.submitLoading = false;
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.mp-map-view {
  width: 100%;
  height: 500px;
}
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
