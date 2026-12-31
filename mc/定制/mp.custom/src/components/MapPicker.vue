<template>
  <div class="map-picker">
    <div class="coordinate-input">
      <div class="input-group">
        <el-input
          v-model="longitude"
          placeholder="经度"
          class="input-longitude"
          size="large"
          :class="{ 'is-error': !!longitudeError }"
        />
        <div v-if="longitudeError" class="error-message">{{ longitudeError }}</div>
      </div>
      <div class="input-group">
        <el-input
          v-model="latitude"
          placeholder="纬度"
          class="input-latitude"
          size="large"
          :class="{ 'is-error': !!latitudeError }"
        />
        <div v-if="latitudeError" class="error-message">{{ latitudeError }}</div>
      </div>
      <el-button type="primary" class="btn-set-coordinate" @click="openMapModal">设定地图坐标</el-button>
    </div>

    <!-- 地图弹窗 -->
    <el-dialog
      :visible.sync="mapModalVisible"
      title="选择地图位置"
      width="800px"
      :close-on-click-modal="false"
      append-to-body
    >
      <!-- 搜索功能 -->
      <div class="map-search-bar">
        <el-input
          v-model="searchKeyword"
          placeholder="请输入地址进行搜索"
          class="search-input"
          size="medium"
          clearable
          @keyup.enter.native="searchLocation"
        >
          <el-button
            slot="append"
            icon="el-icon-search"
            @click="searchLocation"
            :loading="isSearching"
          >搜索</el-button>
        </el-input>
      </div>

      <div v-loading="isMapLoading" class="map-wrapper">
        <baidu-map
          :key="mapKey"
          class="map-container"
          :center="mapCenter"
          :zoom="19"
          @ready="onMapReady"
          @click="onMapClick"
          @zoomend="onZoomEnd"
          ak="vWpFJoCpSC2SKbq9XAGeCVUKFggMvyHS"
        >
          <bm-marker
            v-if="markerPosition"
            :position="markerPosition"
            :dragging="true"
            @dragend="onMarkerDragEnd"
          />
          <bm-navigation anchor="BMAP_ANCHOR_TOP_RIGHT" />
          <bm-scale anchor="BMAP_ANCHOR_BOTTOM_LEFT" />
          <bm-overview-map anchor="BMAP_ANCHOR_BOTTOM_RIGHT" :is-open="true" />
        </baidu-map>
        <div v-if="isMapLoading" class="loading-text">地图加载中...</div>
      </div>
      <template slot="footer">
        <div class="dialog-footer">
          <el-button @click="mapModalVisible = false">取消</el-button>
          <el-button type="primary" @click="confirmCoordinate()">确认选择</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import debounce from "lodash/debounce";
import { Message } from "element-ui";
import { BaiduMap, BmMarker, BmNavigation, BmScale, BmOverviewMap } from "vue-baidu-map";

