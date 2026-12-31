/*
 * @Author: phil
 * @Date: 2025-09-18 15:55:23
 */

type LOCALKEY = 'roles' | 'userInfo' | 'groupId' | 'appId' | 'mallId' | 'mallInfo' | 'menuList';

export const get = (key: LOCALKEY) => {
	
	return localStorage.getItem(key) ? JSON.parse(localStorage.getItem(key) || '') : '';
};

export const set = (key: LOCALKEY, value: any) => {
	localStorage.setItem(key, JSON.stringify(value) || '');
};
