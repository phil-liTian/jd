/*
 * @Author: phil
 * @Date: 2025-07-10 15:24:22
 */
import type { IMicroAppItem } from '@#/index';
import { useAppStoreWithOut } from '@s/modules/app';
import { sendEvent, checkPermission, loadScript } from '@u/index';
import { AppConfigList } from './app';
import { baseUrl } from '@/utils/const';

const { setAppId, setMenuIdentify, setMenuData } = useAppStoreWithOut();

export type InitFn = () => { appId: string; menuidentify: string; menuData: any };

const BASE_URL = import.meta.env.VITE_LOCAL_URL;
const isDev = import.meta.env.VITE_MODE === 'development';

export const microApps: IMicroAppItem[] = AppConfigList.map((app) => {
	return {
		name: app.name,
		entry: (isDev ? app?.entry : app?.entry || `${BASE_URL}/a/${app.path}/`) as string,
		// https://f.mp-t.mallcoo.cn:8081/a/gift/
		container: '#subapp-viewport',
		activeRule: `/${baseUrl}/${app.path}`,
		sandbox: {
			enable: true,
			strictStyleIsolation: true, // 启用严格样式隔离
			experimentalStyleIsolation: true, // 启用实验性样式隔离
			lazy: false // 确保沙箱在加载时立即生效
		},
		modifyAssetUrls: (urls) => {
			console.log('urls', urls);
		},
		props: {
			publicPath: '/a/basic/',
			sendEvent,
			checkPermission,
			loadScript,
			initDefData: (init: InitFn) => {
				const { appId, menuidentify, menuData = {} } = init();
				// set('appId', appId)
				setAppId(appId);
				setMenuIdentify(menuidentify);

				setMenuData(menuData);
			}
		}
	};
});