export default {
  name: "MapPicker",
  components: {
    BaiduMap,
    BmMarker,
    BmNavigation,
    BmScale,
    BmOverviewMap
  },
  props: {
    address: {
      type: String,
      default: ""
    },
    value: {
      type: Object,
      default: () => ({
        longitude: "",
        latitude: ""
      })
    }
  },
  data() {
    return {
      mapModalVisible: false,
      longitude: "",
      latitude: "",
      longitudeError: "",
      latitudeError: "",
      map: null,
      isMapLoading: false,
      mapLoadRetries: 0,
      marker: null,
      point: null,
      mapCenter: { lng: 121.475, lat: 31.216954 },
      markerPosition: null,
      mapKey: 0, // 用于强制重新渲染地图
      MAX_RETRIES: 3,
      RETRY_DELAY: 1000,
      searchKeyword: "", // 搜索关键词
      isSearching: false // 搜索加载状态
    };
  },
  watch: {
    value: {
      handler(val) {
        this.longitude = String(val?.longitude || "");
        this.latitude = String(val?.latitude || "");
      },
      deep: true,
      immediate: true
    },
    latitude(val) {
      this.latitude = this.validateAndFormatInput(val, "latitude");
      // 手动输入有效值时同步更新父组件（与地图选点行为一致）
      if (!this.latitudeError) {
        this.confirmCoordinate(false, false);
      }
    },
    longitude(val) {
      this.longitude = this.validateAndFormatInput(val, "longitude");
      // 手动输入有效值时同步更新父组件（与地图选点行为一致）
      if (!this.longitudeError) {
        this.confirmCoordinate(false, false);
      }
    }
  },
  methods: {
    // BD09（百度坐标）转 GCJ02（腾讯/高德坐标）
    bd09ToGcj02(bdLng, bdLat) {
      const xPI = (3.14159265358979324 * 3000.0) / 180.0;
      const x = bdLng - 0.0065;
      const y = bdLat - 0.006;
      const z = Math.sqrt(x * x + y * y) - 0.00002 * Math.sin(y * xPI);
      const theta = Math.atan2(y, x) - 0.000003 * Math.cos(x * xPI);
      return {
        lng: z * Math.cos(theta),
        lat: z * Math.sin(theta)
      };
    },
    // GCJ02（腾讯/高德坐标）转 BD09（百度坐标）
    gcj02ToBd09(lng, lat) {
      const xPI = (3.14159265358979324 * 3000.0) / 180.0;
      const z = Math.sqrt(lng * lng + lat * lat) + 0.00002 * Math.sin(lat * xPI);
      const theta = Math.atan2(lat, lng) + 0.000003 * Math.cos(lng * xPI);
      return {
        lng: z * Math.cos(theta) + 0.0065,
        lat: z * Math.sin(theta) + 0.006
      };
    },
    // 经纬度验证规则
    validateCoordinate(value, type) {
      if (!value) return false;
      const num = Number(value);
      if (isNaN(num)) return false;

      if (type === "longitude") {
        return num >= -180 && num <= 180;
      } else {
        return num >= -90 && num <= 90;
      }
    },

    // 验证并格式化输入值
    validateAndFormatInput(value, type) {
      const formattedValue = value?.trim?.() || "";
      if (!formattedValue) {
        type === "longitude"
          ? (this.longitudeError = "经度不能为空")
          : (this.latitudeError = "纬度不能为空");
        return "";
      }

      const num = Number(formattedValue);
      if (isNaN(num)) {
        type === "longitude"
          ? (this.longitudeError = "请输入有效数字")
          : (this.latitudeError = "请输入有效数字");
        return formattedValue;
      }

      if (type === "longitude" && (num < -180 || num > 180)) {
        this.longitudeError = "经度范围应在-180到180之间";
        return formattedValue;
      }

      if (type === "latitude" && (num < -90 || num > 90)) {
        this.latitudeError = "纬度范围应在-90到90之间";
        return formattedValue;
      }

      type === "longitude" ? (this.longitudeError = "") : (this.latitudeError = "");
      return num.toFixed(6);
    },

    // 地图准备就绪事件
    onMapReady({ BMap, map }) {
      this.isMapLoading = false;
      this.map = map;
      // 强制设置缩放级别为街区级别（vue-baidu-map 的 :zoom 绑定在初始化后不一定生效）
      map.setZoom(19);

      // 如果有地址，使用地址定位（百度返回的是 BD09 坐标）
      if (this.address) {
        const geoCoder = new BMap.Geocoder();
        geoCoder.getPoint(this.address, pt => {
          if (pt) {
            // pt 为 BD09，转换为 GCJ02（腾讯坐标）后存储到输入框
            const gcj = this.bd09ToGcj02(pt.lng, pt.lat);
            this.mapCenter = { lng: pt.lng, lat: pt.lat };
            this.markerPosition = { lng: pt.lng, lat: pt.lat };
            this.longitude = gcj.lng.toFixed(6);
            this.latitude = gcj.lat.toFixed(6);
          }
        });
      } else if (this.longitude && this.latitude) {
        // 输入框坐标为 GCJ02（数据库存储），转换为 BD09 后在百度地图上回显
        const bd = this.gcj02ToBd09(Number(this.longitude), Number(this.latitude));
        this.mapCenter = { lng: bd.lng, lat: bd.lat };
        this.markerPosition = { lng: bd.lng, lat: bd.lat };
      }
    },

    // 地图点击事件
    onMapClick: debounce(function(e) {
      // e.point 为 BD09，转换为 GCJ02（腾讯坐标）后存储
      const gcj = this.bd09ToGcj02(e.point.lng, e.point.lat);
      this.longitude = gcj.lng.toFixed(6);
      this.latitude = gcj.lat.toFixed(6);
      this.markerPosition = { lng: e.point.lng, lat: e.point.lat };
    }, 300),

    // 缩放结束事件
    onZoomEnd: debounce(function() {
      // vue-baidu-map会自动处理标记位置
    }, 300),

    // 标记拖拽结束事件
    onMarkerDragEnd: debounce(function(e) {
      // e.point 为 BD09，转换为 GCJ02（腾讯坐标）后存储
      const gcj = this.bd09ToGcj02(e.point.lng, e.point.lat);
      this.longitude = gcj.lng.toFixed(6);
      this.latitude = gcj.lat.toFixed(6);
      this.markerPosition = { lng: e.point.lng, lat: e.point.lat };
    }, 300),

    openMapModal() {
      this.mapModalVisible = true;
      // this.isMapLoading = true;

      // 强制重新渲染地图组件
      // this.mapKey++;

      // 重置地图状态
      // this.markerPosition = null;

      // 如果有现有坐标（GCJ02），转换为 BD09 后设置地图中心
      if (this.longitude && this.latitude) {
        const bd = this.gcj02ToBd09(Number(this.longitude), Number(this.latitude));
        this.mapCenter = { lng: bd.lng, lat: bd.lat };
      }
    },

    // 清理地图资源（简化版本）
    cleanupMap() {
      this.map = null;
      this.isMapLoading = false;
      this.mapLoadRetries = 0;
    },

    // 确认选择坐标
    confirmCoordinate(showMessage = true, closeDialog = true) {
      if (!this.longitude || !this.latitude) {
        if (showMessage) {
          Message.warning("请先选择坐标");
        }
        return;
      }

      if (!this.validateCoordinate(this.longitude, "longitude")) {
        if (showMessage) {
          Message.error("经度格式错误");
        }
        return;
      }

      if (!this.validateCoordinate(this.latitude, "latitude")) {
        if (showMessage) {
          Message.error("纬度格式错误");
        }
        return;
      }

      // longitude/latitude 为 GCJ02，转换为 BD09 后更新地图中心点和标记
      const bd = this.gcj02ToBd09(Number(this.longitude), Number(this.latitude));
      this.mapCenter = { lng: bd.lng, lat: bd.lat };
      this.markerPosition = { lng: bd.lng, lat: bd.lat };

      // 触发v-model更新（输出 GCJ02 腾讯坐标）
      this.$emit("input", {
        longitude: this.longitude,
        latitude: this.latitude
      });

      if (showMessage) {
        Message.success("坐标已更新");
      }
      // 关闭弹窗
      if (closeDialog) {
        this.mapModalVisible = false;
      }
    },

    // 搜索地址功能
    searchLocation() {
      if (!this.searchKeyword.trim()) {
        Message.warning("请输入搜索地址");
        return;
      }

      if (!this.map) {
        Message.warning("地图尚未加载完成");
        return;
      }

      this.isSearching = true;
      const BMap = window.BMap;

      // 使用Geocoder进行地址解析，比LocalSearch更稳定
      const geoCoder = new BMap.Geocoder();

      geoCoder.getPoint(
        this.searchKeyword.trim(),
        point => {
          this.isSearching = false;

          if (point) {
            // point 为 BD09，转换为 GCJ02（腾讯坐标）后存储
            const gcj = this.bd09ToGcj02(point.lng, point.lat);
            // 更新地图中心和标记位置（使用 BD09）
            this.mapCenter = { lng: point.lng, lat: point.lat };
            this.markerPosition = { lng: point.lng, lat: point.lat };
            // 更新坐标输入框（GCJ02）
            this.longitude = gcj.lng.toFixed(6);
            this.latitude = gcj.lat.toFixed(6);
            // 清除之前的错误信息
            this.longitudeError = "";
            this.latitudeError = "";

            Message.success(`已定位到: ${this.searchKeyword.trim()}`);
          } else {
            // 如果地理编码失败，尝试使用LocalSearch作为备选方案
            this.localSearchBackup();
          }
        },
        error => {
          this.isSearching = false;
          console.error("地理编码失败:", error);
          this.localSearchBackup();
        }
      );
    },

    // LocalSearch备选搜索方案
    localSearchBackup() {
      const BMap = window.BMap;
      const localSearch = new BMap.LocalSearch(this.map, {
        onSearchComplete: results => {
          this.isSearching = false;
          if (localSearch.getStatus() === BMAP_STATUS_SUCCESS) {
            if (results && results.getCurrentNumPois() > 0) {
              const poi = results.getPoi(0);
              const point = poi.point;
              // point 为 BD09，转换为 GCJ02（腾讯坐标）后存储
              const gcj = this.bd09ToGcj02(point.lng, point.lat);
              // 更新地图中心和标记位置（使用 BD09）
              this.mapCenter = { lng: point.lng, lat: point.lat };
              this.markerPosition = { lng: point.lng, lat: point.lat };
              // 更新坐标输入框（GCJ02）
              this.longitude = gcj.lng.toFixed(6);
              this.latitude = gcj.lat.toFixed(6);
              // 清除之前的错误信息
              this.longitudeError = "";
              this.latitudeError = "";

              Message.success(`已定位到: ${poi.title}`);
            } else {
              Message.warning("未找到相关地址，请尝试其他关键词");
            }
          } else {
            Message.error("搜索失败，请检查地址格式或稍后重试");
          }
        }
      });

      localSearch.search(this.searchKeyword.trim());
    }
  },

  beforeDestroy() {
    this.cleanupMap();
  }
};
</script>

<style scoped>
.map-picker {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.coordinate-input {
  display: flex;
  gap: 10px;
  align-items: center;
}

.input-group {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.input-longitude,
.input-latitude {
  width: 120px;
}

.error-message {
  color: #f56c6c;
  font-size: 12px;
  line-height: 1;
  position: absolute;
  bottom: -16px;
}

.btn-set-coordinate {
}

.map-search-bar {
  margin-bottom: 15px;
  display: flex;
  gap: 10px;
}

.search-input {
  flex: 1;
}

.map-wrapper {
  position: relative;
  height: 500px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  overflow: hidden;
}

.map-container {
  width: 100%;
  height: 100%;
}

.loading-text {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  color: #909399;
  font-size: 14px;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}

.is-error >>> .el-input__inner {
  border-color: #f56c6c;
}
</style>