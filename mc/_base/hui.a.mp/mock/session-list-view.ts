import { MockMethod } from 'vite-plugin-mock';

// 模拟场次列表数据
const mockSessionData = [
    {
        id: 1,
        name: '第一场',
        sessionStartDate: '2024-01-01',
        sessionStartTime: 1704067200000,
        sessionEndTime: 1704074400000,
        sessionStartTimeFormatted: '09:00',
        sessionEndTimeFormatted: '11:00',
        enterStartTime: 1704063600000,
        enterEndTime: 1704067200000,
        enterStartTimeFormatted: '08:00',
        enterEndTimeFormatted: '09:00',
        totalCount: 100,
        remainCount: 85
    },
    {
        id: 2,
        name: '第二场',
        sessionStartDate: '2024-01-01',
        sessionStartTime: 1704078000000,
        sessionEndTime: 1704085200000,
        sessionStartTimeFormatted: '12:00',
        sessionEndTimeFormatted: '14:00',
        enterStartTime: 1704074400000,
        enterEndTime: 1704078000000,
        enterStartTimeFormatted: '11:00',
        enterEndTimeFormatted: '12:00',
        totalCount: 100,
        remainCount: 60
    },
    {
        id: 3,
        name: '第三场',
        sessionStartDate: '2024-01-01',
        sessionStartTime: 1704088800000,
        sessionEndTime: 1704096000000,
        sessionStartTimeFormatted: '15:00',
        sessionEndTimeFormatted: '17:00',
        enterStartTime: 1704085200000,
        enterEndTime: 1704088800000,
        enterStartTimeFormatted: '14:00',
        enterEndTimeFormatted: '15:00',
        totalCount: 100,
        remainCount: 92
    }
];

export default [
    {
        url: '/api/hui/Activity/SessionListView',
        method: 'post',
        response: ({ body }) => {
            const { pageIndex = 1, pageSize = 10, pid, mallid, flagId } = body;
            
            return {
                code: 0,
                message: 'success',
                success: true,
                d: {
                    data: mockSessionData,
                    totalCount: mockSessionData.length,
                    operateCount: 3,
                    sessionCount: mockSessionData.length,
                    page: Number(pageIndex),
                    pageSize: Number(pageSize),
                    isCanEdit: true
                }
            };
        }
    }
] as MockMethod[];