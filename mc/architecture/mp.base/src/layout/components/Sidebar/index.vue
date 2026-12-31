<!--
 * @Author: phil
 * @Date: 2025-07-10 20:55:47
-->
<template>
	<div class="jd-side-bar">
		<div class="primary-menu" v-if="sysInfo.sysMenuType == 2">
			<div class="menu-logo">
				<img
					:src="mallInfo.MallLogo ? mallInfo.MallLogo : '//i1.mallcoo.cn/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png'"
					class="logo-img"
				/>
			</div>
			<div class="menu-container">
				<a
					class="menu-item"
					v-for="(item, index) in menus"
					:key="item.id"
					:class="odata.changeIndex == index ? 'menuactive' : ''"
					:target="TargetOption[item.target]"
					:href="computedHref(item)"
					@click="firstClickHandle(index, item)"
				>
					<span
						class="menu-icon iconfont"
						:class="odata.icons[item.GroupID]"
						:style="
							odata.changeIndex == index
								? `background:url(${(item.icon && formatimg(item.icon)) || ''}) left center/auto 90% no-repeat`
								: `background:url(${(item.icon && formatimg(item.icon)) || ''}) right center/auto 90% no-repeat`
						"
					></span>
					<span class="menu-txt">{{ item.name }}</span>
				</a>
			</div>

			<el-skeleton :rows="20" v-if="!menus.length" />
		</div>

		<div class="has-logo" v-if="odata.sideMen.length || odata.isShowSideChangeMen">
			<div class="sidebar-logo-container">
				<img class="sysicon" :src="formatimg(sysInfo.sysIcon)" v-if="sysInfo.sysMenuType == 1 && sysInfo.sysIcon" />
				<a :href="href_home" class="sidebar-logo-link">
					<img :src="formatimg(sysInfo.nameIcon)" v-if="sysInfo.nameIcon" class="nameicon" />
					<span v-else>{{ sysInfo.sysName || logoText }}</span>
				</a>
			</div>
			<div v-if="hasSubApp" style="height: 100%" ref="curBar">
				<el-scrollbar wrap-class="scrollbar-wrapper" :class="sysInfo.sysMenuType != 2 ? 'scrollbar-wrapperone' : ''">
					<el-menu
						:default-active="odata.activeMenu"
						class="el-menu-vertical-demo"
						v-if="odata.sideMen.length"
						:collapse-transition="false"
						:unique-opened="true"
					>
						<template v-for="(item, idx) in odata.sideMen" :key="idx">
							<el-sub-menu
								:index="idx.toString()"
								:key="`${idx}_one`"
								:show-timeout="0"
								:hide-timeout="0"
								v-if="item.childMenuList && item.childMenuList.length"
							>
								<template #title>
									<span>{{ item.name }}</span>
								</template>
								<template v-for="(subitem, subIdx) in childMenu(item.childMenuList)" :key="subIdx">
									<el-sub-menu
										v-if="subitem.childMenuList && subitem.childMenuList.length"
										:key="`${subIdx}_two`"
										:index="link(subitem.url, subitem.name, subitem)"
										:show-timeout="0"
										:hide-timeout="0"
									>
										<template v-for="(lastitem, lastidx) in childMenu(subitem.childMenuList)">
											<SiderLink
												v-if="!isNotExternal(menuidentify, lastitem.url)"
												:key="`${lastidx}_three`"
												:ckey="`${lastidx}_three`"
												:index="link(lastitem.url, lastitem.name, lastitem)"
												:item="lastitem"
											/>
											<!--  -->
											<SiderItem
												v-else-if="isNotExternal(menuidentify, lastitem.url)"
												:key="`${lastidx}_three1`"
												:ckey="`${lastidx}_three`"
												:index="lastitem.name"
												:item="lastitem"
												@click="handleSelect(lastitem)"
											/>
										</template>
										<template #title>
											<span>{{ subitem.name }}</span>
										</template>
									</el-sub-menu>
									<SiderLink
										v-else-if="!isNotExternal(menuidentify, subitem.url)"
										:key="`${subIdx}_two1`"
										:ckey="`${subIdx}_two`"
										:index="link(subitem.url, subitem.name, subitem)"
										:item="subitem"
									/>
									<SiderItem
										v-else-if="isNotExternal(menuidentify, subitem.url)"
										:key="`${subIdx}_two2`"
										:ckey="`${subIdx}_two`"
										:index="link(subitem.url, subitem.name, subitem)"
										:item="subitem"
										@click="handleSelect(subitem)"
									/>
									<!-- <el-menu-item
                    :index="link(subitem.url, subitem.Title)"
                    :route="subitem"
                    :data-item="subitem.url"
                    :data-target="subitem.Target"
                    @click="handleSelect(subitem)"
                    v-if="subitem.IsDisPlay"
                  >
                    {{ subitem.Title }}
                  </el-menu-item> -->
								</template>
							</el-sub-menu>
							<SiderLink
								v-else-if="!isNotExternal(menuidentify, item.url)"
								:key="`${idx}_one1`"
								:ckey="`${idx}_one`"
								:index="link(item.url, item.name, item)"
								:item="item"
							/>
							<SiderItem
								v-else-if="isNotExternal(menuidentify, item.url)"
								:key="`${idx}_one2`"
								:ckey="`${idx}_one`"
								:index="link(item.url, item.name, item)"
								:item="item"
								@click="handleSelect(item)"
							/>
						</template>
					</el-menu>
				</el-scrollbar>
			</div>
			<div class="scrollbar-change" v-show="odata.isShowSideChangeMen && hasSubApp">
				<el-scrollbar wrap-class="scrollbar-wrapper">
					<el-menu
						:default-active="odata.activeMenu"
						class="el-menu-vertical-demo"
						v-if="odata.sideChangeMen.length"
						:key="odata.keyNum"
						:collapse-transition="false"
					>
						<template v-for="(item, idx) in odata.sideChangeMen" :key="idx">
							<el-sub-menu v-if="item.childMenuList && item.childMenuList.length" :index="idx.toString()" :key="`${idx}_one`">
								<template #title>
									<span>{{ item.name }}</span>
								</template>
								<template v-for="(subitem, subIdx) in childMenu(item.childMenuList)" :key="subIdx">
									<el-sub-menu
										v-if="subitem.childMenuList && subitem.childMenuList.length"
										:key="`${subIdx}_two`"
										:index="link(subitem.url, subitem.name, subitem)"
									>
										<template v-for="(lastitem, lastidx) in childMenu(subitem.childMenuList)">
											<SiderLink
												v-if="!isNotExternal(menuidentify, lastitem.url)"
												:key="`${lastidx}_three`"
												:ckey="`${lastidx}_three`"
												:index="link(lastitem.url, lastitem.name, lastitem)"
												:item="lastitem"
											/>
											<SiderItem
												v-else-if="isNotExternal(menuidentify, lastitem.url)"
												:key="`${lastidx}_three1`"
												:ckey="`${lastidx}_three`"
												:index="link(lastitem.url, lastitem.name, lastitem)"
												:item="lastitem"
												@click="handleSelect(lastitem)"
											/>
										</template>
										<template #title>
											<span>{{ subitem.name }}</span>
										</template>
									</el-sub-menu>
									<SiderLink
										v-else-if="!isNotExternal(menuidentify, subitem.url)"
										:key="`${subIdx}_two2`"
										:ckey="`${subIdx}_two`"
										:index="link(subitem.url, subitem.name, subitem)"
										:item="subitem"
									/>
									<SiderItem
										v-else-if="isNotExternal(menuidentify, subitem.url)"
										:key="`${subIdx}_two1`"
										:ckey="`${subIdx}_two`"
										:index="link(subitem.url, subitem.name, subitem)"
										@click="handleSelect(subitem)"
										:item="subitem"
									/>
								</template>
							</el-sub-menu>
							<SiderLink
								v-else-if="!isNotExternal(menuidentify, item.url)"
								:key="`${idx}_one1`"
								:ckey="`${idx}_one`"
								:index="link(item.url, item.name, item)"
								:item="item"
							/>
							<SiderItem
								v-else-if="isNotExternal(menuidentify, item.url)"
								:key="`${idx}_one2`"
								:ckey="`${idx}_one`"
								:index="link(item.url, item.name, item)"
								:item="item"
								@click="handleSelect(item)"
							/>
						</template>
					</el-menu>
				</el-scrollbar>
			</div>
		</div>
		
		<el-skeleton :rows="10" v-if="!odata.sideMen.length && !odata.isShowSideChangeMen" />
	</div>
