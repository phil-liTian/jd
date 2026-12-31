import type { Component } from "vue";
import {
  ElInput,
  ElSelect,
  ElInputNumber,
  ElDatePicker,
  ElRadio,
  ElRadioGroup,
  ElCheckboxGroup
} from "element-plus";

export const componentMap: Map<String, Component> = new Map();

componentMap.set("input", ElInput);
componentMap.set("select", ElSelect);
componentMap.set("input-number", ElInputNumber);
componentMap.set("date-picker", ElDatePicker);
componentMap.set("radio", ElRadio);
componentMap.set("radioGroup", ElRadioGroup);
componentMap.set("checkbox-group", ElCheckboxGroup);
