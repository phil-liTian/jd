// /*
//  * @Author: phil
//  * @Date: 2025-09-17 20:18:43
//  */
// import type { IUserState } from '@/types/store/user';
// import { defineStore } from 'pinia';
// import { store } from '..';
// import type { IUserInfo } from '@/types';

// export const useUserStore = defineStore('user', {
// 	state: (): IUserState => ({
// 		userInfo: {}
// 	}),
// 	getters: {
// 		getUserInfo: (state: IUserState) => {
// 			return state.userInfo;
// 		}
// 	},
// 	actions: {
// 		setUserInfo(userInfo: IUserInfo) {
// 			// this.userInfo = userInfo;
// 		}
// 	}
// });

// export const useUserStoreWithout = () => {
// 	return useUserStore(store);
// };