</template>

<script setup lang="ts">
import { computed, reactive, ref, watch, type ComputedRef } from 'vue';
import { ElScrollbar, ElMenu, ElSubMenu, ElSkeleton } from 'element-plus';
import { useRouter, useRoute } from 'vue-router';
import SiderLink from './Link.vue';
import SiderItem from './Item.vue';
import { propTypes } from '@u/propTypes';
// import authReq from '@a/auth';
import baseReq from '@a/base';
import { useAppStoreWithOut } from '@s/modules/app';
import type { IMallInfo, IMenuItem } from '@/types';
import { formatImgUrl, TargetOption, isNotExternal } from '@u/common';
import type { IOData } from './sider.type';
// import { transformUrl } from '@/utils';
import { AppConfigList } from '@/config/app';
import { baseUrl } from '@/utils/const';
// setSysInfo, setMenuList, setMenus,
const { setMallInfo, setMallTodoList, setUserInfo, setSiderBar, getMenus, getAppId, getSiteId } =
	useAppStoreWithOut();
const router = useRouter();
const route = useRoute()

defineOptions({ name: 'JDSideBar' });

defineProps({
	logoText: propTypes.string.def('运营平台'),
	isGo: {
		type: Array,
		default: () => ['首页']
	},
	userInfo: propTypes.object.def({})
});

