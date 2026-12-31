import instance from '../../../../extra/apis/instance'
export const getCommunityContentList = (data) => instance('/api/custom/Community/GetCommunityContentList', data)

/* 社群用户 */
export const getCommunityUser = (data) => instance('/api/custom/Community/GetCommunityUser', data)
