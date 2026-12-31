<template>
  <div class="map-main">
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
  </div>
</template>

<script>
import BaiduMap from "vue-baidu-map/components/map/Map.vue";
import BmNavigation from "vue-baidu-map/components/controls/Navigation.vue";
import BmControl from "vue-baidu-map/components/controls/Control.vue";
import BmMarker from "vue-baidu-map/components/overlays/Marker.vue";
import BmLabel from "vue-baidu-map/components/overlays/Label.vue";
import BmGeolocation from "vue-baidu-map/components/controls/Geolocation.vue";
import BmSearch from "vue-baidu-map/components/search/LocalSearch.vue";

const defaultMapAddress = "上海市";
const defaultPointaddress = { lng: 121.48053886, lat: 31.23592904 };

export default {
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
        mallLatitude: "",
        mallLongitude: "",
      },
    };
  },
  mounted() {
    this.getMessage()
  },
  methods: {
    getMessage() {
      window.addEventListener("message", e => {
        let { type, fromSource } = e.data;
        if (type == "mp-bdmap") {
          let { mallProvince, mallCity, mallLatitude, mallLongitude } = fromSource;
          this.form.mallProvince = mallProvince
          this.form.mallCity = mallCity
          this.form.mallLatitude = mallLatitude
          this.form.mallLongitude = mallLongitude
        }
        if (type == "mp-setbdmap") {
          this.confirmMapHandle()
        }
        this.setMapHandle()
      })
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
    mapSearchHandle() {
      this.mapaddress = this.searchmapaddress;
      this.zoom = 15;
    },
    //地图ready事件监听
    mapReadHandle({ BMap, map }) {
      this.BMap = BMap;
      this.map = map;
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
    //拖拽地点图标
    dragPointHandle({ type, target, pixel, point }) {
      let { lng: mallLongitude, lat: mallLatitude } = point;
      this.resPoint = { mallLongitude, mallLatitude };
      this.mapaddress = { lng: mallLongitude, lat: mallLatitude };
    },
    //缩放按钮
    addZoom(level) {
      this.zoom = level;
    },
    //确定地点，赋值经纬度
    confirmMapHandle() {
      this.form = { ...this.form, ...this.resPoint };
      this.isShowMapDialog = false;
      window.parent.postMessage(
        {
          type: "mp-getbdmap",
          fromSource: this.form,
        },
        "*"
      );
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
    },
  }
};
</script>
<style lang="scss" scoped>
.mp-map-view {
  width: 100%;
  height: 500px;
}
.map-main {
  background: #fff;
}
</style>