const mallInfo = ref<Partial<IMallInfo>>({});
// const sysInfo = ref<Partial<ISysInfo>>({});
const sysInfo = computed(() => {
	const { getSysInfo } = useAppStoreWithOut()
	return getSysInfo
})
// const groupId = computed(() => {
// 	const { getGroupID } = useAppStoreWithOut();
// 	return getGroupID;
// });

const routes = computed(() => {
	const { getFlattedRoutes } = useAppStoreWithOut();
	return getFlattedRoutes;
});
const siteId = computed(() => getSiteId);
const menuidentify = computed(() => {
	return useAppStoreWithOut().getMenuIdentify;
});

const menuList = computed(() => {
	const { getMenuList } = useAppStoreWithOut()
	return getMenuList
})

const computedHref = computed(() => {
	return item => {
		let _url = item.menuType && item.menuType == 1 && item.url ? item.url : 'javascript:void(0)'
		return _url
	}
})

watch(()=> route.path, path => {
	// 历史原因 路径配置最后一个可能是 / 此处处理如果是 / 去掉最后一个 /
	if ( path.endsWith('/') ) {
		path = path.slice(0, -1)
	}

	const { meta, name } = routes.value?.find((item: any) => item.path == path) || ({} as any);
	let activeMenu: string = name as unknown as string;

	if (meta?.activeMenu) {
		activeMenu = meta.activeMenu as string;
	}

	odata.activeMenu = activeMenu as unknown as string;
})


