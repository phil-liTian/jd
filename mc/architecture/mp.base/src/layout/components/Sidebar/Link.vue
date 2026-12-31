<!--
 * @Author: phil
 * @Date: 2025-07-14 11:50:45
-->
<template>
	<el-menu-item class="el-item-swl" :key="ckey" :index="index" :data-title="item.name" :data-url="item.url" :data-target="item.target">
		<a :href="linkHandle(item.url)" :target="TargetOption[item.target]"> {{ item.name }}</a>
	</el-menu-item>
</template>

<script setup>
import { AppConfigList } from '@/config/app';
import { TargetOption } from '@u/common';
import { ElMenuItem } from 'element-plus';
import { get } from '@/utils';
import { computed } from 'vue';
defineOptions({ name: 'SiderLink' });

defineProps({
	item: {
		type: Object,
		default: () => {}
	},
	index: String,
	ckey: String
});

const mallId = computed(() => {
	const _match = location.search.match(/mallId=(\d+)/);
	// 风控站点 用的projectId关键字
	const _match2 = location.search.match(/projectId=(\d+)/);
	const match = _match || _match2;
	
	return match ? match[1] : (get('mallId') || null);
});


const orgId = computed(() => {
	const _match = location.search.match(/orgId=(\d+)/);
	return _match ?  _match[1] : (get('orgId') || null);
})

const linkHandle = (url) => {
	if (!url) {
		return '';
	}
	if (url.startsWith('//')) {
		url = `${location.protocol}${url}`;
	}
	if (!/^https?:\/\//.test(url)) {
		url = `${location.protocol}//${url}`;
	}

	if (url.includes('{mallID}') && mallId.value) {
		url = url.replace('{mallID}', mallId.value);
	}

	if ( url.includes('{mgroupID}') && orgId.value ) {
		url = url.replace('{mgroupID}', orgId.value);
	}

	if (AppConfigList.length) {
		const flag = AppConfigList.some((app) => {
			return url.includes(app.path);
		});

		// 不同站点的菜单 通过href链接跳转, 当前菜单未迁移基座时，跳转至原项目
		if (!flag) {
			return url.replace('/basic', '');
		}
	}

	return url;
};
</script>

<style scoped lang="less"></style>
