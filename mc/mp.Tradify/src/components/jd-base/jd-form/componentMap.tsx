/*
 * @Author: phil
 * @Date: 2025-08-11 16:17:48
 */
import type { Component } from 'vue';
import { Input, Select, InputSearch, RadioGroup } from 'ant-design-vue';
import JdDatePicker from '@c/jd-base/jd-datePicker/index.vue';

export type ComponentKey = 'input' | 'rangePicker' | 'select' | 'searchInput' | 'text' | 'radio';

export const ComponentMap = new Map<ComponentKey, Component>();

ComponentMap.set('input', Input);
ComponentMap.set('rangePicker', JdDatePicker);
ComponentMap.set('select', Select);
ComponentMap.set('searchInput', InputSearch);
ComponentMap.set('text', renderText);
ComponentMap.set('radio', RadioGroup);

function renderText(props) {
	if (props.type === 'price') {
		return <jd-price num={props.value}></jd-price>;
	}

	return <div>{props.value || '-'}</div>;
}