watch(()=> menuList.value, list => {
	const p = location.pathname;
	const { meta, name } = routes.value?.find((item: any) => item.path == p) || ({} as any);
	let activeMenu: string = name as unknown as string;

	if (meta?.activeMenu) {
		activeMenu = meta.activeMenu as string;
	}

	odata.activeMenu = activeMenu as unknown as string;

	if ( sysInfo.value.sysMenuType === 1 ) {
		odata.sideMen = (list || []) as any
	} else {
		let siteId = 1;
		let lp = location.pathname;
		const findmenutype1 = list?.find((item: any) => {
			let u = (item.url && new URL(item.url)) || {};
			let p = u.pathname;

			p = p && p.toLocaleLowerCase();

			return lp == p && item.menuType == 1;
		});

		if (findmenutype1) {
			const findidx = menus.value.findIndex((m: any) => m.id === findmenutype1.id);
			siteId = findidx;
			odata.changeIndex = findidx;
			// await store.dispatch('app/showToggle', { isShow: false });
			// await store.dispatch('app/closeSideBar', {
			// 	withoutAnimation: false
			// });
			// await store.dispatch('user/getFirstMenu', siteID);
		}

		const findmenutype2 = list?.find((item: any) => {
			// let u = (item.url && new URL(item.url)) || {};
			// url ? new URL(url).pathname :
			let currPathname = location.pathname;
			// let p = u.pathname;
			// p = p && p.toLocaleLowerCase();

			let subitem = item.childMenuList || [];

			const findsubitem = subitem.filter((subm: any) => {
				let ssubitem = subm.childMenuList || [];

				let findssubitemurl = ssubitem.find((ss: any) => {
					return ss.url.includes(currPathname) && findRoute(ss.url);
				});
				// console.log('findssubitemurl', findssubitemurl, subm);

				// if (findssubitemurl) {
				// 	odata.activeMenu = link(subitem.url, subitem.name, subitem);
				// }

				if (!findssubitemurl && meta?.activeMenu) {
					findssubitemurl = ssubitem.find((ss: any) => {
						let item = findRoute(ss.url);
						return item?.name == meta.activeMenu && findRoute(ss.url);
					});
				}
				return findssubitemurl;
			});

			return findsubitem && findsubitem.length > 0 && item.menuType == 2;
		});

		if (findmenutype2) {
			const findidx = menus.value.findIndex((m: any) => m.id === findmenutype2.id);
			siteId = findidx;

			odata.changeIndex = findidx;
		}

		odata.sideMen = menus.value[siteId].childMenuList || [];
		setSiderBar({ open: !!odata.sideMen?.length, hasSubMenus: !!odata.sideMen?.length })
	}
	
})

const href_home = computed(() => import.meta.env.VITE_HOME_URL);

const hasSubApp = computed(() => {
	return AppConfigList.some((v) => location.pathname.includes(`/${baseUrl}/${v.path}`));
});

const odata = reactive<IOData>({
	logo: 'https://i1.mallcoo.cn//sp_mall/6fi2j86d-a007-472a-873c-5eb14b4403c1_500x1_3_0_0.png',
	sideMen: [],
	sideChangeMen: [],
	changeIndex: 1,
	isShowSideChangeMen: false,
	activeMenu: '',
	oldActiveMenu: '',
	icons: {
		0: 'icon-home',
		1: 'icon-operate',
		3: 'icon-transaction',
		4: 'icon-configure',
		5: 'icon-member',
		6: 'icon-service',
		7: 'icon-page',
		8: 'icon-manage',
		12: 'icon-marketing',
		11: 'icon-log'
	},
	keyNum: 0
});

const menus: ComputedRef<IMenuItem[]> = computed(() => {
	return getMenus[getAppId];
});

// 菜单信息
// const getMenuList = async () => {
// 	const { getAppId } = useAppStoreWithOut();
// 	// const route = useRoute();
// 	const p = location.pathname;

// 	const { meta, name } = routes.value?.find((item: any) => item.path == p) || ({} as any);
// 	let activeMenu: string = name as unknown as string;

// 	if (meta?.activeMenu) {
// 		activeMenu = meta.activeMenu as string;
// 	}

// 	odata.activeMenu = activeMenu as unknown as string;
	
// 	const res = await authReq.requestGetMenu({
// 		appId: getAppId,
// 		GroupID: groupId.value,
// 		shopId: 0,
// 		subGroupId: 0
// 	});

