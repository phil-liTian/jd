/*
 * @Author: phil
 * @Date: 2025-08-22 11:51:19
 */

import { defineStore } from 'pinia';
import { store } from '../index.ts';
import { enterpriseNameStatus } from '@/utils/const.ts';

/**
 * 个人实名信息
 * @status 00000 已实名 10012 未实名 10022 已解除实名
 */
interface ITradifyUserInfo {
	status: '00000' | '10012' | '10022';
	name: string;
	certNo: string;
}

/**
 * 企业实名信息
 * @status 0 未实名 10 实名中 20 已实名 30 已过期
 */
export interface ITradifyCompanyInfo {
	status: keyof typeof enterpriseNameStatus;
	companyName: string;
	cid: string;
}

interface AppState {
	userInfo: ITradifyUserInfo | null;
	companyInfo: ITradifyCompanyInfo | null;
}

export const useAppStore = defineStore('app', {
	state: (): AppState => ({
		userInfo: localStorage.getItem('userInfo') ? JSON.parse(localStorage.getItem('userInfo') || '') : null,
		companyInfo: localStorage.getItem('companyInfo') ? JSON.parse(localStorage.getItem('companyInfo') || '') : null
	}),
	getters: {
		getUserInfo(state) {
			return state.userInfo;
		},
		getCompanyInfo(state) {
			return state.companyInfo;
		}
	},
	actions: {
		setUserInfo(userInfo: ITradifyUserInfo) {
			this.userInfo = userInfo;
		},

		setCompanyInfo(companyInfo: ITradifyCompanyInfo) {
			this.companyInfo = companyInfo;
		}
	}
	// persist: {
	// 	key: 'app',
	// 	storage: window.localStorage
	// }
});

export const useAppStoreWithOut = () => {
	return useAppStore(store);
};
