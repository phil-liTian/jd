<template>
  <div class="flex-box-3">
    <el-select v-model="form.provinceId" clearable @change="changeHandle($event, 0)">
      <el-option
        v-for="(item, index) in provinceOptions"
        :key="index"
        :value="item.id"
        :label="item.name"
      ></el-option>
    </el-select>
    <el-select
      v-model="form.cityId"
      clearable
      style="margin: 0 10px"
      @change="changeHandle($event, 1)"
    >
      <el-option
        v-for="(item, index) in cityOptions"
        :key="index"
        :value="item.id"
        :label="item.name"
      ></el-option>
    </el-select>
    <el-select v-model="form.districtsId" clearable @change="changeHandle($event, 2)">
      <el-option
        v-for="(item, index) in districtOptions"
        :key="index"
        :value="item.id"
        :label="item.name"
      ></el-option>
    </el-select>
  </div>
</template>
<script>
import { getCity } from "@/api/project/index";
export default {
  name: "CityArea",
  model: {
    prop: "remark4",
    event: "update"
  },
  props: {
    city: {
      type: Object,
      default: {}
    }
  },
  created() {
    this.renderCity();
  },
  watch: {
    city(val) {
      this.form = { ...this.form, ...this.city };
      this.renderCity();
    },
    "form.provinceId"(val) {},
    "form.cityId"(val) {},
    "form.districtsId"(val) {
      this.$emit("clear", this.form);
      this.$emit("update", this.form);
    }
  },
  data() {
    return {
      form: {
        province: "",
        provinceId: "",
        city: "",
        cityId: "",
        districts: "",
        districtsId: ""
      },
      provinceOptions: [],
      cityOptions: [],
      districtOptions: []
    };
  },
  methods: {
    async renderCity() {
      let { form } = this,
        { provinceId, cityId, districtsId } = form;

      await this.getCitys(0, "provinceOptions");
      await this.getCitys(provinceId, "cityOptions");
      await this.getCitys(cityId, "districtOptions");
    },
    changeHandle(value, deep) {
      switch (deep) {
        case 0:
          let { provinceOptions } = this;
          let val = value;

          let res = provinceOptions.filter(item => {
            return item.id == val;
          });

          res = res.length ? res : [{ name: "" }];
          this.form.province = res[0].name;

          this.getCitys(val, "cityOptions");

          this.form.cityId = "";
          this.form.city = "";

          this.form.districtsId = "";
          this.form.districts = "";
          break;
        case 1:
          let { cityOptions } = this;
          let cityId = value;

          let cityres = cityOptions.filter(item => {
            return item.id == cityId;
          });

          cityres = cityres.length ? cityres : [{ name: "" }];
          this.form.city = cityres[0].name;

          this.getCitys(cityId, "districtOptions");

          this.form.districtsId = "";
          this.form.districts = "";
          break;
        case 2:
          let { districtOptions } = this;
          let districtsId = value;
          let districtres = districtOptions.filter(item => {
            return item.id == districtsId;
          });

          districtres = districtres.length ? districtres : [{ name: "" }];
          this.form.districts = districtres[0].name;
          break;
        default:
          break;
      }
    },
    getCitys(id, options) {
      if (id === "" || id === null || id == undefined) {
        return;
      }
      getCity({ parentId: id })
        .then(res => {
          if (res && res.bizCode == 1) {
            this[options] = res.data.map(m => {
              return {
                id: m.id,
                name: m.name
              };
            });
          }
        })
        .catch(err => {});
    },
    getData() {
      return this.form;
    }
  }
};
</script>