// 	// 需要处理后端返回的路由 这样在菜单中才能找到对应的路由
// 	if (res?.menuList?.length) {
// 		// 兼容老数据的url a/home => a/basic/home
// 		const traverse = (list) => {
// 			list.map((v) => {
// 				if (v.url) {
// 					v.url = transformUrl(v.url);
// 				}
// 				if (v.childMenuList?.length) {
// 					traverse(v.childMenuList);
// 				}
// 			});
// 		};
// 		traverse(res.menuList);
// 	}

// 	const { sysUrl, sysName, sysMenuType, sysIcon, nameIcon } = res || {};

// 	const _sysInfo: ISysInfo = {
// 		sysUrl,
// 		sysName,
// 		sysMenuType,
// 		sysIcon,
// 		nameIcon
// 	};
// 	setSysInfo(_sysInfo);
// 	sysInfo.value = _sysInfo;
// 	setMenuList(res?.menuList || []);
// 	setMenus(res?.menuList || []);

// 	// 商场下读二级菜单

// 	if (_sysInfo.sysMenuType == 2) {
// 		let siteId = 1;
// 		let lp = location.pathname;
// 		const findmenutype1 = res.menuList?.find((item: any) => {
// 			let u = (item.url && new URL(item.url)) || {};
// 			let p = u.pathname;

// 			p = p && p.toLocaleLowerCase();

// 			return lp == p && item.menuType == 1;
// 		});

// 		if (findmenutype1) {
// 			const findidx = menus.value.findIndex((m: any) => m.id === findmenutype1.id);
// 			siteId = findidx;
// 			odata.changeIndex = findidx;
// 			// await store.dispatch('app/showToggle', { isShow: false });
// 			// await store.dispatch('app/closeSideBar', {
// 			// 	withoutAnimation: false
// 			// });
// 			// await store.dispatch('user/getFirstMenu', siteID);
// 		}

// 		const findmenutype2 = res.menuList?.find((item: any) => {
// 			let u = (item.url && new URL(item.url)) || {};
// 			// url ? new URL(url).pathname :
// 			let currPathname = location.pathname;
// 			let p = u.pathname;
// 			p = p && p.toLocaleLowerCase();

// 			let subitem = item.childMenuList || [];

// 			const findsubitem = subitem.filter((subm: any) => {
// 				let ssubitem = subm.childMenuList || [];

// 				let findssubitemurl = ssubitem.find((ss: any) => {
// 					return ss.url.includes(currPathname) && findRoute(ss.url);
// 				});
// 				// console.log('findssubitemurl', findssubitemurl, subm);

// 				// if (findssubitemurl) {
// 				// 	odata.activeMenu = link(subitem.url, subitem.name, subitem);
// 				// }

// 				if (!findssubitemurl && meta?.activeMenu) {
// 					findssubitemurl = ssubitem.find((ss: any) => {
// 						let item = findRoute(ss.url);
// 						return item?.name == meta.activeMenu && findRoute(ss.url);
// 					});
// 				}
// 				return findssubitemurl;
// 			});

// 			return findsubitem && findsubitem.length > 0 && item.menuType == 2;
// 		});

// 		if (findmenutype2) {
// 			const findidx = menus.value.findIndex((m: any) => m.id === findmenutype2.id);
// 			siteId = findidx;

// 			odata.changeIndex = findidx;
// 		}

// 		odata.sideMen = menus.value[siteId].childMenuList || [];
// 	} else {
// 		odata.sideMen = res?.menuList || [];
// 	}

// 	setSiderBar({ open: !!odata.sideMen.length });
// };

const imgPath = import.meta.env.VITE_PIC_URL;

const formatimg = (value: string, width: number = 100, height: number = 100) => {
	return formatImgUrl(imgPath, value, width, height);
};

// 基础信息
const getBasicInfo = async () => {
	const mallId = route.query.mallId as string
	if ( !mallId ) {
		return
	}
	const res = await baseReq.requestGetBasic({ MallID: mallId });
	const { MallInfo, MallToDoList, UserInfo } = res;
	const logo = MallInfo.MallLogo || MallInfo.logo;

	MallInfo.MallLogo = logo && formatImgUrl(imgPath, logo, 42, 42);
	setMallInfo(MallInfo);
	setMallTodoList(MallToDoList);
	setUserInfo(UserInfo);

	mallInfo.value = MallInfo;
};

