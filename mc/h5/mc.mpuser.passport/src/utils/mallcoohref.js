import Vue from "vue";

export default function mallcoohref(url) {
  location.href = url;
}

Vue.prototype.mallcoohref = mallcoohref;