const firstClickHandle = (index: number, item: IMenuItem) => {
	let { menuType, url } = item;

	odata.changeIndex = index;

	if (menuType == 1 && url) {
		// store.dispatch('app/showToggle', { isShow: false });
		// store.dispatch('app/closeSideBar', { withoutAnimation: true });
		setSiderBar({ open: false });
	} else {
		setSiderBar({ open: true });
	}

	if (index == siteId.value) {
		odata.isShowSideChangeMen = false;
		return;
	}
	odata.keyNum = odata.keyNum > 10 ? --odata.keyNum : ++odata.keyNum;

	let list = menus.value[index].childMenuList;
	odata.isShowSideChangeMen = true;
	odata.sideChangeMen = list ? list : [];
	setSiderBar({ hasSubMenus: !!odata.sideChangeMen?.length })
};

// @ts-ignore
const link = (url: string, name: string, item) => {
	console.log('item', item);
	
	// if (item.childUrlList?.length && item.childUrlList.some((s: any) => s.includes(route?.path))) {
	// 	return route.meta.activeMenu;
	// }

	if (!url) {
		return '';
	}
	if (url.startsWith('//')) {
		url = `${location.protocol}${url}`;
	}
	if (!/^https?:\/\//.test(url)) {
		url = `${location.protocol}//${url}`;
	}
	const parsedUrl = new URL(url);
	let params: any = {};
	for (let pair of parsedUrl.searchParams.entries()) {
		params[pair[0]] = pair[1];
	}
	if (url.indexOf(menuidentify.value) > -1) {
		let route = (findRoute(url) || {}) as any;
		return route.name;
	} else {
		return name;
	}
};

const findRoute = (url: string) => {
	//  routes_map.value
	let list = routes.value;
	
	let item = list.find((i: any) => {
		return url && url.includes(i.path);
	});

	return item;
};

const childMenu = (list: IMenuItem[]): IMenuItem[] => {
	let _list = list.filter((i: any) => {
		if (i.url && i.url.indexOf(menuidentify.value) > -1) {
			let route = findRoute(i.url) || ({} as any);
			if (!route.hidden) {
				return i;
			}
		} else {
			return i;
		}
	});

	return _list;
};

// index: 外链 | routeName
const handleSelect = (subitem: any) => {
	let { url, name } = subitem;
	let index = link(url, name, subitem);
	if (!url) {
		return;
	}
	if (url.startsWith('//')) {
		url = `${location.protocol}${url}`;
	}

	if (!/^https?:\/\//.test(url)) {
		url = `${location.protocol}//${url}`;
	}

	const parsedUrl = new URL(url);
	let params: any = {};
	// 点击同菜单
	if (odata.oldActiveMenu == index) {
		params.keytime = Date.now();
	}
	for (let pair of parsedUrl.searchParams.entries()) {
		params[pair[0]] = pair[1];
	}
	if (!index) {
		// window.location.href = url
	} else if (url.indexOf(menuidentify.value) > -1) {
		const projectId = route.query.projectId

		if ( ['/crmrisk3/', '/crm3/'].includes(menuidentify.value) && projectId ) {
			params.projectId = projectId
		}
		router.push({ name: index, query: params });
		return;
	}
};

// watch(
// 	[() => groupId.value, () => menus.value],
// 	([id, menus]) => {
// 		if (menus?.length && id) {
// 			getMenuList();
// 		}
// 	},
// 	{ immediate: true }
// );

// setTimeout(() => {
// 	getMenuList();
// }, 1000);

getBasicInfo();
</script>

<style scoped lang="scss">
.jd-side-bar {
	.jd-skeleton {
		padding: 20px;
	}
}
.scrollbar-change {
	position: absolute;
	width: 150px;
	height: 100%;
	left: 0px;
	top: 60px;
	background: #fff;
}

.jd-scrollbar .jd-menu {
	padding-top: 10px;
	padding-bottom: 30px;
}
</style>
